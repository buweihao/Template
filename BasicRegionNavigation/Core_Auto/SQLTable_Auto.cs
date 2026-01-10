using MyDatabase.Table;
using SqlSugar;
using System;
using System.Text.Json.Serialization;

namespace Core
{
    public class UnLoadModuleA_PeriodAbs_500 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上料机A产品码触发读取")]
        public string UnloadModuleA_ProductCodeTriggerRead { get; set; }
    }

    public class UnLoadModuleA_PeriodAbs_0_501 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上料机A小时产品项目号")]
        public string UnloadModuleA_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] UnloadModuleA_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] UnloadModuleA_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时待机时间")]
        public int UnloadModuleA_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时故障时间")]
        public int UnloadModuleA_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时故障次数")]
        public short UnloadModuleA_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时系统NG数量数量")]
        public short UnloadModuleA_HourlySystemNGCount { get; set; }
        [SugarColumn(ColumnDescription = "上料机A小时物料丢失")]
        public short UnloadModuleA_HourlyMaterialLoss { get; set; }
    }

    public class UnLoadModuleA_PeriodAbs_0_5 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上料机A转产触发")]
        public bool UnloadModuleA_ProductionConversionTriggered { get; set; }
    }

    public class UnLoadModuleB_PeriodAbs_500 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上料机B产品码触发读取")]
        public string UnloadModuleB_ProductCodeTriggerRead { get; set; }
    }

    public class UnLoadModuleB_PeriodAbs_0_501 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上料机B小时产品项目号")]
        public string UnloadModuleB_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] UnloadModuleB_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] UnloadModuleB_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时待机时间")]
        public int UnloadModuleB_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时故障时间")]
        public int UnloadModuleB_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时故障次数")]
        public short UnloadModuleB_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时系统NG数量数量")]
        public short UnloadModuleB_HourlySystemNGCount { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时物料丢失")]
        public short UnloadModuleB_HourlyMaterialLoss { get; set; }
    }

    public class DropModuleA_Hang_Flipper_PeriodAbs_500 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上挂翻转台产品码触发读取")]
        public string UpperHangFlipper_ProductCodeTriggerRead { get; set; }
        [SugarColumn(ColumnDescription = "上挂翻转台挂具码触发读取")]
        public string UpperHangFlipper_FixtureCodeTriggerRead { get; set; }
        [SugarColumn(ColumnDescription = "上挂翻转台项目编号触发读取")]
        public string UpperHangFlipper_ProjectNumberTriggerRead { get; set; }
        [SugarColumn(ColumnDescription = "上挂翻转台原料类别触发读取")]
        public string UpperHangFlipper_MaterialCategoryTriggerRead { get; set; }
        [SugarColumn(ColumnDescription = "上挂翻转台阳极类型触发读取")]
        public string UpperHangFlipper_AnodeTypeTriggerRead { get; set; }
        [SugarColumn(ColumnDescription = "上挂翻转台颜色触发读取")]
        public string UpperHangFlipper_ColorTriggerRead { get; set; }
    }

    public class DropModuleA_Hang_Flipper_PeriodAbs_499 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "下挂翻转台挂具码触发读取")]
        public string LowerFlipper_FixtureCodeTriggerRead { get; set; }
    }

    public class DropModuleA_Hang_Flipper_PeriodAbs_0_5 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "下料机A小时产品项目号")]
        public string DropModuleA_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] DropModuleA_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] DropModuleA_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时待机时间")]
        public int DropModuleA_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时故障时间")]
        public int DropModuleA_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时故障次数")]
        public short DropModuleA_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时系统NG数量数量")]
        public short DropModuleA_HourlySystemNGCount { get; set; }
        [SugarColumn(ColumnDescription = "下料机A小时物料丢失")]
        public short DropModuleA_HourlyMaterialLoss { get; set; }
    }

    public class DropModuleA_Hang_Flipper_PeriodAbs_0_501 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "上翻转台小时产品类型标记")]
        public string UpperFlipper_HourlyProductTypeFlag { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时产品项目号")]
        public string UpperFlipper_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时批次")]
        public string UpperFlipper_HourlyBatch { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时阳极类型")]
        public string UpperFlipper_HourlyAnodeType { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时原料类别")]
        public string UpperFlipper_HourlyMaterialCategory { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] UpperFlipper_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] UpperFlipper_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时待机时间")]
        public int UpperFlipper_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时故障时间")]
        public int UpperFlipper_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时故障次数")]
        public short UpperFlipper_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时混料数量")]
        public short UpperFlipper_HourlyMixCount { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时扫码NG数量")]
        public short UpperFlipper_HourlyScanNGCount { get; set; }
        [SugarColumn(ColumnDescription = "上翻转台小时系统反馈数量")]
        public short UpperFlipper_HourlySystemFeedbackCount { get; set; }
    }

    public class DropModuleA_Hang_Flipper_PeriodAbs_0_502 : TableTemplate
    {
        [SugarColumn(ColumnDescription = "下翻转台小时产品类型标记")]
        public string LowerFlipper_HourlyProductTypeFlag { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时产品项目号")]
        public string LowerFlipper_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时批次")]
        public string LowerFlipper_HourlyBatch { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时阳极类型")]
        public string LowerFlipper_HourlyAnodeType { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时原料类别")]
        public string LowerFlipper_HourlyMaterialCategory { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] LowerFlipper_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] LowerFlipper_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时产能辅助码1")]
        public int LowerFlipper_HourlyCapacityHelper1 { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时产能辅助码2")]
        public int LowerFlipper_HourlyCapacityHelper2 { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时待机时间")]
        public int LowerFlipper_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时故障时间")]
        public int LowerFlipper_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时故障次数")]
        public short LowerFlipper_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时混料数量")]
        public short LowerFlipper_HourlyMixCount { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时扫码NG数量")]
        public short LowerFlipper_HourlyScanNGCount { get; set; }
        [SugarColumn(ColumnDescription = "下翻转台小时系统反馈数量")]
        public short LowerFlipper_HourlySystemFeedbackCount { get; set; }
    }

    public class DropModuleB_PeriodAbs_0_5 : TableTemplate
    {

        [SugarColumn(ColumnDataType = "datetime", IsNullable = false, ColumnDescription = "创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [SugarColumn(IsNullable = false, ColumnDescription = "所属模组")]
        public int ModuleNum { get; set; } = 0;

        [SugarColumn(ColumnDescription = "下料机B小时产品项目号")]
        public string DropModuleB_HourlyProjectNumber { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时产能1", IsJson = true, ColumnDataType = "longtext")]
        public int[] DropModuleB_HourlyCapacity1 { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时产能2", IsJson = true, ColumnDataType = "longtext")]
        public int[] DropModuleB_HourlyCapacity2 { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时待机时间")]
        public int DropModuleB_HourlyStandbyTime { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时故障时间")]
        public int DropModuleB_HourlyFaultTime { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时故障次数")]
        public short DropModuleB_HourlyFaultCount { get; set; }
        [SugarColumn(ColumnDescription = "下料机B小时系统NG数量数量")]
        public short DropModuleB_HourlySystemNGCount { get; set; }
        [SugarColumn(ColumnDescription = "上料机B小时物料丢失")]
        public short DropModuleB_HourlyMaterialLoss { get; set; }
    }

}