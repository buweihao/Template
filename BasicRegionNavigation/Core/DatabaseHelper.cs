using MyDatabase.Table;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Expression = System.Linq.Expressions.Expression;
using Trigger = MyDatabase.Table.Trigger;

namespace MyDatabase
{
    public class DatabaseHelper
    {
        SqlSugarClientFactory factory;
        Dictionary<Type, object> keyValuePairs;
        public DatabaseHelper(string ConnectionStrings, IEnumerable<Type> entityTypes)
        {
            factory = new SqlSugarClientFactory(ConnectionStrings);
            ISplitTableStrategy strategy = new MonthlySplitStrategy(); // 使用自定义的分表策略
            keyValuePairs = new Dictionary<Type, object>();

            // （1）构建仓储集合
            foreach (var type in entityTypes)
            {
                var repoType = typeof(SqlSugarRepository<>).MakeGenericType(type);
                var repo = Activator.CreateInstance(repoType, factory, strategy);
                keyValuePairs[type] = repo;
            }

            // （2）保证数据库存在
            using var db = factory.GetClient();
            db.DbMaintenance.CreateDatabase();

            // （3）自动创建主表
            foreach (var type in entityTypes)
            {
                db.CodeFirst.InitTables(type);
            }

            // （4）按月建分表（初始化时执行一次）
            SplitTableHelper.EnsureCurrentAndNextMonthTables(db, entityTypes);

            // （5）启动后台任务：每天执行一次，确保跨月前表已建立
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        using var dailyDb = factory.GetClient();  // 每天新建一个连接
                        SplitTableHelper.EnsureCurrentAndNextMonthTables(dailyDb, entityTypes);
                        Console.WriteLine($"[{DateTime.Now}] Daily table check completed.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Error] Daily table check failed: {ex.Message}");
                    }

