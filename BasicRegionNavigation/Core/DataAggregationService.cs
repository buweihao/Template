using Core;
using MyDatabase;
using MyDatabase.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Core
{
    // 简单的结果容器类
    public class ReportResult
    {
        public List<Product> Products { get; set; }
        public List<ProductLineKpi> LineKpis { get; set; }
        public List<BatchKpi> BatchKpis { get; set; }
    }
    public class ProductQueryFilter
    {
        // --- 必填范围 (用于确定分表范围) ---
        // 虽然是范围查询，但通常需要一个主时间轴来决定查哪些分表
        public DateTime StartTime { get; set; } = DateTime.Now.Date;
        public DateTime EndTime { get; set; } = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

        // --- 可选条件 (Null 代表不限制) ---

        // 1. 模组号 (int?)
        public int? ModuleNum { get; set; }

        // 2. 基础字段 (支持模糊或精确，这里演示精确匹配)
        public string? ProductCode { get; set; }
        public string? ProjectNo { get; set; }
        public string? HangerCode { get; set; }
        public string? Color { get; set; }
        public string? MaterialCategory { get; set; }

        // 3. 复杂字段 (需要内存过滤)
        public string? UpHangerModule { get; set; } // "上料机A" 或 "上料机B"
        public DateTime? DownHangTimeStart { get; set; }
        public DateTime? DownHangTimeEnd { get; set; }
    }
    public static class DataAggregationService
    {
        public static async Task<ReportResult> GenerateReportsAsync(
            ProductQueryFilter filter, // <--- 统一使用对象传参
            int maxCount = 5000,
            bool isNewestFirst = true)
        {
            // =============================================================
            // 1. 构造主表查询谓词 (Expression Predicate)
            // =============================================================
            // 这是一个核心技巧：利用逻辑运算符处理 Null 值，生成动态 SQL

            System.Linq.Expressions.Expression<Func<DropModuleA_Hang_Flipper_PeriodAbs_500, bool>> predicate = x =>
                // 模组号过滤 (如果是 null 则忽略，即 (true || ...))
                (filter.ModuleNum == null || x.ModuleNum == filter.ModuleNum) &&

                // 字符串过滤 (支持空字符串或null跳过)
                (string.IsNullOrEmpty(filter.ProductCode) || x.UpperHangFlipper_ProductCodeTriggerRead == filter.ProductCode) &&
                (string.IsNullOrEmpty(filter.ProjectNo) || x.UpperHangFlipper_ProjectNumberTriggerRead == filter.ProjectNo) &&
                (string.IsNullOrEmpty(filter.HangerCode) || x.UpperHangFlipper_FixtureCodeTriggerRead == filter.HangerCode) &&
                (string.IsNullOrEmpty(filter.Color) || x.UpperHangFlipper_ColorTriggerRead == filter.Color) &&
                (string.IsNullOrEmpty(filter.MaterialCategory) || x.UpperHangFlipper_MaterialCategoryTriggerRead == filter.MaterialCategory) &&

                // 必须有产品码（业务硬性要求）
                !string.IsNullOrEmpty(x.UpperHangFlipper_ProductCodeTriggerRead);

            // =============================================================
            // 2. 获取主表数据 (上挂翻转台 500)
            // =============================================================
            var flipper500Logs = await Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_500.GetTimeRangeListAsync(
                filter.StartTime,
                filter.EndTime,
                predicate: predicate, // 传入上面构造的动态条件
                limit: maxCount,
                orderByDesc: isNewestFirst
            );

            if (!flipper500Logs.Any()) return new ReportResult();

            // 提取匹配所需的集合
            var targetProductCodes = flipper500Logs.Select(x => x.UpperHangFlipper_ProductCodeTriggerRead).Distinct().ToList();
            var targetHangerCodes = flipper500Logs.Select(x => x.UpperHangFlipper_FixtureCodeTriggerRead).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();

            // =============================================================
            // 3. 并行获取关联表 (代码逻辑不变，注意如果有 ModuleNum 也要带上)
            // =============================================================
            var tasks = new List<Task>();

            // 注意：关联表查询时，也尽量带上 ModuleNum，减少扫描行数
            // 但如果业务允许跨模组关联（比如模组1上料，模组2下料），则不要加 ModuleNum 限制
            // 这里假设是同模组生产：

            var taskUnloadA = Global.repo_UnLoadModuleA_PeriodAbs_500.GetTimeRangeListAsync(
                filter.StartTime, filter.EndTime,
                x => (filter.ModuleNum == null || x.ModuleNum == filter.ModuleNum) && targetProductCodes.Contains(x.UnloadModuleA_ProductCodeTriggerRead),
                limit: targetProductCodes.Count * 2, orderByDesc: isNewestFirst);
            tasks.Add(taskUnloadA);

            var taskUnloadB = Global.repo_UnLoadModuleB_PeriodAbs_500.GetTimeRangeListAsync(
                filter.StartTime, filter.EndTime,
                x => (filter.ModuleNum == null || x.ModuleNum == filter.ModuleNum) && targetProductCodes.Contains(x.UnloadModuleB_ProductCodeTriggerRead),
                limit: targetProductCodes.Count * 2, orderByDesc: isNewestFirst);
            tasks.Add(taskUnloadB);

            var taskFlipper499 = Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_499.GetTimeRangeListAsync(
                filter.StartTime, filter.EndTime.AddHours(2),
                x => (filter.ModuleNum == null || x.ModuleNum == filter.ModuleNum) && targetHangerCodes.Contains(x.LowerFlipper_FixtureCodeTriggerRead),
                limit: targetHangerCodes.Count * 2, orderByDesc: isNewestFirst);
            tasks.Add(taskFlipper499);

            // KPI 也可以传 filter 进去，稍微改造一下 KPI 方法即可 (略)
            // var taskLineKpi = GenerateAllLineKpisAsync(filter, ...); 
            // ...

            await Task.WhenAll(tasks);

            var unloadALogs = taskUnloadA.Result;
            var unloadBLogs = taskUnloadB.Result;
            var flipper499Logs = taskFlipper499.Result;

            // =============================================================
            // 4. 组装 Product
            // =============================================================
            var productList = new List<Product>();

            foreach (var mainLog in flipper500Logs)
            {
                var pCode = mainLog.UpperHangFlipper_ProductCodeTriggerRead;
                var hCode = mainLog.UpperHangFlipper_FixtureCodeTriggerRead;

                bool isFromA = unloadALogs.Any(x => x.UnloadModuleA_ProductCodeTriggerRead == pCode);
                bool isFromB = unloadBLogs.Any(x => x.UnloadModuleB_ProductCodeTriggerRead == pCode);

                DateTime? downTime = null;
                if (!string.IsNullOrEmpty(hCode))
                {
                    var matched499 = flipper499Logs
                        .Where(x => x.LowerFlipper_FixtureCodeTriggerRead == hCode)
                        .Where(x => x.CreatedAt > mainLog.CreatedAt)
                        .OrderBy(x => x.CreatedAt)
                        .FirstOrDefault();
                    downTime = matched499?.CreatedAt;
                }

                string upModule = isFromA ? "上料机A" : (isFromB ? "上料机B" : "未知");

                // 构建对象
                var product = new Product
                {
                    ProductCode = pCode,
                    HangerCode = hCode,
                    ProductProjectNo = mainLog.UpperHangFlipper_ProjectNumberTriggerRead,
                    RawMaterialCategory = mainLog.UpperHangFlipper_MaterialCategoryTriggerRead,
                    AnodeType = mainLog.UpperHangFlipper_AnodeTypeTriggerRead,
                    Color = mainLog.UpperHangFlipper_ColorTriggerRead,
                    UpHangTime = mainLog.CreatedAt,
                    DownHangTime = downTime,
                    Status = downTime.HasValue ? "下翻转" : "生产中",
                    UpHangerModoule = upModule,
                    DnHangerModoule = downTime.HasValue ? "下挂翻转台" : null,
                    ModuleNum = mainLog.ModuleNum,
                    CreatedAt = mainLog.CreatedAt
                };

                // =============================================================
                // 5. 二级过滤 (内存过滤)
                // 这里的字段在数据库查的时候没法过滤，只能组装好对象后再剔除
                // =============================================================

                bool keep = true;

                // 过滤：上料机 (因为主表没有这个字段，只能在这里滤)
                if (!string.IsNullOrEmpty(filter.UpHangerModule))
                {
                    // 简单包含匹配，比如输入"A" 能匹配 "上料机A"
                    if (!upModule.Contains(filter.UpHangerModule)) keep = false;
                }

                // 过滤：下挂时间范围
                if (filter.DownHangTimeStart.HasValue)
                {
                    if (downTime == null || downTime < filter.DownHangTimeStart.Value) keep = false;
                }
                if (filter.DownHangTimeEnd.HasValue)
                {
                    if (downTime == null || downTime > filter.DownHangTimeEnd.Value) keep = false;
                }

                if (keep)
                {
                    productList.Add(product);
                }
            }
            // 注意：KPI 数据的生成逻辑需要单独处理，
            // 因为 KPI 是聚合数据，很难像 Product 这样精确按“颜色”或“挂具号”过滤。
            // 通常 KPI 只响应：时间范围 + 模组号 + (可选的项目号)

            return new ReportResult
            {
                Products = productList,
                // LineKpis = ...,
                // BatchKpis = ...
            };
        }
        // =========================================================================
        // KPI 统计代码 (已增加 ModuleNum 过滤)
        // =========================================================================

        //private static async Task<List<ProductLineKpi>> GenerateAllLineKpisAsync(DateTime start, DateTime end, int moduleNum, int limit, bool orderByDesc)
        //{
            //    var resultList = new List<ProductLineKpi>();

            //    // 1. 上料机 A
            //    var rawA = await Global.repo_UnLoadModuleA_PeriodAbs_5000.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawA.GroupBy(x => x.UnloadModuleA_HourlyProjectNumber).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new ProductLineKpi
            //    {
            //        ModuleNum = moduleNum, // 记录模组号
            //        ProductProjectNo = g.Key,
            //        RecordTime = end,
            //        UpDnHangerModule = "上料机A",
            //        //Capacity = g.Sum(x => SafeIntParse(x.UnloadModuleA_HourlyCapacity1) + SafeIntParse(x.UnloadModuleA_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.UnloadModuleA_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.UnloadModuleA_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.UnloadModuleA_HourlyFaultCount),
            //        SystemNgCount = g.Sum(x => x.UnloadModuleA_HourlySystemNGCount),
            //        MaterialLossCount = g.Sum(x => x.UnloadModuleA_HourlyMaterialLoss)
            //    }));

            //    // 2. 上料机 B
            //    var rawB = await Global.repo_UnLoadModuleB_PeriodAbs_5000.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawB.GroupBy(x => x.UnloadModuleB_HourlyProjectNumber).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new ProductLineKpi
            //    {
            //        ModuleNum = moduleNum,
            //        ProductProjectNo = g.Key,
            //        RecordTime = end,
            //        UpDnHangerModule = "上料机B",
            //        //Capacity = g.Sum(x => SafeIntParse(x.UnloadModuleB_HourlyCapacity1) + SafeIntParse(x.UnloadModuleB_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.UnloadModuleB_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.UnloadModuleB_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.UnloadModuleB_HourlyFaultCount),
            //        SystemNgCount = g.Sum(x => x.UnloadModuleB_HourlySystemNGCount),
            //        MaterialLossCount = g.Sum(x => x.UnloadModuleB_HourlyMaterialLoss)
            //    }));

            //    // 3. 下料机 A (DropModuleA...5000)
            //    var rawDropA = await Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_5000.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawDropA.GroupBy(x => x.DropModuleA_HourlyProjectNumber).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new ProductLineKpi
            //    {
            //        ModuleNum = moduleNum,
            //        ProductProjectNo = g.Key,
            //        RecordTime = end,
            //        UpDnHangerModule = "下料机A",
            //        //Capacity = g.Sum(x => SafeIntParse(x.DropModuleA_HourlyCapacity1) + SafeIntParse(x.DropModuleA_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.DropModuleA_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.DropModuleA_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.DropModuleA_HourlyFaultCount),
            //        SystemNgCount = g.Sum(x => x.DropModuleA_HourlySystemNGCount),
            //        MaterialLossCount = g.Sum(x => x.DropModuleA_HourlyMaterialLoss)
            //    }));

            //    // 4. 下料机 B
            //    var rawDropB = await Global.repo_DropModuleB_PeriodAbs_5000.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawDropB.GroupBy(x => x.DropModuleB_HourlyProjectNumber).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new ProductLineKpi
            //    {
            //        ModuleNum = moduleNum,
            //        ProductProjectNo = g.Key,
            //        RecordTime = end,
            //        UpDnHangerModule = "下料机B",
            //        //Capacity = g.Sum(x => SafeIntParse(x.DropModuleB_HourlyCapacity1) + SafeIntParse(x.DropModuleB_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.DropModuleB_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.DropModuleB_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.DropModuleB_HourlyFaultCount),
            //        SystemNgCount = g.Sum(x => x.DropModuleB_HourlySystemNGCount),
            //        MaterialLossCount = g.Sum(x => x.DropModuleB_HourlyMaterialLoss)
            //    }));

            //    return resultList;
            //}

            //private static async Task<List<BatchKpi>> GenerateAllBatchKpisAsync(DateTime start, DateTime end, int moduleNum, int limit, bool orderByDesc)
            //{
            //    var resultList = new List<BatchKpi>();

            //    // 1. 上翻转台 (5001)
            //    var rawUpper = await Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_5001.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawUpper.GroupBy(x => x.UpperFlipper_HourlyBatch).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new BatchKpi
            //    {
            //        ModuleNum = moduleNum,
            //        BatchNo = g.Key,
            //        RecordTime = end,
            //        Batch = "上翻转台",
            //        ProductProjectNo = g.First().UpperFlipper_HourlyProjectNumber,
            //        ProductTypeFlag = g.First().UpperFlipper_HourlyProductTypeFlag,
            //        AnodeType = g.First().UpperFlipper_HourlyAnodeType,
            //        RawMaterialCategory = g.First().UpperFlipper_HourlyMaterialCategory,
            //        //Capacity = g.Sum(x => SafeIntParse(x.UpperFlipper_HourlyCapacity1) + SafeIntParse(x.UpperFlipper_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.UpperFlipper_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.UpperFlipper_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.UpperFlipper_HourlyFaultCount),
            //        MixedCount = g.Sum(x => x.UpperFlipper_HourlyMixCount),
            //        ScanNgCount = g.Sum(x => x.UpperFlipper_HourlyScanNGCount),
            //        SystemNgCount = g.Sum(x => x.UpperFlipper_HourlySystemFeedbackCount)
            //    }));

            //    // 2. 下翻转台 (5002)
            //    var rawLower = await Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_5002.GetTimeRangeListAsync(
            //        start, end,
            //        x => x.ModuleNum == moduleNum, // <--- 过滤
            //        limit, orderByDesc);

            //    resultList.AddRange(rawLower.GroupBy(x => x.LowerFlipper_HourlyBatch).Where(g => !string.IsNullOrEmpty(g.Key)).Select(g => new BatchKpi
            //    {
            //        ModuleNum = moduleNum,
            //        BatchNo = g.Key,
            //        RecordTime = end,
            //        Batch = "下翻转台",
            //        ProductProjectNo = g.First().LowerFlipper_HourlyProjectNumber,
            //        ProductTypeFlag = g.First().LowerFlipper_HourlyProductTypeFlag,
            //        AnodeType = g.First().LowerFlipper_HourlyAnodeType,
            //        RawMaterialCategory = g.First().LowerFlipper_HourlyMaterialCategory,
            //        //Capacity = g.Sum(x => SafeIntParse(x.LowerFlipper_HourlyCapacity1) + SafeIntParse(x.LowerFlipper_HourlyCapacity2)),
            //        IdleTime = g.Sum(x => x.LowerFlipper_HourlyStandbyTime),
            //        FailureTime = g.Sum(x => x.LowerFlipper_HourlyFaultTime),
            //        FaultCount = g.Sum(x => x.LowerFlipper_HourlyFaultCount),
            //        MixedCount = g.Sum(x => x.LowerFlipper_HourlyMixCount),
            //        ScanNgCount = g.Sum(x => x.LowerFlipper_HourlyScanNGCount),
            //        SystemNgCount = g.Sum(x => x.LowerFlipper_HourlySystemFeedbackCount)
            //    }));

            //    return resultList;
        //}

        private static int SafeIntParse(string input)
        {
            if (string.IsNullOrEmpty(input)) return 0;
            if (int.TryParse(input, out int result)) return result;
            if (double.TryParse(input, out double dResult)) return (int)dResult;
            return 0;
        }
    }

}