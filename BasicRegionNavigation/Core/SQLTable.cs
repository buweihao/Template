using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyDatabase.Table
{
    #region 面向业务的类
    [SugarIndex("ux_product_code", nameof(HangerCode), OrderByType.Asc, IsUnique = false)]
    public class Product
    {
        #region 通用字段
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }
        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;

        #endregion
        // ─────────── 业务字段 ───────────
        [SugarColumn(Length = 64, IsNullable = false, ColumnDescription = "产品码")]
        public string ProductCode { get; set; }

        /// <summary>挂具码</summary>
        [SugarColumn(Length = 64, IsNullable = true, ColumnDescription = "挂具码")]
        public string? HangerCode { get; set; }

        /// <summary>产品上挂位置</summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true, ColumnDescription = "产品上挂位置")]
        public int? ProductUpPosition { get; set; }

        /// <summary>项目编号</summary>
        [SugarColumn(Length = 32, IsNullable = true, ColumnDescription = "项目编号")]
        public string? ProductProjectNo { get; set; }

        /// <summary>原料类别</summary>
        [SugarColumn(Length = 32, IsNullable = true, ColumnDescription = "原料类别")]
        public string? RawMaterialCategory { get; set; }

        /// <summary>阳极类型</summary>
        [SugarColumn(Length = 32, IsNullable = true, ColumnDescription = "阳极类型")]
        public string? AnodeType { get; set; }

        /// <summary>颜色</summary>
        [SugarColumn(Length = 32, IsNullable = true, ColumnDescription = "颜色")]
        public string? Color { get; set; }

        /// <summary>上挂时间</summary>
        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "上挂时间")]
        public DateTime UpHangTime { get; set; }

        /// <summary>下挂时间</summary>
        [SugarColumn(ColumnDataType = "datetime", IsNullable = true, ColumnDescription = "下挂时间")]
        public DateTime? DownHangTime { get; set; }

        /// <summary>状态：上料、上翻转、下翻转、下料</summary>
        [SugarColumn(IsNullable = false, ColumnDescription = "产品状态")]
        public string? Status { get; set; }

        /// <summary>上料、下料机</summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "上料模组")]
        public string? UpHangerModoule { get; set; }

        /// <summary>上料、下料机</summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "下料模组")]
        public string? DnHangerModoule { get; set; }
    }

    public class TableTemplate
    {
        #region 通用字段

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;
        #endregion
    }

    public class ProductLineKpi
    {
        #region 通用字段

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;
        #endregion

        // ─────────── 业务字段 ───────────
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        [SugarColumn(Length = 64, ColumnDescription = "产品项目号 (7 BYTE)")]
        public string ProductProjectNo { get; set; } = null!;


        [SugarColumn(Length = 8, IsNullable = false, ColumnDescription = "产品类型标记 (4 BYTE)")]
        public string ProductTypeFlag { get; set; } = null!;


        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "产能 (DINT)")]
        public int Capacity { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "待机时间 (MIN)")]
        public int IdleTime { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "故障时间 (MIN)")]
        public int FailureTime { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "故障次数")]
        public int FaultCount { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "系统 NG 数量")]
        public int SystemNgCount { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "物料丢失数量")]
        public int MaterialLossCount { get; set; }

        [SugarColumn(IsNullable = false, ColumnDescription = "上下料模组")]
        public string? UpDnHangerModule { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "数据时间戳")]
        public DateTime RecordTime { get; set; }

        [SugarColumn(Length = 16, IsNullable = true, ColumnDescription = "产品类型标记 (4 BYTE)")]
        public string Moudule { get; set; } = null!;
    }

    public class BatchKpi
    {
        #region 通用字段
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;
        #endregion

        // ─────────── 业务字段 ───────────
        [SugarColumn(Length = 64, ColumnDescription = "产品项目号 (7 BYTE)")]
        public string ProductProjectNo { get; set; } = null!;

        [SugarColumn(Length = 64, IsNullable = false, ColumnDescription = "产品类型标记 (4 BYTE)")]
        public string ProductTypeFlag { get; set; } = null!;

        [SugarColumn(Length = 24, IsNullable = false, ColumnDescription = "批次 (12 BYTE)")]
        public string BatchNo { get; set; } = null!;

        [SugarColumn(Length = 8, IsNullable = false, ColumnDescription = "阳极类型 (4 BYTE)")]
        public string AnodeType { get; set; } = null!;

        [SugarColumn(Length = 8, IsNullable = false, ColumnDescription = "原料类别 (4 BYTE)")]
        public string RawMaterialCategory { get; set; } = null!;

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "产能 (DINT)")]
        public int Capacity { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "待机时间 (MIN)")]
        public int IdleTime { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "故障时间 (MIN)")]
        public int FailureTime { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "故障次数")]
        public int FaultCount { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "混料数量")]
        public int MixedCount { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "扫码 NG 数量")]
        public int ScanNgCount { get; set; }

        [SugarColumn(ColumnDataType = "int", IsNullable = false, ColumnDescription = "系统 NG 数量")]
        public int SystemNgCount { get; set; }

        [SugarColumn(Length = 64, IsNullable = false, ColumnDescription = "翻转台")]
        public string? Batch { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "数据时间戳")]
        public DateTime RecordTime { get; set; }
    }

    public class Warning
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;

        [SugarColumn(Length = 32, IsNullable = false, ColumnDescription = "故障设备")]
        public string Device { get; set; } = null!;

        [SugarColumn(Length = 64, IsNullable = false, ColumnDescription = "警告内容")]
        public string WarningMessage { get; set; } = null!;
    }



    public class Trigger()
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;

        [SugarColumn(Length = 32, IsNullable = false, ColumnDescription = "触发类型")]
        public string TriggerTpye { get; set; } = string.Empty;

        [SugarColumn(Length = 32, IsNullable = false, ColumnDescription = "触发类型")]
        public string TriggerInfo { get; set; } = string.Empty;
    }

    public class User
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long Id { get; set; }

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [SugarColumn(IsNullable = false, ColumnDescription = "姓名")]
        public string Name { get; set; } = "-";

        [SugarColumn(IsNullable = false, ColumnDescription = "部门")]
        public string Department { get; set; } = "-";

        [SugarColumn(Length = 32, IsNullable = false, ColumnDescription = "角色")]
        public string Role { get; set; } = "-";

        [SugarColumn(Length = 32, IsNullable = false, ColumnDescription = "电话")]
        public string Phone { get; set; } = "-";

        [SugarColumn(Length = 64, IsNullable = false, ColumnDescription = "邮箱")]
        public string Email { get; set; } = "-";

        [SugarColumn(Length = 128, IsNullable = false, ColumnDescription = "密码")]
        public string Password { get; set; } = "-";
    }





    #endregion

}