                    // 等待24小时再执行
                    await Task.Delay(TimeSpan.FromDays(1));
                }
            });

        }

        public IRepository<T> GetRepo<T>() where T : class, new()
        {
            if (keyValuePairs.TryGetValue(typeof(T), out var repo))
            {
                return (IRepository<T>)repo;
            }
            throw new KeyNotFoundException($"仓储未注册：{typeof(T).Name}");
        }
    }
    /// <summary>
    /// SqlSugarClient 池化工厂，支持高并发获取
    /// </summary>
    public class SqlSugarClientFactory
    {
        private readonly string _connectionString;

        public SqlSugarClientFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// 每次都创建一个新的 SqlSugarClient，依赖 ADO.NET 连接池保证性能
        /// </summary>
        public SqlSugarClient GetClient()
        {
            var config = SqlSugarConfig.GetConnectionConfig(_connectionString);
            return new SqlSugarClient(config);
        }
    }
    /// <summary>
    /// SqlSugar 全局配置，集中管理连接字符串及基础设置
    /// </summary>
    public static class SqlSugarConfig
    {
        /// <summary>
        /// 创建 Ado 连接配置
        /// </summary>
        public static ConnectionConfig GetConnectionConfig(string connectionString)
        {
            return new ConnectionConfig
            {
                ConnectionString = connectionString,
                DbType = SqlSugar.DbType.MySql,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute,  // 从实体特性读取主键、表名
                ConfigureExternalServices = new ConfigureExternalServices
                {
                    // 可在此处注入分表逻辑、数据审计等
                    SplitTableService = new DateSplitTableService()
                }
            };
        }
    }
    /// <summary>
    /// 基于 SqlSugar 的通用仓储实现
    /// </summary>
    public class SqlSugarRepository<TEntity> : IRepository<TEntity> where TEntity : class, new()
    {
        private readonly SqlSugarClientFactory _factory;
        private readonly ISplitTableStrategy _splitStrategy;

        public SqlSugarRepository(SqlSugarClientFactory factory, ISplitTableStrategy splitStrategy)
        {
            _factory = factory;
            _splitStrategy = splitStrategy;
        }
        #region 增
        /// <summary>
        /// 插入实体并返回字符串主键
        /// </summary>
        public async Task<TEntity> InsertAsync(TEntity entity)
        {
                using var db = _factory.GetClient();

                // 路由到分表
                var date = ((dynamic)entity).CreatedAt;
                var tableName = _splitStrategy.GetTableName(typeof(TEntity), date);


                // 插入并回写主键/自动字段
                await db.Insertable(entity)
                            .AS(tableName)
                            .ExecuteCommandAsync();

                // 直接返回同一个实体，里面的 Id / CreatedAt 等已经被回写
                return entity;
            }

        /// <summary>
        /// 按分表策略批量插入实体，并返回每个实体的字符串主键列表（与输入顺序一致）
        /// </summary>
        public async Task<bool> InsertBatchAsync(IEnumerable<TEntity> entities)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));

            var entityList = entities.ToList();
            if (entityList.Count == 0) return true; // 空集合视为成功

            using var db = _factory.GetClient();
            var baseTable = db.EntityMaintenance.GetEntityInfo<TEntity>().DbTableName;

            var groups = entityList
                .GroupBy(e =>
                {
                    var date = ((dynamic)e).CreatedAt;
                    return _splitStrategy.GetTableName(typeof(TEntity), date);
                });

            try
            {
                foreach (var grp in groups)
                {
                    var tableName = grp.Key;
                    var list = grp.ToList();

                    if (!db.DbMaintenance.IsAnyTable(tableName))
                    {
                        var cols = db.DbMaintenance.GetColumnInfosByTableName(baseTable);
                        db.DbMaintenance.CreateTable(tableName, cols, true);
                    }

                    await db.Insertable(list)
                            .AS(tableName)
                            .ExecuteCommandAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region 删
        /// <summary>
        /// 删除：按实体的 CreatedAt 路由（如需不同，可再加重载）
        /// </summary>
        /// <summary>
        /// 删除单个实体：根据实体的主键值直接删除
        /// </summary>
        public async Task<bool> DeleteAsync(TEntity entity)
        {
            using var db = _factory.GetClient();
            // 1. 获取路由表名
            var date = ((dynamic)entity).CreatedAt;
            var tableName = _splitStrategy.GetTableName(typeof(TEntity), date);

            // 2. 取出主键列名和主键值
            var entityInfo = db.EntityMaintenance.GetEntityInfo<TEntity>();
            var pkName = entityInfo.Columns
                                       .First(c => c.IsPrimarykey)
                                       .DbColumnName;
            var pkValue = entityInfo.Columns
                                       .First(c => c.IsPrimarykey)
                                       .PropertyInfo.GetValue(entity);

            // 3. 调用 Deleteable by primary key
            var count = await db.Deleteable<TEntity>()
                                .AS(tableName)
                                .Where($"{pkName} = @pk", new { pk = pkValue })
                                .ExecuteCommandAsync();
            return count > 0;
        }

        /// <summary>
        /// 批量删除实体列表：根据每个实体的主键值依次删除
        /// </summary>
        /// <summary>
        /// 按分表策略批量删除实体，返回是否删除了所有指定记录
        /// </summary>
        public async Task<bool> DeleteAsync(IEnumerable<TEntity> entities)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));

            var list = entities.ToList();
            if (list.Count == 0) return false;

            using var db = _factory.GetClient();
            var ei = db.EntityMaintenance.GetEntityInfo<TEntity>();
            var pkColumn = ei.Columns.First(c => c.IsPrimarykey).DbColumnName;

            // 按 CreatedAt 分表分组
            var groups = list.GroupBy(e =>
            {
                var date = ((dynamic)e).CreatedAt;
                return _splitStrategy.GetTableName(typeof(TEntity), date);
            });

            int totalDeleted = 0;
            foreach (var grp in groups)
            {
                var tableName = grp.Key;
                // 收集本组的主键值数组
                var pkValues = grp
                    .Select(e => ei.Columns
                                  .First(c => c.IsPrimarykey)
                                  .PropertyInfo.GetValue(e))
                    .ToArray();

                // 用原生 SQL IN 子句批量删除
                var cnt = await db.Deleteable<TEntity>()
                                  .AS(tableName)
                                  .Where($"{pkColumn} IN (@pks)", new { pks = pkValues })
                                  .ExecuteCommandAsync();
                totalDeleted += cnt;
            }

            // 如果希望“全部删除才算成功”，可以这样判断
            return totalDeleted == list.Count;
        }
        #endregion

        #region 改
        /// <summary>
        /// 更新：同样使用实体时间路由
        /// </summary>
        public async Task<bool> UpdateAsync(TEntity entity)
        {
            using var db = _factory.GetClient();
            var date = ((dynamic)entity).CreatedAt;
            var tableName = _splitStrategy.GetTableName(typeof(TEntity), date);

            var count = await db.Updateable(entity)
                                .AS(tableName)
                                .ExecuteCommandAsync();
            return count > 0;
        }
        /// <summary>
        /// 按分表策略批量更新实体，返回是否更新了所有指定记录
        /// </summary>
        public async Task<bool> UpdateAsync(IEnumerable<TEntity> entities)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            var list = entities.ToList();
            if (list.Count == 0) return false;

            using var db = _factory.GetClient();
            var ei = db.EntityMaintenance.GetEntityInfo<TEntity>();

            // 按 CreatedAt 分表分组
            var groups = list.GroupBy(e =>
            {
                // 路由依据仍然是实体的 CreatedAt
                var date = ((dynamic)e).CreatedAt;
                return _splitStrategy.GetTableName(typeof(TEntity), date);
            });

            int totalUpdated = 0;
            foreach (var grp in groups)
            {
                var tableName = grp.Key;
                var batchList = grp.ToList();

                // 强制只用 主键 Id 做 WHERE 匹配，避免因为其他字段的唯一索引导致匹配不到
                var cnt = await db.Updateable(batchList)
                                  .AS(tableName)
                                  .WhereColumns("Id")
                                  .ExecuteCommandAsync();
                totalUpdated += cnt;
            }

            // 只有当所有实体都被更新到才算“成功”
            return totalUpdated == list.Count;
        }
        #endregion

        #region 查
        /// <summary>
        /// 单表查询或全表查询
        /// </summary>
        public async Task<TEntity?> GetAsync(DateTime? date, Expression<Func<TEntity, bool>> predicate)
        {
            using var db = _factory.GetClient();

            // 单表场景
            if (date.HasValue)
            {
                var tbl = _splitStrategy.GetTableName(typeof(TEntity), date.Value);
                return await db.Queryable<TEntity>()
                               .AS(tbl)
                               .Where(predicate)
                               .FirstAsync();
            }

            // 全表场景：先分别查询每张分表
            var baseTable = db.EntityMaintenance.GetEntityInfo<TEntity>().DbTableName.ToLower();
            var tables = db.DbMaintenance.GetTableInfoList()
                           .Select(t => t.Name)
                           .Where(n => n.StartsWith(baseTable + "_"))
                           .ToList();

            // 并行拉取各表的首条记录
            var tasks = tables.Select(async tbl =>
            {
                using var db2 = _factory.GetClient();
                return await db2.Queryable<TEntity>()
                               .AS(tbl)
                               .Where(predicate)
                               .FirstAsync();
            });

            var results = await Task.WhenAll(tasks);

            // 返回第一个不为 null 的结果
            return results.FirstOrDefault(r => r != null);
        }
        public async Task<IEnumerable<TEntity>> GetListAsync(DateTime? date, Expression<Func<TEntity, bool>> predicate)
        {
            using var db = _factory.GetClient();
            // 单表场景
            if (date.HasValue)
            {
                var tbl = _splitStrategy.GetTableName(typeof(TEntity), date.Value);
                return await db.Queryable<TEntity>()
                               .AS(tbl)
                               .Where(predicate)
                               .ToListAsync();
            }

            // 全表场景：对每张分表执行查询
            var baseTable = db.EntityMaintenance.GetEntityInfo<TEntity>().DbTableName.ToLower();
            var tables = db.DbMaintenance.GetTableInfoList()
                           .Select(t => t.Name)
                           .Where(n => n.StartsWith(baseTable + "_"))
                           .ToList();

            // 并行拉取各表的结果列表
            var tasks = tables.Select(async tbl =>
            {
                // 每个并行查询都用自己新的连接实例 db2
                using var db2 = _factory.GetClient();
                // 一定要 return 下面这个 Task<List<TEntity>>
                return await db2.Queryable<TEntity>()
                                .AS(tbl)
                                .Where(predicate)
                                .ToListAsync();
            });

            var lists = await Task.WhenAll(tasks);

            // 合并所有列表；用 Concat 保留重复，用 Union 去重
            return lists.SelectMany(x => x);
        }
        public async Task<IEnumerable<TEntity>> GetListByExampleAsync(TEntity example)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            Expression? body = null;

            var conditions = new List<string>(); // 用于调试记录条件

            foreach (var prop in typeof(TEntity).GetProperties())
            {
                var value = prop.GetValue(example);
                if (value == null || (value is string s && string.IsNullOrWhiteSpace(s)))
                    continue;

                var member = Expression.Property(parameter, prop);
                Expression condition;

                if (prop.PropertyType == typeof(string))
                {
                    var constant = Expression.Constant(value, typeof(string));
                    condition = Expression.Equal(member, constant);
                }
                else
                {
                    var constant = Expression.Constant(value, prop.PropertyType);
                    condition = Expression.Equal(member, constant);
                }

                body = body == null ? condition : Expression.AndAlso(body, condition);

                conditions.Add($"{prop.Name} = {value}");
            }

            if (body == null)
            {
                Console.WriteLine("[调试] 没有任何查询条件，返回空结果");
                return new List<TEntity>();
            }

            var lambda = Expression.Lambda<Func<TEntity, bool>>(body, parameter);

            // ✅ 调试输出
            Console.WriteLine("[调试] 动态生成的查询条件:");
            foreach (var c in conditions)
                Console.WriteLine("  - " + c);

            Console.WriteLine("[调试] Lambda 表达式: " + lambda);

            // ✅ 复用 GetListAsync，null 表示查所有分表
            var result = await GetListAsync(null, lambda);

            Console.WriteLine($"[调试] 查询结果数量: {result.Count()} 条");

            return result;
        }

        public async Task<List<TEntity>> GetTimeRangeListAsync(
            DateTime start,
            DateTime end,
            Expression<Func<TEntity, bool>> predicate,
            int limit = 1000,
            bool orderByDesc = true)
        {
            using var db = _factory.GetClient();

            // 1. 获取涉及的所有分表名
            var tableNames = GetTableNamesInRange(start, end);

            // 2. 准备查询对象列表
            var queryList = new List<ISugarQueryable<TEntity>>();

            foreach (var tableName in tableNames)
            {
                // 检查表是否存在，避免报错
                if (db.DbMaintenance.IsAnyTable(tableName))
                {
                    // 注意：这里只构建查询对象，不执行数据库请求
                    // 必须把 Where 条件放在这里，这样 SQL 会在每个子查询里先过滤，性能才高
                    var q = db.Queryable<TEntity>()
                              .AS(tableName)
                              .Where(predicate);

                    queryList.Add(q);
                }
            }

            // 如果没有符合条件的表，直接返回空
            if (queryList.Count == 0) return new List<TEntity>();

            // 3. 执行合并查询
            ISugarQueryable<TEntity> finalQuery;

            if (queryList.Count == 1)
            {
                // 如果只有一张表，直接用它，不需要 Union
                finalQuery = queryList[0];
            }
            else
            {
                // 【关键点】：使用 db.UnionAll(List<Queryable>)
                // 这会生成 SELECT * FROM (...) UNION ALL SELECT * FROM (...) 的 SQL
                finalQuery = db.UnionAll(queryList);
            }

            // 4. 应用全局排序
            // 注意：Union 后的排序必须作用于最外层
            // 这里假设你的实体有 CreatedAt 字段，如果没有接口约束，建议用魔法字符串或者表达式树
            // 如果 TEntity 无法确定有 CreatedAt，可以用 "Id" 或传入的排序字段
            string sortField = "CreatedAt"; // 建议确保你的实体都有这个字段，或者作为参数传入

            if (orderByDesc)
            {
                finalQuery = finalQuery.OrderBy(sortField + " DESC");
            }
            else
            {
                finalQuery = finalQuery.OrderBy(sortField + " ASC");
            }

            // 5. 限制条数并执行
            // Take 会生成 LIMIT 或者 TOP，限制返回给上位机的总数据量
            var result = await finalQuery.Take(limit).ToListAsync();

            return result;
        }
        // 辅助方法：计算涉及的表名列表
        private List<string> GetTableNamesInRange(DateTime start, DateTime end)
        {
            var list = new List<string>();
            var current = new DateTime(start.Year, start.Month, 1);
            var endTime = end.Date;

            while (current <= endTime)
            {
                // 调用你的策略生成表名
                list.Add(_splitStrategy.GetTableName(typeof(TEntity), current));
                current = current.AddMonths(1);
            }
            return list;
        }


        #endregion


        public async Task<bool> ClearTableAsync()
        {
            // 1️⃣ 查询所有数据，传入 p => true 条件
            var allData = await GetListAsync(null, p => true);

            // 2️⃣ 如果没有数据，直接返回 true
            if (!allData.Any())
                return true;

            // 3️⃣ 调用 DeleteAsync 删除所有记录
            return await DeleteAsync(allData);
        }


    }

    /// <summary>
    /// 通用仓储接口，支持异步 CRUD
    /// </summary>
    public interface IRepository<TEntity> where TEntity : class, new()
    {
        Task<TEntity> InsertAsync(TEntity entity);
        Task<bool> InsertBatchAsync(IEnumerable<TEntity> entities);
        Task<bool> DeleteAsync(TEntity entity);
        Task<bool> DeleteAsync(IEnumerable<TEntity> entities);

        Task<bool> UpdateAsync(IEnumerable<TEntity> entities);
        Task<bool> UpdateAsync(TEntity entity);

        /// <summary>
        /// 跨分表查询详细记录（支持筛选、排序、限制条数）
        /// </summary>
        /// <param name="start">开始时间</param>
        /// <param name="end">结束时间</param>
        /// <param name="predicate">筛选条件（如：x => x.ProductNo == "A123"）</param>
        /// <param name="limit">最大条数（防止爆内存）</param>
        /// <param name="orderByDesc">是否按时间倒序（默认true，通常看最新的）</param>
        /// <returns>实体列表</returns>
        Task<List<TEntity>> GetTimeRangeListAsync(
            DateTime start,
            DateTime end,
            Expression<Func<TEntity, bool>> predicate,
            int limit = 1000,
            bool orderByDesc = true);

        Task<TEntity?> GetAsync(DateTime? date, Expression<Func<TEntity, bool>> predicate);
        Task<IEnumerable<TEntity>> GetListAsync(DateTime? date, Expression<Func<TEntity, bool>> predicate);
        Task<IEnumerable<TEntity>> GetListByExampleAsync(TEntity example);
        Task<bool> ClearTableAsync();
    }

    public interface ISplitTableStrategy
    {
        /// <summary>
        /// 根据实体类型和日期，返回实际操作的表名
        /// </summary>
        string GetTableName(Type entityType, DateTime date);
    }
    /// <summary>
    /// 按“年+月”分表：表名格式为 Entity_yyyyMM
    /// </summary>
    public class MonthlySplitStrategy : ISplitTableStrategy
    {
        public string GetTableName(Type entityType, DateTime date)
        {
            return $"{entityType.Name}_{date:yyyyMM}".ToLower();
        }
    }
    public static class SplitTableHelper
    {
        /// <summary>
        /// 每天执行一次，确保当前月和下个月的所有分表已创建并带索引
        /// </summary>
        public static void EnsureCurrentAndNextMonthTables(SqlSugarClient db, IEnumerable<Type> entityTypes)
        {
            // 准备要创建的两个月份：本月和下月
            var now = DateTime.Now;
            var months = new[] { now, now.AddMonths(1) };

            foreach (var type in entityTypes)
            {
                // 1️⃣ 获取主表名及列结构
                var entityInfo = db.EntityMaintenance.GetEntityInfo(type);
                var baseTableName = entityInfo.DbTableName;
                var columnInfos = db.DbMaintenance.GetColumnInfosByTableName(baseTableName);

                foreach (var dt in months)
                {
                    var tableName = $"{baseTableName}_{dt:yyyyMM}".ToLower();

                    // 2️⃣ 不存在则创建
                    if (!db.DbMaintenance.IsAnyTable(tableName))
                    {
                        db.DbMaintenance.CreateTable(tableName, columnInfos, true);

                        Console.WriteLine($" Created table: {tableName}");
                    }
                    else
                    {
                        Console.WriteLine($" Table already exists: {tableName}");
                    }
                }
            }
        }
    }

}
