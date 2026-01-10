using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Text;
using System.Linq;
using System.Reflection;
using System.Windows.Data;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;

namespace Core
{
    // Numeric Byte Order: CDAB
    // String Byte Order:  BADC
    public partial class PLCPointProperty : ObservableObject
    {
        public static PLCPointProperty Instance { get; } = new PLCPointProperty();

        private PLCPointProperty()
        {
            InitializePropertyMap();
            UpdateAllPropertyCaches();
            _ = Task.Run(ProcessLogQueue);
        }

        private int _frequency = 1000;
        public int Frequency
        {
            get => _frequency;
            set
            {
                if (SetProperty(ref _frequency, value)) StartAllTasks();
            }
        }

        // ================== 录制逻辑 (Recording) ==================
        private string _recordState = "Stopped";
        public string RecordState
        {
            get => _recordState;
            set
            {
                if (SetProperty(ref _recordState, value)) IsRecording = (value == "Recording");
            }
        }
        public bool IsRecording { get; private set; }

        private ConcurrentQueue<string> _logQueue = new ConcurrentQueue<string>();
        private class LogMetadata { public string KeyName; public string Address; public string Type; public PropertyInfo Info; }
        private Dictionary<string, LogMetadata> _logMetadata = new Dictionary<string, LogMetadata>();

        private async Task ProcessLogQueue()
        {
            while (true)
            {
                try
                {
                    if (_logQueue.IsEmpty) { await Task.Delay(200); continue; }
                    var lines = new List<string>();
                    while (_logQueue.TryDequeue(out var line)) lines.Add(line);
                    if (lines.Count > 0)
                    {
                        string path = $"Log_{DateTime.Now:yyyyMMdd}.csv";
                        using (var sw = new StreamWriter(path, true, new System.Text.UTF8Encoding(true)))
                        {
                            foreach (var line in lines) sw.WriteLine(line);
                        }
                    }
                }
                catch { await Task.Delay(1000); }
            }
        }

        // ================== 1. 映射配置区域 ==================
        private Dictionary<string, PropertyInfo> _reflectionCache = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, string> _nameMapping = new Dictionary<string, string>();

        private void InitializePropertyMap()
        {
            _nameMapping.Add(nameof(CurrentUnloadModuleA_DeviceStatus), "UnloadModuleA_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_TotalCapacity), "UnloadModuleA_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ProjectNumber), "UnloadModuleA_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ProductCategory), "UnloadModuleA_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_AnodeType), "UnloadModuleA_AnodeType_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ProductColor), "UnloadModuleA_ProductColor_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_MaterialCategory), "UnloadModuleA_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_SandblastingLine), "UnloadModuleA_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_SensorFault), "UnloadModuleA_SensorFault_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ComponentFault), "UnloadModuleA_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_TraceCommError), "UnloadModuleA_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_MasterCommError), "UnloadModuleA_MasterCommError_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ProductCodeTriggerRead), "UnloadModuleA_ProductCodeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyProjectNumber), "UnloadModuleA_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyCapacity1), "UnloadModuleA_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyCapacity2), "UnloadModuleA_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyStandbyTime), "UnloadModuleA_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyFaultTime), "UnloadModuleA_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyFaultCount), "UnloadModuleA_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlySystemNGCount), "UnloadModuleA_HourlySystemNGCount_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_HourlyMaterialLoss), "UnloadModuleA_HourlyMaterialLoss_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleA_ProductionConversionTriggered), "UnloadModuleA_ProductionConversionTriggered_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_DeviceStatus), "UnloadModuleB_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_TotalCapacity), "UnloadModuleB_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_ProjectNumber), "UnloadModuleB_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_ProductCategory), "UnloadModuleB_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_AnodeType), "UnloadModuleB_AnodeType_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_ProductColor), "UnloadModuleB_ProductColor_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_MaterialCategory), "UnloadModuleB_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_SandblastingLine), "UnloadModuleB_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_SensorFault), "UnloadModuleB_SensorFault_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_ComponentFault), "UnloadModuleB_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_TraceCommError), "UnloadModuleB_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_MasterCommError), "UnloadModuleB_MasterCommError_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_ProductCodeTriggerRead), "UnloadModuleB_ProductCodeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyProjectNumber), "UnloadModuleB_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyCapacity1), "UnloadModuleB_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyCapacity2), "UnloadModuleB_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyStandbyTime), "UnloadModuleB_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyFaultTime), "UnloadModuleB_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyFaultCount), "UnloadModuleB_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlySystemNGCount), "UnloadModuleB_HourlySystemNGCount_M");
            _nameMapping.Add(nameof(CurrentUnloadModuleB_HourlyMaterialLoss), "UnloadModuleB_HourlyMaterialLoss_M");
            _nameMapping.Add(nameof(CurrentLoadingPier1_Status), "LoadingPier1_Status_M");
            _nameMapping.Add(nameof(CurrentLoadingPier2_Status), "LoadingPier2_Status_M");
            _nameMapping.Add(nameof(CurrentHangingOKPier), "HangingOKPier_M");
            _nameMapping.Add(nameof(CurrentPlaceNGPier), "PlaceNGPier_M");
            _nameMapping.Add(nameof(CurrentUnhangingOKPier), "UnhangingOKPier_M");
            _nameMapping.Add(nameof(CurrentUnloadingPier1_Status), "UnloadingPier1_Status_M");
            _nameMapping.Add(nameof(CurrentUnloadingPier2_Status), "UnloadingPier2_Status_M");
            _nameMapping.Add(nameof(CurrentLoadProductRobot_Status), "LoadProductRobot_Status_M");
            _nameMapping.Add(nameof(CurrentLoadFixtureRobot_Status), "LoadFixtureRobot_Status_M");
            _nameMapping.Add(nameof(CurrentUnloadProductRobot_Status), "UnloadProductRobot_Status_M");
            _nameMapping.Add(nameof(CurrentUnloadFixtureRobot_Status), "UnloadFixtureRobot_Status_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_DeviceStatus), "DropModuleA_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_DeviceStatus), "UpperFlipper_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_DeviceStatus), "LowerFlipper_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_TotalCapacity), "DropModuleA_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_TotalCapacity), "UpperFlipper_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_TotalCapacity), "LowerFlipper_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_ProjectNumber), "DropModuleA_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_ProductCategory), "DropModuleA_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_AnodeType), "DropModuleA_AnodeType_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_ProductColor), "DropModuleA_ProductColor_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_MaterialCategory), "DropModuleA_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_SandblastingLine), "DropModuleA_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_ProjectNumber), "UpperFlipper_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_ProductCategory), "UpperFlipper_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_AnodeType), "UpperFlipper_AnodeType_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_ProductColor), "UpperFlipper_ProductColor_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_MaterialCategory), "UpperFlipper_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_SandblastingLine), "UpperFlipper_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_ProjectNumber), "LowerFlipper_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_ProductCategory), "LowerFlipper_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_AnodeType), "LowerFlipper_AnodeType_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_ProductColor), "LowerFlipper_ProductColor_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_MaterialCategory), "LowerFlipper_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_SandblastingLine), "LowerFlipper_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_SensorFault), "DropModuleA_SensorFault_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_ComponentFault), "DropModuleA_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_TraceCommError), "DropModuleA_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_MasterCommError), "DropModuleA_MasterCommError_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_SensorFault), "UpperFlipper_SensorFault_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_ComponentFault), "UpperFlipper_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_TraceCommError), "UpperFlipper_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HMI_DataExchangeFault), "UpperFlipper_HMI_DataExchangeFault_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_Robot_DataExchangeFault), "UpperFlipper_Robot_DataExchangeFault_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_SensorFault), "LowerFlipper_SensorFault_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_ComponentFault), "LowerFlipper_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_TraceCommError), "LowerFlipper_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HMI_DataExchangeFault), "LowerFlipper_HMI_DataExchangeFault_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_Robot_DataExchangeFault), "LowerFlipper_Robot_DataExchangeFault_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_ProductCodeTriggerRead), "UpperHangFlipper_ProductCodeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_FixtureCodeTriggerRead), "UpperHangFlipper_FixtureCodeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_ProjectNumberTriggerRead), "UpperHangFlipper_ProjectNumberTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_MaterialCategoryTriggerRead), "UpperHangFlipper_MaterialCategoryTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_AnodeTypeTriggerRead), "UpperHangFlipper_AnodeTypeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentUpperHangFlipper_ColorTriggerRead), "UpperHangFlipper_ColorTriggerRead_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_FixtureCodeTriggerRead), "LowerFlipper_FixtureCodeTriggerRead_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyProjectNumber), "DropModuleA_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyCapacity1), "DropModuleA_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyCapacity2), "DropModuleA_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyStandbyTime), "DropModuleA_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyFaultTime), "DropModuleA_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyFaultCount), "DropModuleA_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlySystemNGCount), "DropModuleA_HourlySystemNGCount_M");
            _nameMapping.Add(nameof(CurrentDropModuleA_HourlyMaterialLoss), "DropModuleA_HourlyMaterialLoss_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyProductTypeFlag), "UpperFlipper_HourlyProductTypeFlag_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyProjectNumber), "UpperFlipper_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyBatch), "UpperFlipper_HourlyBatch_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyAnodeType), "UpperFlipper_HourlyAnodeType_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyMaterialCategory), "UpperFlipper_HourlyMaterialCategory_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyCapacity1), "UpperFlipper_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyCapacity2), "UpperFlipper_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyStandbyTime), "UpperFlipper_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyFaultTime), "UpperFlipper_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyFaultCount), "UpperFlipper_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyMixCount), "UpperFlipper_HourlyMixCount_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlyScanNGCount), "UpperFlipper_HourlyScanNGCount_M");
            _nameMapping.Add(nameof(CurrentUpperFlipper_HourlySystemFeedbackCount), "UpperFlipper_HourlySystemFeedbackCount_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyProductTypeFlag), "LowerFlipper_HourlyProductTypeFlag_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyProjectNumber), "LowerFlipper_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyBatch), "LowerFlipper_HourlyBatch_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyAnodeType), "LowerFlipper_HourlyAnodeType_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyMaterialCategory), "LowerFlipper_HourlyMaterialCategory_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyCapacity1), "LowerFlipper_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyCapacity2), "LowerFlipper_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyCapacityHelper1), "LowerFlipper_HourlyCapacityHelper1_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyCapacityHelper2), "LowerFlipper_HourlyCapacityHelper2_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyStandbyTime), "LowerFlipper_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyFaultTime), "LowerFlipper_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyFaultCount), "LowerFlipper_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyMixCount), "LowerFlipper_HourlyMixCount_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlyScanNGCount), "LowerFlipper_HourlyScanNGCount_M");
            _nameMapping.Add(nameof(CurrentLowerFlipper_HourlySystemFeedbackCount), "LowerFlipper_HourlySystemFeedbackCount_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_DeviceStatus), "DropModuleB_DeviceStatus_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_TotalCapacity), "DropModuleB_TotalCapacity_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_ProjectNumber), "DropModuleB_ProjectNumber_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_ProductCategory), "DropModuleB_ProductCategory_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_AnodeType), "DropModuleB_AnodeType_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_ProductColor), "DropModuleB_ProductColor_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_MaterialCategory), "DropModuleB_MaterialCategory_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_SandblastingLine), "DropModuleB_SandblastingLine_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_SensorFault), "DropModuleB_SensorFault_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_ComponentFault), "DropModuleB_ComponentFault_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_TraceCommError), "DropModuleB_TraceCommError_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_MasterCommError), "DropModuleB_MasterCommError_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyProjectNumber), "DropModuleB_HourlyProjectNumber_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyCapacity1), "DropModuleB_HourlyCapacity1_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyCapacity2), "DropModuleB_HourlyCapacity2_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyStandbyTime), "DropModuleB_HourlyStandbyTime_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyFaultTime), "DropModuleB_HourlyFaultTime_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyFaultCount), "DropModuleB_HourlyFaultCount_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlySystemNGCount), "DropModuleB_HourlySystemNGCount_M");
            _nameMapping.Add(nameof(CurrentDropModuleB_HourlyMaterialLoss), "DropModuleB_HourlyMaterialLoss_M");

            _logMetadata["UnloadModuleA_DeviceStatus_M1"] = new LogMetadata { KeyName = "上料机A设备状态", Address = "D7004", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleA_DeviceStatus_M1") };
            _logMetadata["UnloadModuleA_TotalCapacity_M1"] = new LogMetadata { KeyName = "上料机A设备总产能", Address = "D6764", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleA_TotalCapacity_M1") };
            _logMetadata["UnloadModuleA_ProjectNumber_M1"] = new LogMetadata { KeyName = "上料机A项目编号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_ProjectNumber_M1") };
            _logMetadata["UnloadModuleA_ProductCategory_M1"] = new LogMetadata { KeyName = "上料机A产品类别", Address = "D7410", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_ProductCategory_M1") };
            _logMetadata["UnloadModuleA_AnodeType_M1"] = new LogMetadata { KeyName = "上料机A阳极类型", Address = "D7420", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_AnodeType_M1") };
            _logMetadata["UnloadModuleA_ProductColor_M1"] = new LogMetadata { KeyName = "上料机A产品颜色", Address = "D7425", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_ProductColor_M1") };
            _logMetadata["UnloadModuleA_MaterialCategory_M1"] = new LogMetadata { KeyName = "上料机A原料类别", Address = "D7430", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_MaterialCategory_M1") };
            _logMetadata["UnloadModuleA_SandblastingLine_M1"] = new LogMetadata { KeyName = "上料机A喷砂线体", Address = "D7435", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_SandblastingLine_M1") };
            _logMetadata["UnloadModuleA_SensorFault_M1"] = new LogMetadata { KeyName = "上料机A传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleA_SensorFault_M1") };
            _logMetadata["UnloadModuleA_ComponentFault_M1"] = new LogMetadata { KeyName = "上料机A元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleA_ComponentFault_M1") };
            _logMetadata["UnloadModuleA_TraceCommError_M1"] = new LogMetadata { KeyName = "上料机A与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleA_TraceCommError_M1") };
            _logMetadata["UnloadModuleA_MasterCommError_M1"] = new LogMetadata { KeyName = "上料机A与总控通讯异常", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleA_MasterCommError_M1") };
            _logMetadata["UnloadModuleA_ProductCodeTriggerRead_M1"] = new LogMetadata { KeyName = "上料机A产品码触发读取", Address = "D5100", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_ProductCodeTriggerRead_M1") };
            _logMetadata["UnloadModuleA_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "上料机A小时产品项目号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleA_HourlyProjectNumber_M1") };
            _logMetadata["UnloadModuleA_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "上料机A小时产能1", Address = "D6700", Type = "INT[]", Info = this.GetType().GetProperty("UnloadModuleA_HourlyCapacity1_M1") };
            _logMetadata["UnloadModuleA_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "上料机A小时产能2", Address = "D6730", Type = "INT[]", Info = this.GetType().GetProperty("UnloadModuleA_HourlyCapacity2_M1") };
            _logMetadata["UnloadModuleA_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "上料机A小时待机时间", Address = "D6766", Type = "INT", Info = this.GetType().GetProperty("UnloadModuleA_HourlyStandbyTime_M1") };
            _logMetadata["UnloadModuleA_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "上料机A小时故障时间", Address = "D6966", Type = "INT", Info = this.GetType().GetProperty("UnloadModuleA_HourlyFaultTime_M1") };
            _logMetadata["UnloadModuleA_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "上料机A小时故障次数", Address = "D6998", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleA_HourlyFaultCount_M1") };
            _logMetadata["UnloadModuleA_HourlySystemNGCount_M1"] = new LogMetadata { KeyName = "上料机A小时系统NG数量数量", Address = "D4752", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleA_HourlySystemNGCount_M1") };
            _logMetadata["UnloadModuleA_HourlyMaterialLoss_M1"] = new LogMetadata { KeyName = "上料机A小时物料丢失", Address = "D6999", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleA_HourlyMaterialLoss_M1") };
            _logMetadata["UnloadModuleA_ProductionConversionTriggered_M1"] = new LogMetadata { KeyName = "上料机A转产触发", Address = "8688", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleA_ProductionConversionTriggered_M1") };
            _logMetadata["UnloadModuleB_DeviceStatus_M1"] = new LogMetadata { KeyName = "上料机B设备状态", Address = "D7004", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleB_DeviceStatus_M1") };
            _logMetadata["UnloadModuleB_TotalCapacity_M1"] = new LogMetadata { KeyName = "上料机B设备总产能", Address = "D6764", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleB_TotalCapacity_M1") };
            _logMetadata["UnloadModuleB_ProjectNumber_M1"] = new LogMetadata { KeyName = "上料机B项目编号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_ProjectNumber_M1") };
            _logMetadata["UnloadModuleB_ProductCategory_M1"] = new LogMetadata { KeyName = "上料机B产品类别", Address = "D7410", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_ProductCategory_M1") };
            _logMetadata["UnloadModuleB_AnodeType_M1"] = new LogMetadata { KeyName = "上料机B阳极类型", Address = "D7420", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_AnodeType_M1") };
            _logMetadata["UnloadModuleB_ProductColor_M1"] = new LogMetadata { KeyName = "上料机B产品颜色", Address = "D7425", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_ProductColor_M1") };
            _logMetadata["UnloadModuleB_MaterialCategory_M1"] = new LogMetadata { KeyName = "上料机B原料类别", Address = "D7430", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_MaterialCategory_M1") };
            _logMetadata["UnloadModuleB_SandblastingLine_M1"] = new LogMetadata { KeyName = "上料机B喷砂线体", Address = "D7435", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_SandblastingLine_M1") };
            _logMetadata["UnloadModuleB_SensorFault_M1"] = new LogMetadata { KeyName = "上料机B传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleB_SensorFault_M1") };
            _logMetadata["UnloadModuleB_ComponentFault_M1"] = new LogMetadata { KeyName = "上料机B元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleB_ComponentFault_M1") };
            _logMetadata["UnloadModuleB_TraceCommError_M1"] = new LogMetadata { KeyName = "上料机B与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleB_TraceCommError_M1") };
            _logMetadata["UnloadModuleB_MasterCommError_M1"] = new LogMetadata { KeyName = "上料机B与总控通讯异常", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("UnloadModuleB_MasterCommError_M1") };
            _logMetadata["UnloadModuleB_ProductCodeTriggerRead_M1"] = new LogMetadata { KeyName = "上料机B产品码触发读取", Address = "D5100", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_ProductCodeTriggerRead_M1") };
            _logMetadata["UnloadModuleB_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "上料机B小时产品项目号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("UnloadModuleB_HourlyProjectNumber_M1") };
            _logMetadata["UnloadModuleB_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "上料机B小时产能1", Address = "D6700", Type = "INT[]", Info = this.GetType().GetProperty("UnloadModuleB_HourlyCapacity1_M1") };
            _logMetadata["UnloadModuleB_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "上料机B小时产能2", Address = "D6730", Type = "INT[]", Info = this.GetType().GetProperty("UnloadModuleB_HourlyCapacity2_M1") };
            _logMetadata["UnloadModuleB_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "上料机B小时待机时间", Address = "D6766", Type = "INT", Info = this.GetType().GetProperty("UnloadModuleB_HourlyStandbyTime_M1") };
            _logMetadata["UnloadModuleB_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "上料机B小时故障时间", Address = "D6966", Type = "INT", Info = this.GetType().GetProperty("UnloadModuleB_HourlyFaultTime_M1") };
            _logMetadata["UnloadModuleB_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "上料机B小时故障次数", Address = "D6998", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleB_HourlyFaultCount_M1") };
            _logMetadata["UnloadModuleB_HourlySystemNGCount_M1"] = new LogMetadata { KeyName = "下料机B小时系统NG数量数量", Address = "D4752", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleB_HourlySystemNGCount_M1") };
            _logMetadata["UnloadModuleB_HourlyMaterialLoss_M1"] = new LogMetadata { KeyName = "上料机B小时物料丢失", Address = "D6999", Type = "SHORT", Info = this.GetType().GetProperty("UnloadModuleB_HourlyMaterialLoss_M1") };
            _logMetadata["LoadingPier1_Status_M1"] = new LogMetadata { KeyName = "上料墩子1状态", Address = "15202", Type = "BOOL", Info = this.GetType().GetProperty("LoadingPier1_Status_M1") };
            _logMetadata["LoadingPier2_Status_M1"] = new LogMetadata { KeyName = "上料墩子2状态", Address = "15203", Type = "BOOL", Info = this.GetType().GetProperty("LoadingPier2_Status_M1") };
            _logMetadata["HangingOKPier_M1"] = new LogMetadata { KeyName = "上挂OK工位墩子", Address = "15204", Type = "BOOL", Info = this.GetType().GetProperty("HangingOKPier_M1") };
            _logMetadata["PlaceNGPier_M1"] = new LogMetadata { KeyName = "放NG工位墩子", Address = "15205", Type = "BOOL", Info = this.GetType().GetProperty("PlaceNGPier_M1") };
            _logMetadata["UnhangingOKPier_M1"] = new LogMetadata { KeyName = "下挂OK工位墩子", Address = "15206", Type = "BOOL", Info = this.GetType().GetProperty("UnhangingOKPier_M1") };
            _logMetadata["UnloadingPier1_Status_M1"] = new LogMetadata { KeyName = "下料墩子1状态", Address = "15207", Type = "BOOL", Info = this.GetType().GetProperty("UnloadingPier1_Status_M1") };
            _logMetadata["UnloadingPier2_Status_M1"] = new LogMetadata { KeyName = "下料墩子2状态", Address = "15208", Type = "BOOL", Info = this.GetType().GetProperty("UnloadingPier2_Status_M1") };
            _logMetadata["LoadProductRobot_Status_M1"] = new LogMetadata { KeyName = "上产品机械手状态", Address = "D7000", Type = "SHORT", Info = this.GetType().GetProperty("LoadProductRobot_Status_M1") };
            _logMetadata["LoadFixtureRobot_Status_M1"] = new LogMetadata { KeyName = "上挂具机械手状态", Address = "D7001", Type = "SHORT", Info = this.GetType().GetProperty("LoadFixtureRobot_Status_M1") };
            _logMetadata["UnloadProductRobot_Status_M1"] = new LogMetadata { KeyName = "下产品机械手状态", Address = "D7002", Type = "SHORT", Info = this.GetType().GetProperty("UnloadProductRobot_Status_M1") };
            _logMetadata["UnloadFixtureRobot_Status_M1"] = new LogMetadata { KeyName = "下挂具机械手状态", Address = "D7003", Type = "SHORT", Info = this.GetType().GetProperty("UnloadFixtureRobot_Status_M1") };
            _logMetadata["DropModuleA_DeviceStatus_M1"] = new LogMetadata { KeyName = "下料机A设备状态", Address = "D7004", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleA_DeviceStatus_M1") };
            _logMetadata["UpperFlipper_DeviceStatus_M1"] = new LogMetadata { KeyName = "上翻转台设备状态", Address = "D7005", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_DeviceStatus_M1") };
            _logMetadata["LowerFlipper_DeviceStatus_M1"] = new LogMetadata { KeyName = "下翻转台设备状态", Address = "D7006", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_DeviceStatus_M1") };
            _logMetadata["DropModuleA_TotalCapacity_M1"] = new LogMetadata { KeyName = "下料机A设备总产能", Address = "D6090", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleA_TotalCapacity_M1") };
            _logMetadata["UpperFlipper_TotalCapacity_M1"] = new LogMetadata { KeyName = "上翻转台设备总产能", Address = "D844", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_TotalCapacity_M1") };
            _logMetadata["LowerFlipper_TotalCapacity_M1"] = new LogMetadata { KeyName = "下翻转台设备总产能", Address = "D596", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_TotalCapacity_M1") };
            _logMetadata["DropModuleA_ProjectNumber_M1"] = new LogMetadata { KeyName = "下料机A项目编号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_ProjectNumber_M1") };
            _logMetadata["DropModuleA_ProductCategory_M1"] = new LogMetadata { KeyName = "下料机A产品类别", Address = "D7410", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_ProductCategory_M1") };
            _logMetadata["DropModuleA_AnodeType_M1"] = new LogMetadata { KeyName = "下料机A阳极类型", Address = "D7420", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_AnodeType_M1") };
            _logMetadata["DropModuleA_ProductColor_M1"] = new LogMetadata { KeyName = "下料机A产品颜色", Address = "D7425", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_ProductColor_M1") };
            _logMetadata["DropModuleA_MaterialCategory_M1"] = new LogMetadata { KeyName = "下料机A原料类别", Address = "D7430", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_MaterialCategory_M1") };
            _logMetadata["DropModuleA_SandblastingLine_M1"] = new LogMetadata { KeyName = "下料机A喷砂线体", Address = "D7435", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_SandblastingLine_M1") };
            _logMetadata["UpperFlipper_ProjectNumber_M1"] = new LogMetadata { KeyName = "上翻转台项目编号", Address = "D7100", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_ProjectNumber_M1") };
            _logMetadata["UpperFlipper_ProductCategory_M1"] = new LogMetadata { KeyName = "上翻转台产品类别", Address = "D7110", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_ProductCategory_M1") };
            _logMetadata["UpperFlipper_AnodeType_M1"] = new LogMetadata { KeyName = "上翻转台阳极类型", Address = "D7120", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_AnodeType_M1") };
            _logMetadata["UpperFlipper_ProductColor_M1"] = new LogMetadata { KeyName = "上翻转台产品颜色", Address = "D7125", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_ProductColor_M1") };
            _logMetadata["UpperFlipper_MaterialCategory_M1"] = new LogMetadata { KeyName = "上翻转台原料类别", Address = "D7130", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_MaterialCategory_M1") };
            _logMetadata["UpperFlipper_SandblastingLine_M1"] = new LogMetadata { KeyName = "上翻转台喷砂线体", Address = "D7135", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_SandblastingLine_M1") };
            _logMetadata["LowerFlipper_ProjectNumber_M1"] = new LogMetadata { KeyName = "下翻转台项目编号", Address = "D2830", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_ProjectNumber_M1") };
            _logMetadata["LowerFlipper_ProductCategory_M1"] = new LogMetadata { KeyName = "下翻转台产品类别", Address = "D2835", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_ProductCategory_M1") };
            _logMetadata["LowerFlipper_AnodeType_M1"] = new LogMetadata { KeyName = "下翻转台阳极类型", Address = "D2837", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_AnodeType_M1") };
            _logMetadata["LowerFlipper_ProductColor_M1"] = new LogMetadata { KeyName = "下翻转台产品颜色", Address = "D2840", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_ProductColor_M1") };
            _logMetadata["LowerFlipper_MaterialCategory_M1"] = new LogMetadata { KeyName = "下翻转台原料类别", Address = "D2843", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_MaterialCategory_M1") };
            _logMetadata["LowerFlipper_SandblastingLine_M1"] = new LogMetadata { KeyName = "下翻转台喷砂线体", Address = "D2846", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_SandblastingLine_M1") };
            _logMetadata["DropModuleA_SensorFault_M1"] = new LogMetadata { KeyName = "下料机A传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleA_SensorFault_M1") };
            _logMetadata["DropModuleA_ComponentFault_M1"] = new LogMetadata { KeyName = "下料机A元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleA_ComponentFault_M1") };
            _logMetadata["DropModuleA_TraceCommError_M1"] = new LogMetadata { KeyName = "下料机A与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleA_TraceCommError_M1") };
            _logMetadata["DropModuleA_MasterCommError_M1"] = new LogMetadata { KeyName = "下料机A与总控通讯异常", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleA_MasterCommError_M1") };
            _logMetadata["UpperFlipper_SensorFault_M1"] = new LogMetadata { KeyName = "上翻转台传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("UpperFlipper_SensorFault_M1") };
            _logMetadata["UpperFlipper_ComponentFault_M1"] = new LogMetadata { KeyName = "上翻转台元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("UpperFlipper_ComponentFault_M1") };
            _logMetadata["UpperFlipper_TraceCommError_M1"] = new LogMetadata { KeyName = "上翻转台与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("UpperFlipper_TraceCommError_M1") };
            _logMetadata["UpperFlipper_HMI_DataExchangeFault_M1"] = new LogMetadata { KeyName = "上翻转台与上位机数据交互故障", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("UpperFlipper_HMI_DataExchangeFault_M1") };
            _logMetadata["UpperFlipper_Robot_DataExchangeFault_M1"] = new LogMetadata { KeyName = "上翻转台与机械手数据交互故障", Address = "15296", Type = "BOOL", Info = this.GetType().GetProperty("UpperFlipper_Robot_DataExchangeFault_M1") };
            _logMetadata["LowerFlipper_SensorFault_M1"] = new LogMetadata { KeyName = "下翻转台传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("LowerFlipper_SensorFault_M1") };
            _logMetadata["LowerFlipper_ComponentFault_M1"] = new LogMetadata { KeyName = "下翻转台元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("LowerFlipper_ComponentFault_M1") };
            _logMetadata["LowerFlipper_TraceCommError_M1"] = new LogMetadata { KeyName = "下翻转台与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("LowerFlipper_TraceCommError_M1") };
            _logMetadata["LowerFlipper_HMI_DataExchangeFault_M1"] = new LogMetadata { KeyName = "下翻转台与上位机数据交互故障", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("LowerFlipper_HMI_DataExchangeFault_M1") };
            _logMetadata["LowerFlipper_Robot_DataExchangeFault_M1"] = new LogMetadata { KeyName = "下翻转台与机械手数据交互故障", Address = "15296", Type = "BOOL", Info = this.GetType().GetProperty("LowerFlipper_Robot_DataExchangeFault_M1") };
            _logMetadata["UpperHangFlipper_ProductCodeTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台产品码触发读取", Address = "D3000", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_ProductCodeTriggerRead_M1") };
            _logMetadata["UpperHangFlipper_FixtureCodeTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台挂具码触发读取", Address = "D5000", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_FixtureCodeTriggerRead_M1") };
            _logMetadata["UpperHangFlipper_ProjectNumberTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台项目编号触发读取", Address = "D7100", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_ProjectNumberTriggerRead_M1") };
            _logMetadata["UpperHangFlipper_MaterialCategoryTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台原料类别触发读取", Address = "D7130", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_MaterialCategoryTriggerRead_M1") };
            _logMetadata["UpperHangFlipper_AnodeTypeTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台阳极类型触发读取", Address = "D7120", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_AnodeTypeTriggerRead_M1") };
            _logMetadata["UpperHangFlipper_ColorTriggerRead_M1"] = new LogMetadata { KeyName = "上挂翻转台颜色触发读取", Address = "D7125", Type = "STRING", Info = this.GetType().GetProperty("UpperHangFlipper_ColorTriggerRead_M1") };
            _logMetadata["LowerFlipper_FixtureCodeTriggerRead_M1"] = new LogMetadata { KeyName = "下挂翻转台挂具码触发读取", Address = "D5070", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_FixtureCodeTriggerRead_M1") };
            _logMetadata["DropModuleA_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "下料机A小时产品项目号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("DropModuleA_HourlyProjectNumber_M1") };
            _logMetadata["DropModuleA_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "下料机A小时产能1", Address = "D6000", Type = "INT[]", Info = this.GetType().GetProperty("DropModuleA_HourlyCapacity1_M1") };
            _logMetadata["DropModuleA_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "下料机A小时产能2", Address = "D6030", Type = "INT[]", Info = this.GetType().GetProperty("DropModuleA_HourlyCapacity2_M1") };
            _logMetadata["DropModuleA_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "下料机A小时待机时间", Address = "D6766", Type = "INT", Info = this.GetType().GetProperty("DropModuleA_HourlyStandbyTime_M1") };
            _logMetadata["DropModuleA_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "下料机A小时故障时间", Address = "D6966", Type = "INT", Info = this.GetType().GetProperty("DropModuleA_HourlyFaultTime_M1") };
            _logMetadata["DropModuleA_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "下料机A小时故障次数", Address = "D6998", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleA_HourlyFaultCount_M1") };
            _logMetadata["DropModuleA_HourlySystemNGCount_M1"] = new LogMetadata { KeyName = "下料机A小时系统NG数量数量", Address = "D4752", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleA_HourlySystemNGCount_M1") };
            _logMetadata["DropModuleA_HourlyMaterialLoss_M1"] = new LogMetadata { KeyName = "下料机A小时物料丢失", Address = "D6999", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleA_HourlyMaterialLoss_M1") };
            _logMetadata["UpperFlipper_HourlyProductTypeFlag_M1"] = new LogMetadata { KeyName = "上翻转台小时产品类型标记", Address = "D7160", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_HourlyProductTypeFlag_M1") };
            _logMetadata["UpperFlipper_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "上翻转台小时产品项目号", Address = "D7100", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_HourlyProjectNumber_M1") };
            _logMetadata["UpperFlipper_HourlyBatch_M1"] = new LogMetadata { KeyName = "上翻转台小时批次", Address = "D7200", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_HourlyBatch_M1") };
            _logMetadata["UpperFlipper_HourlyAnodeType_M1"] = new LogMetadata { KeyName = "上翻转台小时阳极类型", Address = "D7130", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_HourlyAnodeType_M1") };
            _logMetadata["UpperFlipper_HourlyMaterialCategory_M1"] = new LogMetadata { KeyName = "上翻转台小时原料类别", Address = "D7130", Type = "STRING", Info = this.GetType().GetProperty("UpperFlipper_HourlyMaterialCategory_M1") };
            _logMetadata["UpperFlipper_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "上翻转台小时产能1", Address = "D780", Type = "INT[]", Info = this.GetType().GetProperty("UpperFlipper_HourlyCapacity1_M1") };
            _logMetadata["UpperFlipper_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "上翻转台小时产能2", Address = "D810", Type = "INT[]", Info = this.GetType().GetProperty("UpperFlipper_HourlyCapacity2_M1") };
            _logMetadata["UpperFlipper_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "上翻转台小时待机时间", Address = "D4546", Type = "INT", Info = this.GetType().GetProperty("UpperFlipper_HourlyStandbyTime_M1") };
            _logMetadata["UpperFlipper_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "上翻转台小时故障时间", Address = "D4458", Type = "INT", Info = this.GetType().GetProperty("UpperFlipper_HourlyFaultTime_M1") };
            _logMetadata["UpperFlipper_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "上翻转台小时故障次数", Address = "D4460", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_HourlyFaultCount_M1") };
            _logMetadata["UpperFlipper_HourlyMixCount_M1"] = new LogMetadata { KeyName = "上翻转台小时混料数量", Address = "D4461", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_HourlyMixCount_M1") };
            _logMetadata["UpperFlipper_HourlyScanNGCount_M1"] = new LogMetadata { KeyName = "上翻转台小时扫码NG数量", Address = "D4462", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_HourlyScanNGCount_M1") };
            _logMetadata["UpperFlipper_HourlySystemFeedbackCount_M1"] = new LogMetadata { KeyName = "上翻转台小时系统反馈数量", Address = "D4463", Type = "SHORT", Info = this.GetType().GetProperty("UpperFlipper_HourlySystemFeedbackCount_M1") };
            _logMetadata["LowerFlipper_HourlyProductTypeFlag_M1"] = new LogMetadata { KeyName = "下翻转台小时产品类型标记", Address = "D6850", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_HourlyProductTypeFlag_M1") };
            _logMetadata["LowerFlipper_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "下翻转台小时产品项目号", Address = "D2830", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_HourlyProjectNumber_M1") };
            _logMetadata["LowerFlipper_HourlyBatch_M1"] = new LogMetadata { KeyName = "下翻转台小时批次", Address = "D2820", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_HourlyBatch_M1") };
            _logMetadata["LowerFlipper_HourlyAnodeType_M1"] = new LogMetadata { KeyName = "下翻转台小时阳极类型", Address = "D2837", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_HourlyAnodeType_M1") };
            _logMetadata["LowerFlipper_HourlyMaterialCategory_M1"] = new LogMetadata { KeyName = "下翻转台小时原料类别", Address = "D2843", Type = "STRING", Info = this.GetType().GetProperty("LowerFlipper_HourlyMaterialCategory_M1") };
            _logMetadata["LowerFlipper_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "下翻转台小时产能1", Address = "D530", Type = "INT[]", Info = this.GetType().GetProperty("LowerFlipper_HourlyCapacity1_M1") };
            _logMetadata["LowerFlipper_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "下翻转台小时产能2", Address = "D560", Type = "INT[]", Info = this.GetType().GetProperty("LowerFlipper_HourlyCapacity2_M1") };
            _logMetadata["LowerFlipper_HourlyCapacityHelper1_M1"] = new LogMetadata { KeyName = "下翻转台小时产能辅助码1", Address = "D4230", Type = "INT", Info = this.GetType().GetProperty("LowerFlipper_HourlyCapacityHelper1_M1") };
            _logMetadata["LowerFlipper_HourlyCapacityHelper2_M1"] = new LogMetadata { KeyName = "下翻转台小时产能辅助码2", Address = "D530", Type = "INT", Info = this.GetType().GetProperty("LowerFlipper_HourlyCapacityHelper2_M1") };
            _logMetadata["LowerFlipper_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "下翻转台小时待机时间", Address = "D4298", Type = "INT", Info = this.GetType().GetProperty("LowerFlipper_HourlyStandbyTime_M1") };
            _logMetadata["LowerFlipper_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "下翻转台小时故障时间", Address = "D4764", Type = "INT", Info = this.GetType().GetProperty("LowerFlipper_HourlyFaultTime_M1") };
            _logMetadata["LowerFlipper_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "下翻转台小时故障次数", Address = "D4766", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_HourlyFaultCount_M1") };
            _logMetadata["LowerFlipper_HourlyMixCount_M1"] = new LogMetadata { KeyName = "下翻转台小时混料数量", Address = "D4767", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_HourlyMixCount_M1") };
            _logMetadata["LowerFlipper_HourlyScanNGCount_M1"] = new LogMetadata { KeyName = "下翻转台小时扫码NG数量", Address = "D6980", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_HourlyScanNGCount_M1") };
            _logMetadata["LowerFlipper_HourlySystemFeedbackCount_M1"] = new LogMetadata { KeyName = "下翻转台小时系统反馈数量", Address = "D4769", Type = "SHORT", Info = this.GetType().GetProperty("LowerFlipper_HourlySystemFeedbackCount_M1") };
            _logMetadata["DropModuleB_DeviceStatus_M1"] = new LogMetadata { KeyName = "下料机B设备状态", Address = "D7004", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleB_DeviceStatus_M1") };
            _logMetadata["DropModuleB_TotalCapacity_M1"] = new LogMetadata { KeyName = "下料机B设备总产能", Address = "D6090", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleB_TotalCapacity_M1") };
            _logMetadata["DropModuleB_ProjectNumber_M1"] = new LogMetadata { KeyName = "下料机B项目编号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_ProjectNumber_M1") };
            _logMetadata["DropModuleB_ProductCategory_M1"] = new LogMetadata { KeyName = "下料机B产品类别", Address = "D7410", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_ProductCategory_M1") };
            _logMetadata["DropModuleB_AnodeType_M1"] = new LogMetadata { KeyName = "下料机B阳极类型", Address = "D7420", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_AnodeType_M1") };
            _logMetadata["DropModuleB_ProductColor_M1"] = new LogMetadata { KeyName = "下料机B产品颜色", Address = "D7425", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_ProductColor_M1") };
            _logMetadata["DropModuleB_MaterialCategory_M1"] = new LogMetadata { KeyName = "下料机B原料类别", Address = "D7430", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_MaterialCategory_M1") };
            _logMetadata["DropModuleB_SandblastingLine_M1"] = new LogMetadata { KeyName = "下料机B喷砂线体", Address = "D7435", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_SandblastingLine_M1") };
            _logMetadata["DropModuleB_SensorFault_M1"] = new LogMetadata { KeyName = "下料机B传感器故障", Address = "15292", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleB_SensorFault_M1") };
            _logMetadata["DropModuleB_ComponentFault_M1"] = new LogMetadata { KeyName = "下料机B元器件故障", Address = "15293", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleB_ComponentFault_M1") };
            _logMetadata["DropModuleB_TraceCommError_M1"] = new LogMetadata { KeyName = "下料机B与Trace通讯异常", Address = "15294", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleB_TraceCommError_M1") };
            _logMetadata["DropModuleB_MasterCommError_M1"] = new LogMetadata { KeyName = "下料机B与总控通讯异常", Address = "15295", Type = "BOOL", Info = this.GetType().GetProperty("DropModuleB_MasterCommError_M1") };
            _logMetadata["DropModuleB_HourlyProjectNumber_M1"] = new LogMetadata { KeyName = "下料机B小时产品项目号", Address = "D7400", Type = "STRING", Info = this.GetType().GetProperty("DropModuleB_HourlyProjectNumber_M1") };
            _logMetadata["DropModuleB_HourlyCapacity1_M1"] = new LogMetadata { KeyName = "下料机B小时产能1", Address = "D6700", Type = "INT[]", Info = this.GetType().GetProperty("DropModuleB_HourlyCapacity1_M1") };
            _logMetadata["DropModuleB_HourlyCapacity2_M1"] = new LogMetadata { KeyName = "下料机B小时产能2", Address = "D6730", Type = "INT[]", Info = this.GetType().GetProperty("DropModuleB_HourlyCapacity2_M1") };
            _logMetadata["DropModuleB_HourlyStandbyTime_M1"] = new LogMetadata { KeyName = "下料机B小时待机时间", Address = "D6766", Type = "INT", Info = this.GetType().GetProperty("DropModuleB_HourlyStandbyTime_M1") };
            _logMetadata["DropModuleB_HourlyFaultTime_M1"] = new LogMetadata { KeyName = "下料机B小时故障时间", Address = "D6966", Type = "INT", Info = this.GetType().GetProperty("DropModuleB_HourlyFaultTime_M1") };
            _logMetadata["DropModuleB_HourlyFaultCount_M1"] = new LogMetadata { KeyName = "下料机B小时故障次数", Address = "D6998", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleB_HourlyFaultCount_M1") };
            _logMetadata["DropModuleB_HourlySystemNGCount_M1"] = new LogMetadata { KeyName = "下料机B小时系统NG数量数量", Address = "D4752", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleB_HourlySystemNGCount_M1") };
            _logMetadata["DropModuleB_HourlyMaterialLoss_M1"] = new LogMetadata { KeyName = "上料机B小时物料丢失", Address = "D6999", Type = "SHORT", Info = this.GetType().GetProperty("DropModuleB_HourlyMaterialLoss_M1") };
        }

        // ================== 2. 模组切换逻辑 ==================
        public int MaxModuleCount { get; set; } = 1;
        private int _currentModuleIndex = 1;
        public int CurrentModuleIndex
        {
            get => _currentModuleIndex;
            set
            {
                if (value < 1) value = 1;
                if (value > MaxModuleCount) value = MaxModuleCount;

                if (SetProperty(ref _currentModuleIndex, value))
                {
                    UpdateAllPropertyCaches();
                    NotifyAllCurrentProperties();
                }
            }
        }

        private void UpdateAllPropertyCaches()
        {
            foreach (var kvp in _nameMapping)
            {
                string uiName = kvp.Key;
                string prefix = kvp.Value;
                string realName = $"{prefix}{CurrentModuleIndex}";
                var propInfo = this.GetType().GetProperty(realName);
                if (_reflectionCache.ContainsKey(uiName)) _reflectionCache[uiName] = propInfo;
                else _reflectionCache.Add(uiName, propInfo);
            }
        }

        private void NotifyAllCurrentProperties()
        {
            foreach (var key in _nameMapping.Keys) OnPropertyChanged(key);
        }

        // ================== 3. 通用取值/赋值辅助方法 ==================
        private T GetDynamicValue<T>(string uiPropertyName)
        {
            if (_reflectionCache.TryGetValue(uiPropertyName, out PropertyInfo info) && info != null)
            {
                var val = info.GetValue(this);
                if (val is T t) return t;
                try { return (T)Convert.ChangeType(val, typeof(T)); } catch { return default(T); }
            }
            return default(T);
        }

        private void SetDynamicValue(string uiPropertyName, object value)
        {
            if (_reflectionCache.TryGetValue(uiPropertyName, out PropertyInfo info) && info != null)
            {
                info.SetValue(this, value);
            }
        }
        // ================== 4. 界面绑定属性 (CurrentX) ==================
        public short CurrentUnloadModuleA_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleA_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_DeviceStatus), value);
        }
        public short CurrentUnloadModuleA_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleA_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_TotalCapacity), value);
        }
        public string CurrentUnloadModuleA_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ProjectNumber), value);
        }
        public string CurrentUnloadModuleA_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_ProductCategory));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ProductCategory), value);
        }
        public string CurrentUnloadModuleA_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_AnodeType));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_AnodeType), value);
        }
        public string CurrentUnloadModuleA_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_ProductColor));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ProductColor), value);
        }
        public string CurrentUnloadModuleA_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_MaterialCategory), value);
        }
        public string CurrentUnloadModuleA_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_SandblastingLine), value);
        }
        public bool CurrentUnloadModuleA_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleA_SensorFault));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_SensorFault), value);
        }
        public bool CurrentUnloadModuleA_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleA_ComponentFault));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ComponentFault), value);
        }
        public bool CurrentUnloadModuleA_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleA_TraceCommError));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_TraceCommError), value);
        }
        public bool CurrentUnloadModuleA_MasterCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleA_MasterCommError));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_MasterCommError), value);
        }
        public string CurrentUnloadModuleA_ProductCodeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_ProductCodeTriggerRead));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ProductCodeTriggerRead), value);
        }
        public string CurrentUnloadModuleA_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleA_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyProjectNumber), value);
        }
        public int[] CurrentUnloadModuleA_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUnloadModuleA_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyCapacity1), value);
        }
        public int[] CurrentUnloadModuleA_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUnloadModuleA_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyCapacity2), value);
        }
        public int CurrentUnloadModuleA_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUnloadModuleA_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyStandbyTime), value);
        }
        public int CurrentUnloadModuleA_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUnloadModuleA_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyFaultTime), value);
        }
        public short CurrentUnloadModuleA_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleA_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyFaultCount), value);
        }
        public short CurrentUnloadModuleA_HourlySystemNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleA_HourlySystemNGCount));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlySystemNGCount), value);
        }
        public short CurrentUnloadModuleA_HourlyMaterialLoss
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleA_HourlyMaterialLoss));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_HourlyMaterialLoss), value);
        }
        public bool CurrentUnloadModuleA_ProductionConversionTriggered
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleA_ProductionConversionTriggered));
            set => SetDynamicValue(nameof(CurrentUnloadModuleA_ProductionConversionTriggered), value);
        }
        public short CurrentUnloadModuleB_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleB_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_DeviceStatus), value);
        }
        public short CurrentUnloadModuleB_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleB_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_TotalCapacity), value);
        }
        public string CurrentUnloadModuleB_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_ProjectNumber), value);
        }
        public string CurrentUnloadModuleB_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_ProductCategory));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_ProductCategory), value);
        }
        public string CurrentUnloadModuleB_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_AnodeType));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_AnodeType), value);
        }
        public string CurrentUnloadModuleB_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_ProductColor));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_ProductColor), value);
        }
        public string CurrentUnloadModuleB_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_MaterialCategory), value);
        }
        public string CurrentUnloadModuleB_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_SandblastingLine), value);
        }
        public bool CurrentUnloadModuleB_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleB_SensorFault));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_SensorFault), value);
        }
        public bool CurrentUnloadModuleB_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleB_ComponentFault));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_ComponentFault), value);
        }
        public bool CurrentUnloadModuleB_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleB_TraceCommError));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_TraceCommError), value);
        }
        public bool CurrentUnloadModuleB_MasterCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadModuleB_MasterCommError));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_MasterCommError), value);
        }
        public string CurrentUnloadModuleB_ProductCodeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_ProductCodeTriggerRead));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_ProductCodeTriggerRead), value);
        }
        public string CurrentUnloadModuleB_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUnloadModuleB_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyProjectNumber), value);
        }
        public int[] CurrentUnloadModuleB_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUnloadModuleB_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyCapacity1), value);
        }
        public int[] CurrentUnloadModuleB_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUnloadModuleB_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyCapacity2), value);
        }
        public int CurrentUnloadModuleB_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUnloadModuleB_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyStandbyTime), value);
        }
        public int CurrentUnloadModuleB_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUnloadModuleB_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyFaultTime), value);
        }
        public short CurrentUnloadModuleB_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleB_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyFaultCount), value);
        }
        public short CurrentUnloadModuleB_HourlySystemNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleB_HourlySystemNGCount));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlySystemNGCount), value);
        }
        public short CurrentUnloadModuleB_HourlyMaterialLoss
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadModuleB_HourlyMaterialLoss));
            set => SetDynamicValue(nameof(CurrentUnloadModuleB_HourlyMaterialLoss), value);
        }
        public bool CurrentLoadingPier1_Status
        {
            get => GetDynamicValue<bool>(nameof(CurrentLoadingPier1_Status));
            set => SetDynamicValue(nameof(CurrentLoadingPier1_Status), value);
        }
        public bool CurrentLoadingPier2_Status
        {
            get => GetDynamicValue<bool>(nameof(CurrentLoadingPier2_Status));
            set => SetDynamicValue(nameof(CurrentLoadingPier2_Status), value);
        }
        public bool CurrentHangingOKPier
        {
            get => GetDynamicValue<bool>(nameof(CurrentHangingOKPier));
            set => SetDynamicValue(nameof(CurrentHangingOKPier), value);
        }
        public bool CurrentPlaceNGPier
        {
            get => GetDynamicValue<bool>(nameof(CurrentPlaceNGPier));
            set => SetDynamicValue(nameof(CurrentPlaceNGPier), value);
        }
        public bool CurrentUnhangingOKPier
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnhangingOKPier));
            set => SetDynamicValue(nameof(CurrentUnhangingOKPier), value);
        }
        public bool CurrentUnloadingPier1_Status
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadingPier1_Status));
            set => SetDynamicValue(nameof(CurrentUnloadingPier1_Status), value);
        }
        public bool CurrentUnloadingPier2_Status
        {
            get => GetDynamicValue<bool>(nameof(CurrentUnloadingPier2_Status));
            set => SetDynamicValue(nameof(CurrentUnloadingPier2_Status), value);
        }
        public short CurrentLoadProductRobot_Status
        {
            get => GetDynamicValue<short>(nameof(CurrentLoadProductRobot_Status));
            set => SetDynamicValue(nameof(CurrentLoadProductRobot_Status), value);
        }
        public short CurrentLoadFixtureRobot_Status
        {
            get => GetDynamicValue<short>(nameof(CurrentLoadFixtureRobot_Status));
            set => SetDynamicValue(nameof(CurrentLoadFixtureRobot_Status), value);
        }
        public short CurrentUnloadProductRobot_Status
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadProductRobot_Status));
            set => SetDynamicValue(nameof(CurrentUnloadProductRobot_Status), value);
        }
        public short CurrentUnloadFixtureRobot_Status
        {
            get => GetDynamicValue<short>(nameof(CurrentUnloadFixtureRobot_Status));
            set => SetDynamicValue(nameof(CurrentUnloadFixtureRobot_Status), value);
        }
        public short CurrentDropModuleA_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleA_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentDropModuleA_DeviceStatus), value);
        }
        public short CurrentUpperFlipper_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_DeviceStatus), value);
        }
        public short CurrentLowerFlipper_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_DeviceStatus), value);
        }
        public short CurrentDropModuleA_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleA_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentDropModuleA_TotalCapacity), value);
        }
        public short CurrentUpperFlipper_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_TotalCapacity), value);
        }
        public short CurrentLowerFlipper_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_TotalCapacity), value);
        }
        public string CurrentDropModuleA_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentDropModuleA_ProjectNumber), value);
        }
        public string CurrentDropModuleA_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_ProductCategory));
            set => SetDynamicValue(nameof(CurrentDropModuleA_ProductCategory), value);
        }
        public string CurrentDropModuleA_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_AnodeType));
            set => SetDynamicValue(nameof(CurrentDropModuleA_AnodeType), value);
        }
        public string CurrentDropModuleA_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_ProductColor));
            set => SetDynamicValue(nameof(CurrentDropModuleA_ProductColor), value);
        }
        public string CurrentDropModuleA_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentDropModuleA_MaterialCategory), value);
        }
        public string CurrentDropModuleA_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentDropModuleA_SandblastingLine), value);
        }
        public string CurrentUpperFlipper_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_ProjectNumber), value);
        }
        public string CurrentUpperFlipper_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_ProductCategory));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_ProductCategory), value);
        }
        public string CurrentUpperFlipper_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_AnodeType));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_AnodeType), value);
        }
        public string CurrentUpperFlipper_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_ProductColor));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_ProductColor), value);
        }
        public string CurrentUpperFlipper_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_MaterialCategory), value);
        }
        public string CurrentUpperFlipper_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_SandblastingLine), value);
        }
        public string CurrentLowerFlipper_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_ProjectNumber), value);
        }
        public string CurrentLowerFlipper_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_ProductCategory));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_ProductCategory), value);
        }
        public string CurrentLowerFlipper_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_AnodeType));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_AnodeType), value);
        }
        public string CurrentLowerFlipper_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_ProductColor));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_ProductColor), value);
        }
        public string CurrentLowerFlipper_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_MaterialCategory), value);
        }
        public string CurrentLowerFlipper_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_SandblastingLine), value);
        }
        public bool CurrentDropModuleA_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleA_SensorFault));
            set => SetDynamicValue(nameof(CurrentDropModuleA_SensorFault), value);
        }
        public bool CurrentDropModuleA_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleA_ComponentFault));
            set => SetDynamicValue(nameof(CurrentDropModuleA_ComponentFault), value);
        }
        public bool CurrentDropModuleA_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleA_TraceCommError));
            set => SetDynamicValue(nameof(CurrentDropModuleA_TraceCommError), value);
        }
        public bool CurrentDropModuleA_MasterCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleA_MasterCommError));
            set => SetDynamicValue(nameof(CurrentDropModuleA_MasterCommError), value);
        }
        public bool CurrentUpperFlipper_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUpperFlipper_SensorFault));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_SensorFault), value);
        }
        public bool CurrentUpperFlipper_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUpperFlipper_ComponentFault));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_ComponentFault), value);
        }
        public bool CurrentUpperFlipper_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentUpperFlipper_TraceCommError));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_TraceCommError), value);
        }
        public bool CurrentUpperFlipper_HMI_DataExchangeFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUpperFlipper_HMI_DataExchangeFault));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HMI_DataExchangeFault), value);
        }
        public bool CurrentUpperFlipper_Robot_DataExchangeFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentUpperFlipper_Robot_DataExchangeFault));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_Robot_DataExchangeFault), value);
        }
        public bool CurrentLowerFlipper_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentLowerFlipper_SensorFault));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_SensorFault), value);
        }
        public bool CurrentLowerFlipper_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentLowerFlipper_ComponentFault));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_ComponentFault), value);
        }
        public bool CurrentLowerFlipper_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentLowerFlipper_TraceCommError));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_TraceCommError), value);
        }
        public bool CurrentLowerFlipper_HMI_DataExchangeFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentLowerFlipper_HMI_DataExchangeFault));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HMI_DataExchangeFault), value);
        }
        public bool CurrentLowerFlipper_Robot_DataExchangeFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentLowerFlipper_Robot_DataExchangeFault));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_Robot_DataExchangeFault), value);
        }
        public string CurrentUpperHangFlipper_ProductCodeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_ProductCodeTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_ProductCodeTriggerRead), value);
        }
        public string CurrentUpperHangFlipper_FixtureCodeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_FixtureCodeTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_FixtureCodeTriggerRead), value);
        }
        public string CurrentUpperHangFlipper_ProjectNumberTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_ProjectNumberTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_ProjectNumberTriggerRead), value);
        }
        public string CurrentUpperHangFlipper_MaterialCategoryTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_MaterialCategoryTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_MaterialCategoryTriggerRead), value);
        }
        public string CurrentUpperHangFlipper_AnodeTypeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_AnodeTypeTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_AnodeTypeTriggerRead), value);
        }
        public string CurrentUpperHangFlipper_ColorTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperHangFlipper_ColorTriggerRead));
            set => SetDynamicValue(nameof(CurrentUpperHangFlipper_ColorTriggerRead), value);
        }
        public string CurrentLowerFlipper_FixtureCodeTriggerRead
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_FixtureCodeTriggerRead));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_FixtureCodeTriggerRead), value);
        }
        public string CurrentDropModuleA_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleA_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyProjectNumber), value);
        }
        public int[] CurrentDropModuleA_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentDropModuleA_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyCapacity1), value);
        }
        public int[] CurrentDropModuleA_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentDropModuleA_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyCapacity2), value);
        }
        public int CurrentDropModuleA_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentDropModuleA_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyStandbyTime), value);
        }
        public int CurrentDropModuleA_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentDropModuleA_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyFaultTime), value);
        }
        public short CurrentDropModuleA_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleA_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyFaultCount), value);
        }
        public short CurrentDropModuleA_HourlySystemNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleA_HourlySystemNGCount));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlySystemNGCount), value);
        }
        public short CurrentDropModuleA_HourlyMaterialLoss
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleA_HourlyMaterialLoss));
            set => SetDynamicValue(nameof(CurrentDropModuleA_HourlyMaterialLoss), value);
        }
        public string CurrentUpperFlipper_HourlyProductTypeFlag
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_HourlyProductTypeFlag));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyProductTypeFlag), value);
        }
        public string CurrentUpperFlipper_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyProjectNumber), value);
        }
        public string CurrentUpperFlipper_HourlyBatch
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_HourlyBatch));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyBatch), value);
        }
        public string CurrentUpperFlipper_HourlyAnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_HourlyAnodeType));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyAnodeType), value);
        }
        public string CurrentUpperFlipper_HourlyMaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentUpperFlipper_HourlyMaterialCategory));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyMaterialCategory), value);
        }
        public int[] CurrentUpperFlipper_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUpperFlipper_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyCapacity1), value);
        }
        public int[] CurrentUpperFlipper_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentUpperFlipper_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyCapacity2), value);
        }
        public int CurrentUpperFlipper_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUpperFlipper_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyStandbyTime), value);
        }
        public int CurrentUpperFlipper_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentUpperFlipper_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyFaultTime), value);
        }
        public short CurrentUpperFlipper_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyFaultCount), value);
        }
        public short CurrentUpperFlipper_HourlyMixCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_HourlyMixCount));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyMixCount), value);
        }
        public short CurrentUpperFlipper_HourlyScanNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_HourlyScanNGCount));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlyScanNGCount), value);
        }
        public short CurrentUpperFlipper_HourlySystemFeedbackCount
        {
            get => GetDynamicValue<short>(nameof(CurrentUpperFlipper_HourlySystemFeedbackCount));
            set => SetDynamicValue(nameof(CurrentUpperFlipper_HourlySystemFeedbackCount), value);
        }
        public string CurrentLowerFlipper_HourlyProductTypeFlag
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_HourlyProductTypeFlag));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyProductTypeFlag), value);
        }
        public string CurrentLowerFlipper_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyProjectNumber), value);
        }
        public string CurrentLowerFlipper_HourlyBatch
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_HourlyBatch));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyBatch), value);
        }
        public string CurrentLowerFlipper_HourlyAnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_HourlyAnodeType));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyAnodeType), value);
        }
        public string CurrentLowerFlipper_HourlyMaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentLowerFlipper_HourlyMaterialCategory));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyMaterialCategory), value);
        }
        public int[] CurrentLowerFlipper_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentLowerFlipper_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyCapacity1), value);
        }
        public int[] CurrentLowerFlipper_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentLowerFlipper_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyCapacity2), value);
        }
        public int CurrentLowerFlipper_HourlyCapacityHelper1
        {
            get => GetDynamicValue<int>(nameof(CurrentLowerFlipper_HourlyCapacityHelper1));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyCapacityHelper1), value);
        }
        public int CurrentLowerFlipper_HourlyCapacityHelper2
        {
            get => GetDynamicValue<int>(nameof(CurrentLowerFlipper_HourlyCapacityHelper2));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyCapacityHelper2), value);
        }
        public int CurrentLowerFlipper_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentLowerFlipper_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyStandbyTime), value);
        }
        public int CurrentLowerFlipper_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentLowerFlipper_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyFaultTime), value);
        }
        public short CurrentLowerFlipper_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyFaultCount), value);
        }
        public short CurrentLowerFlipper_HourlyMixCount
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_HourlyMixCount));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyMixCount), value);
        }
        public short CurrentLowerFlipper_HourlyScanNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_HourlyScanNGCount));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlyScanNGCount), value);
        }
        public short CurrentLowerFlipper_HourlySystemFeedbackCount
        {
            get => GetDynamicValue<short>(nameof(CurrentLowerFlipper_HourlySystemFeedbackCount));
            set => SetDynamicValue(nameof(CurrentLowerFlipper_HourlySystemFeedbackCount), value);
        }
        public short CurrentDropModuleB_DeviceStatus
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleB_DeviceStatus));
            set => SetDynamicValue(nameof(CurrentDropModuleB_DeviceStatus), value);
        }
        public short CurrentDropModuleB_TotalCapacity
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleB_TotalCapacity));
            set => SetDynamicValue(nameof(CurrentDropModuleB_TotalCapacity), value);
        }
        public string CurrentDropModuleB_ProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_ProjectNumber));
            set => SetDynamicValue(nameof(CurrentDropModuleB_ProjectNumber), value);
        }
        public string CurrentDropModuleB_ProductCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_ProductCategory));
            set => SetDynamicValue(nameof(CurrentDropModuleB_ProductCategory), value);
        }
        public string CurrentDropModuleB_AnodeType
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_AnodeType));
            set => SetDynamicValue(nameof(CurrentDropModuleB_AnodeType), value);
        }
        public string CurrentDropModuleB_ProductColor
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_ProductColor));
            set => SetDynamicValue(nameof(CurrentDropModuleB_ProductColor), value);
        }
        public string CurrentDropModuleB_MaterialCategory
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_MaterialCategory));
            set => SetDynamicValue(nameof(CurrentDropModuleB_MaterialCategory), value);
        }
        public string CurrentDropModuleB_SandblastingLine
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_SandblastingLine));
            set => SetDynamicValue(nameof(CurrentDropModuleB_SandblastingLine), value);
        }
        public bool CurrentDropModuleB_SensorFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleB_SensorFault));
            set => SetDynamicValue(nameof(CurrentDropModuleB_SensorFault), value);
        }
        public bool CurrentDropModuleB_ComponentFault
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleB_ComponentFault));
            set => SetDynamicValue(nameof(CurrentDropModuleB_ComponentFault), value);
        }
        public bool CurrentDropModuleB_TraceCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleB_TraceCommError));
            set => SetDynamicValue(nameof(CurrentDropModuleB_TraceCommError), value);
        }
        public bool CurrentDropModuleB_MasterCommError
        {
            get => GetDynamicValue<bool>(nameof(CurrentDropModuleB_MasterCommError));
            set => SetDynamicValue(nameof(CurrentDropModuleB_MasterCommError), value);
        }
        public string CurrentDropModuleB_HourlyProjectNumber
        {
            get => GetDynamicValue<string>(nameof(CurrentDropModuleB_HourlyProjectNumber));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyProjectNumber), value);
        }
        public int[] CurrentDropModuleB_HourlyCapacity1
        {
            get => GetDynamicValue<int[]>(nameof(CurrentDropModuleB_HourlyCapacity1));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyCapacity1), value);
        }
        public int[] CurrentDropModuleB_HourlyCapacity2
        {
            get => GetDynamicValue<int[]>(nameof(CurrentDropModuleB_HourlyCapacity2));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyCapacity2), value);
        }
        public int CurrentDropModuleB_HourlyStandbyTime
        {
            get => GetDynamicValue<int>(nameof(CurrentDropModuleB_HourlyStandbyTime));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyStandbyTime), value);
        }
        public int CurrentDropModuleB_HourlyFaultTime
        {
            get => GetDynamicValue<int>(nameof(CurrentDropModuleB_HourlyFaultTime));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyFaultTime), value);
        }
        public short CurrentDropModuleB_HourlyFaultCount
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleB_HourlyFaultCount));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyFaultCount), value);
        }
        public short CurrentDropModuleB_HourlySystemNGCount
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleB_HourlySystemNGCount));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlySystemNGCount), value);
        }
        public short CurrentDropModuleB_HourlyMaterialLoss
        {
            get => GetDynamicValue<short>(nameof(CurrentDropModuleB_HourlyMaterialLoss));
            set => SetDynamicValue(nameof(CurrentDropModuleB_HourlyMaterialLoss), value);
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            string name = e.PropertyName;
            if (IsRecording && _logMetadata.TryGetValue(name, out var meta))
            {
                try {
                    var val = meta.Info.GetValue(this);
                    string valStr = val?.ToString();
                    if (val is System.Collections.IEnumerable enumerable && !(val is string))
                        valStr = string.Join(";", System.Linq.Enumerable.Cast<object>(enumerable));
                    string safeKey = (meta.KeyName != null && meta.KeyName.Contains(",")) ? $"\"{meta.KeyName}\"" : meta.KeyName;
                    _logQueue.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff},{safeKey},{meta.Address},{meta.Type},{valStr}");
                } catch {}
            }

            if (!name.EndsWith($"_M{CurrentModuleIndex}")) return;
            var targetEntry = _reflectionCache.FirstOrDefault(x => x.Value != null && x.Value.Name == name);
            if (targetEntry.Key != null) OnPropertyChanged(targetEntry.Key);
        }

        #region 辅助解析方法 (Numeric: CDAB, String: BADC)
        private bool ParseBool(string val) => bool.TryParse(val, out var b) ? b : false;

        private short GetShort(ushort[] data, int offset)
        {
            if (offset >= data.Length) return 0;
            return (short)data[offset];
        }

        private int GetInt(ushort[] data, int offset)
        {
            if (offset + 1 >= data.Length) return 0;
            // CDAB: Little Endian Word Swap
            return (int)((data[offset + 1] << 16) | data[offset]);
        }

        private float GetFloat(ushort[] data, int offset)
        {
            if (offset + 1 >= data.Length) return 0f;
            byte[] bytes = new byte[4];
            bytes[0] = (byte)(data[offset] & 0xFF);
            bytes[1] = (byte)(data[offset] >> 8);
            bytes[2] = (byte)(data[offset + 1] & 0xFF);
            bytes[3] = (byte)(data[offset + 1] >> 8);
            return BitConverter.ToSingle(bytes, 0);
        }
        private string GetString(ushort[] data, int offset, int length)
        {
            if (offset + length > data.Length) return string.Empty;
            var bytes = new List<byte>();
            for (int i = 0; i < length; i++)
            {
                ushort val = data[offset + i];
                bytes.Add((byte)(val & 0xFF));
                bytes.Add((byte)(val >> 8));
            }
            return Encoding.ASCII.GetString(bytes.ToArray()).Trim('\0');
        }

        private short[] GetShortArray(ushort[] data, int offset, int len)
        {
            var res = new short[len];
            for(int i=0; i<len; i++) res[i] = GetShort(data, offset + i);
            return res;
        }
        private int[] GetIntArray(ushort[] data, int offset, int len)
        {
            var res = new int[len];
            for(int i=0; i<len; i++) res[i] = GetInt(data, offset + i * 2);
            return res;
        }
        private float[] GetFloatArray(ushort[] data, int offset, int len)
        {
            var res = new float[len];
            for(int i=0; i<len; i++) res[i] = GetFloat(data, offset + i * 2);
            return res;
        }

        private ushort[] ParseRegisters(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return new ushort[0];
            var parts = raw.Split(new[] { ',', ' ', '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<ushort>();
            foreach (var p in parts) if (ushort.TryParse(p, out var v)) list.Add(v);
            return list.ToArray();
        }

        private short ParseShort(string rawRegs) => GetShort(ParseRegisters(rawRegs), 0);
        private int ParseInt(string rawRegs) => GetInt(ParseRegisters(rawRegs), 0);
        private float ParseFloat(string rawRegs) => GetFloat(ParseRegisters(rawRegs), 0);

        private short[] ParseShortArray(string rawRegs, int len) => GetShortArray(ParseRegisters(rawRegs), 0, len);
        private int[] ParseIntArray(string rawRegs, int len) => GetIntArray(ParseRegisters(rawRegs), 0, len);
        private float[] ParseFloatArray(string rawRegs, int len) => GetFloatArray(ParseRegisters(rawRegs), 0, len);

        private bool[] ParseCoils(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return new bool[0];
            var parts = raw.Split(new[] { ',', ' ', '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<bool>();
            foreach (var p in parts)
            {
                 if (bool.TryParse(p, out var b)) list.Add(b);
                 else if (int.TryParse(p, out var i)) list.Add(i != 0);
            }
            return list.ToArray();
        }
        #endregion

        #region 底层属性 (Mx)
        private short _UnloadModuleA_DeviceStatus_M1;
        public short UnloadModuleA_DeviceStatus_M1
        {
            get => _UnloadModuleA_DeviceStatus_M1;
            set => SetProperty(ref _UnloadModuleA_DeviceStatus_M1, value);
        }
        private short _UnloadModuleA_TotalCapacity_M1;
        public short UnloadModuleA_TotalCapacity_M1
        {
            get => _UnloadModuleA_TotalCapacity_M1;
            set => SetProperty(ref _UnloadModuleA_TotalCapacity_M1, value);
        }
        private string _UnloadModuleA_ProjectNumber_M1;
        public string UnloadModuleA_ProjectNumber_M1
        {
            get => _UnloadModuleA_ProjectNumber_M1;
            set => SetProperty(ref _UnloadModuleA_ProjectNumber_M1, value);
        }
        private string _UnloadModuleA_ProductCategory_M1;
        public string UnloadModuleA_ProductCategory_M1
        {
            get => _UnloadModuleA_ProductCategory_M1;
            set => SetProperty(ref _UnloadModuleA_ProductCategory_M1, value);
        }
        private string _UnloadModuleA_AnodeType_M1;
        public string UnloadModuleA_AnodeType_M1
        {
            get => _UnloadModuleA_AnodeType_M1;
            set => SetProperty(ref _UnloadModuleA_AnodeType_M1, value);
        }
        private string _UnloadModuleA_ProductColor_M1;
        public string UnloadModuleA_ProductColor_M1
        {
            get => _UnloadModuleA_ProductColor_M1;
            set => SetProperty(ref _UnloadModuleA_ProductColor_M1, value);
        }
        private string _UnloadModuleA_MaterialCategory_M1;
        public string UnloadModuleA_MaterialCategory_M1
        {
            get => _UnloadModuleA_MaterialCategory_M1;
            set => SetProperty(ref _UnloadModuleA_MaterialCategory_M1, value);
        }
        private string _UnloadModuleA_SandblastingLine_M1;
        public string UnloadModuleA_SandblastingLine_M1
        {
            get => _UnloadModuleA_SandblastingLine_M1;
            set => SetProperty(ref _UnloadModuleA_SandblastingLine_M1, value);
        }
        private bool _UnloadModuleA_SensorFault_M1;
        public bool UnloadModuleA_SensorFault_M1
        {
            get => _UnloadModuleA_SensorFault_M1;
            set => SetProperty(ref _UnloadModuleA_SensorFault_M1, value);
        }
        private bool _UnloadModuleA_ComponentFault_M1;
        public bool UnloadModuleA_ComponentFault_M1
        {
            get => _UnloadModuleA_ComponentFault_M1;
            set => SetProperty(ref _UnloadModuleA_ComponentFault_M1, value);
        }
        private bool _UnloadModuleA_TraceCommError_M1;
        public bool UnloadModuleA_TraceCommError_M1
        {
            get => _UnloadModuleA_TraceCommError_M1;
            set => SetProperty(ref _UnloadModuleA_TraceCommError_M1, value);
        }
        private bool _UnloadModuleA_MasterCommError_M1;
        public bool UnloadModuleA_MasterCommError_M1
        {
            get => _UnloadModuleA_MasterCommError_M1;
            set => SetProperty(ref _UnloadModuleA_MasterCommError_M1, value);
        }
        private string _UnloadModuleA_ProductCodeTriggerRead_M1;
        public string UnloadModuleA_ProductCodeTriggerRead_M1
        {
            get => _UnloadModuleA_ProductCodeTriggerRead_M1;
            set => SetProperty(ref _UnloadModuleA_ProductCodeTriggerRead_M1, value);
        }
        private string _UnloadModuleA_HourlyProjectNumber_M1;
        public string UnloadModuleA_HourlyProjectNumber_M1
        {
            get => _UnloadModuleA_HourlyProjectNumber_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyProjectNumber_M1, value);
        }
        private int[] _UnloadModuleA_HourlyCapacity1_M1 = new int[12];
        public int[] UnloadModuleA_HourlyCapacity1_M1
        {
            get => _UnloadModuleA_HourlyCapacity1_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyCapacity1_M1, value);
        }
        private int[] _UnloadModuleA_HourlyCapacity2_M1 = new int[12];
        public int[] UnloadModuleA_HourlyCapacity2_M1
        {
            get => _UnloadModuleA_HourlyCapacity2_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyCapacity2_M1, value);
        }
        private int _UnloadModuleA_HourlyStandbyTime_M1;
        public int UnloadModuleA_HourlyStandbyTime_M1
        {
            get => _UnloadModuleA_HourlyStandbyTime_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyStandbyTime_M1, value);
        }
        private int _UnloadModuleA_HourlyFaultTime_M1;
        public int UnloadModuleA_HourlyFaultTime_M1
        {
            get => _UnloadModuleA_HourlyFaultTime_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyFaultTime_M1, value);
        }
        private short _UnloadModuleA_HourlyFaultCount_M1;
        public short UnloadModuleA_HourlyFaultCount_M1
        {
            get => _UnloadModuleA_HourlyFaultCount_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyFaultCount_M1, value);
        }
        private short _UnloadModuleA_HourlySystemNGCount_M1;
        public short UnloadModuleA_HourlySystemNGCount_M1
        {
            get => _UnloadModuleA_HourlySystemNGCount_M1;
            set => SetProperty(ref _UnloadModuleA_HourlySystemNGCount_M1, value);
        }
        private short _UnloadModuleA_HourlyMaterialLoss_M1;
        public short UnloadModuleA_HourlyMaterialLoss_M1
        {
            get => _UnloadModuleA_HourlyMaterialLoss_M1;
            set => SetProperty(ref _UnloadModuleA_HourlyMaterialLoss_M1, value);
        }
        private bool _UnloadModuleA_ProductionConversionTriggered_M1;
        public bool UnloadModuleA_ProductionConversionTriggered_M1
        {
            get => _UnloadModuleA_ProductionConversionTriggered_M1;
            set => SetProperty(ref _UnloadModuleA_ProductionConversionTriggered_M1, value);
        }
        private short _UnloadModuleB_DeviceStatus_M1;
        public short UnloadModuleB_DeviceStatus_M1
        {
            get => _UnloadModuleB_DeviceStatus_M1;
            set => SetProperty(ref _UnloadModuleB_DeviceStatus_M1, value);
        }
        private short _UnloadModuleB_TotalCapacity_M1;
        public short UnloadModuleB_TotalCapacity_M1
        {
            get => _UnloadModuleB_TotalCapacity_M1;
            set => SetProperty(ref _UnloadModuleB_TotalCapacity_M1, value);
        }
        private string _UnloadModuleB_ProjectNumber_M1;
        public string UnloadModuleB_ProjectNumber_M1
        {
            get => _UnloadModuleB_ProjectNumber_M1;
            set => SetProperty(ref _UnloadModuleB_ProjectNumber_M1, value);
        }
        private string _UnloadModuleB_ProductCategory_M1;
        public string UnloadModuleB_ProductCategory_M1
        {
            get => _UnloadModuleB_ProductCategory_M1;
            set => SetProperty(ref _UnloadModuleB_ProductCategory_M1, value);
        }
        private string _UnloadModuleB_AnodeType_M1;
        public string UnloadModuleB_AnodeType_M1
        {
            get => _UnloadModuleB_AnodeType_M1;
            set => SetProperty(ref _UnloadModuleB_AnodeType_M1, value);
        }
        private string _UnloadModuleB_ProductColor_M1;
        public string UnloadModuleB_ProductColor_M1
        {
            get => _UnloadModuleB_ProductColor_M1;
            set => SetProperty(ref _UnloadModuleB_ProductColor_M1, value);
        }
        private string _UnloadModuleB_MaterialCategory_M1;
        public string UnloadModuleB_MaterialCategory_M1
        {
            get => _UnloadModuleB_MaterialCategory_M1;
            set => SetProperty(ref _UnloadModuleB_MaterialCategory_M1, value);
        }
        private string _UnloadModuleB_SandblastingLine_M1;
        public string UnloadModuleB_SandblastingLine_M1
        {
            get => _UnloadModuleB_SandblastingLine_M1;
            set => SetProperty(ref _UnloadModuleB_SandblastingLine_M1, value);
        }
        private bool _UnloadModuleB_SensorFault_M1;
        public bool UnloadModuleB_SensorFault_M1
        {
            get => _UnloadModuleB_SensorFault_M1;
            set => SetProperty(ref _UnloadModuleB_SensorFault_M1, value);
        }
        private bool _UnloadModuleB_ComponentFault_M1;
        public bool UnloadModuleB_ComponentFault_M1
        {
            get => _UnloadModuleB_ComponentFault_M1;
            set => SetProperty(ref _UnloadModuleB_ComponentFault_M1, value);
        }
        private bool _UnloadModuleB_TraceCommError_M1;
        public bool UnloadModuleB_TraceCommError_M1
        {
            get => _UnloadModuleB_TraceCommError_M1;
            set => SetProperty(ref _UnloadModuleB_TraceCommError_M1, value);
        }
        private bool _UnloadModuleB_MasterCommError_M1;
        public bool UnloadModuleB_MasterCommError_M1
        {
            get => _UnloadModuleB_MasterCommError_M1;
            set => SetProperty(ref _UnloadModuleB_MasterCommError_M1, value);
        }
        private string _UnloadModuleB_ProductCodeTriggerRead_M1;
        public string UnloadModuleB_ProductCodeTriggerRead_M1
        {
            get => _UnloadModuleB_ProductCodeTriggerRead_M1;
            set => SetProperty(ref _UnloadModuleB_ProductCodeTriggerRead_M1, value);
        }
        private string _UnloadModuleB_HourlyProjectNumber_M1;
        public string UnloadModuleB_HourlyProjectNumber_M1
        {
            get => _UnloadModuleB_HourlyProjectNumber_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyProjectNumber_M1, value);
        }
        private int[] _UnloadModuleB_HourlyCapacity1_M1 = new int[12];
        public int[] UnloadModuleB_HourlyCapacity1_M1
        {
            get => _UnloadModuleB_HourlyCapacity1_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyCapacity1_M1, value);
        }
        private int[] _UnloadModuleB_HourlyCapacity2_M1 = new int[12];
        public int[] UnloadModuleB_HourlyCapacity2_M1
        {
            get => _UnloadModuleB_HourlyCapacity2_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyCapacity2_M1, value);
        }
        private int _UnloadModuleB_HourlyStandbyTime_M1;
        public int UnloadModuleB_HourlyStandbyTime_M1
        {
            get => _UnloadModuleB_HourlyStandbyTime_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyStandbyTime_M1, value);
        }
        private int _UnloadModuleB_HourlyFaultTime_M1;
        public int UnloadModuleB_HourlyFaultTime_M1
        {
            get => _UnloadModuleB_HourlyFaultTime_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyFaultTime_M1, value);
        }
        private short _UnloadModuleB_HourlyFaultCount_M1;
        public short UnloadModuleB_HourlyFaultCount_M1
        {
            get => _UnloadModuleB_HourlyFaultCount_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyFaultCount_M1, value);
        }
        private short _UnloadModuleB_HourlySystemNGCount_M1;
        public short UnloadModuleB_HourlySystemNGCount_M1
        {
            get => _UnloadModuleB_HourlySystemNGCount_M1;
            set => SetProperty(ref _UnloadModuleB_HourlySystemNGCount_M1, value);
        }
        private short _UnloadModuleB_HourlyMaterialLoss_M1;
        public short UnloadModuleB_HourlyMaterialLoss_M1
        {
            get => _UnloadModuleB_HourlyMaterialLoss_M1;
            set => SetProperty(ref _UnloadModuleB_HourlyMaterialLoss_M1, value);
        }
        private bool _LoadingPier1_Status_M1;
        public bool LoadingPier1_Status_M1
        {
            get => _LoadingPier1_Status_M1;
            set => SetProperty(ref _LoadingPier1_Status_M1, value);
        }
        private bool _LoadingPier2_Status_M1;
        public bool LoadingPier2_Status_M1
        {
            get => _LoadingPier2_Status_M1;
            set => SetProperty(ref _LoadingPier2_Status_M1, value);
        }
        private bool _HangingOKPier_M1;
        public bool HangingOKPier_M1
        {
            get => _HangingOKPier_M1;
            set => SetProperty(ref _HangingOKPier_M1, value);
        }
        private bool _PlaceNGPier_M1;
        public bool PlaceNGPier_M1
        {
            get => _PlaceNGPier_M1;
            set => SetProperty(ref _PlaceNGPier_M1, value);
        }
        private bool _UnhangingOKPier_M1;
        public bool UnhangingOKPier_M1
        {
            get => _UnhangingOKPier_M1;
            set => SetProperty(ref _UnhangingOKPier_M1, value);
        }
        private bool _UnloadingPier1_Status_M1;
        public bool UnloadingPier1_Status_M1
        {
            get => _UnloadingPier1_Status_M1;
            set => SetProperty(ref _UnloadingPier1_Status_M1, value);
        }
        private bool _UnloadingPier2_Status_M1;
        public bool UnloadingPier2_Status_M1
        {
            get => _UnloadingPier2_Status_M1;
            set => SetProperty(ref _UnloadingPier2_Status_M1, value);
        }
        private short _LoadProductRobot_Status_M1;
        public short LoadProductRobot_Status_M1
        {
            get => _LoadProductRobot_Status_M1;
            set => SetProperty(ref _LoadProductRobot_Status_M1, value);
        }
        private short _LoadFixtureRobot_Status_M1;
        public short LoadFixtureRobot_Status_M1
        {
            get => _LoadFixtureRobot_Status_M1;
            set => SetProperty(ref _LoadFixtureRobot_Status_M1, value);
        }
        private short _UnloadProductRobot_Status_M1;
        public short UnloadProductRobot_Status_M1
        {
            get => _UnloadProductRobot_Status_M1;
            set => SetProperty(ref _UnloadProductRobot_Status_M1, value);
        }
        private short _UnloadFixtureRobot_Status_M1;
        public short UnloadFixtureRobot_Status_M1
        {
            get => _UnloadFixtureRobot_Status_M1;
            set => SetProperty(ref _UnloadFixtureRobot_Status_M1, value);
        }
        private short _DropModuleA_DeviceStatus_M1;
        public short DropModuleA_DeviceStatus_M1
        {
            get => _DropModuleA_DeviceStatus_M1;
            set => SetProperty(ref _DropModuleA_DeviceStatus_M1, value);
        }
        private short _UpperFlipper_DeviceStatus_M1;
        public short UpperFlipper_DeviceStatus_M1
        {
            get => _UpperFlipper_DeviceStatus_M1;
            set => SetProperty(ref _UpperFlipper_DeviceStatus_M1, value);
        }
        private short _LowerFlipper_DeviceStatus_M1;
        public short LowerFlipper_DeviceStatus_M1
        {
            get => _LowerFlipper_DeviceStatus_M1;
            set => SetProperty(ref _LowerFlipper_DeviceStatus_M1, value);
        }
        private short _DropModuleA_TotalCapacity_M1;
        public short DropModuleA_TotalCapacity_M1
        {
            get => _DropModuleA_TotalCapacity_M1;
            set => SetProperty(ref _DropModuleA_TotalCapacity_M1, value);
        }
        private short _UpperFlipper_TotalCapacity_M1;
        public short UpperFlipper_TotalCapacity_M1
        {
            get => _UpperFlipper_TotalCapacity_M1;
            set => SetProperty(ref _UpperFlipper_TotalCapacity_M1, value);
        }
        private short _LowerFlipper_TotalCapacity_M1;
        public short LowerFlipper_TotalCapacity_M1
        {
            get => _LowerFlipper_TotalCapacity_M1;
            set => SetProperty(ref _LowerFlipper_TotalCapacity_M1, value);
        }
        private string _DropModuleA_ProjectNumber_M1;
        public string DropModuleA_ProjectNumber_M1
        {
            get => _DropModuleA_ProjectNumber_M1;
            set => SetProperty(ref _DropModuleA_ProjectNumber_M1, value);
        }
        private string _DropModuleA_ProductCategory_M1;
        public string DropModuleA_ProductCategory_M1
        {
            get => _DropModuleA_ProductCategory_M1;
            set => SetProperty(ref _DropModuleA_ProductCategory_M1, value);
        }
        private string _DropModuleA_AnodeType_M1;
        public string DropModuleA_AnodeType_M1
        {
            get => _DropModuleA_AnodeType_M1;
            set => SetProperty(ref _DropModuleA_AnodeType_M1, value);
        }
        private string _DropModuleA_ProductColor_M1;
        public string DropModuleA_ProductColor_M1
        {
            get => _DropModuleA_ProductColor_M1;
            set => SetProperty(ref _DropModuleA_ProductColor_M1, value);
        }
        private string _DropModuleA_MaterialCategory_M1;
        public string DropModuleA_MaterialCategory_M1
        {
            get => _DropModuleA_MaterialCategory_M1;
            set => SetProperty(ref _DropModuleA_MaterialCategory_M1, value);
        }
        private string _DropModuleA_SandblastingLine_M1;
        public string DropModuleA_SandblastingLine_M1
        {
            get => _DropModuleA_SandblastingLine_M1;
            set => SetProperty(ref _DropModuleA_SandblastingLine_M1, value);
        }
        private string _UpperFlipper_ProjectNumber_M1;
        public string UpperFlipper_ProjectNumber_M1
        {
            get => _UpperFlipper_ProjectNumber_M1;
            set => SetProperty(ref _UpperFlipper_ProjectNumber_M1, value);
        }
        private string _UpperFlipper_ProductCategory_M1;
        public string UpperFlipper_ProductCategory_M1
        {
            get => _UpperFlipper_ProductCategory_M1;
            set => SetProperty(ref _UpperFlipper_ProductCategory_M1, value);
        }
        private string _UpperFlipper_AnodeType_M1;
        public string UpperFlipper_AnodeType_M1
        {
            get => _UpperFlipper_AnodeType_M1;
            set => SetProperty(ref _UpperFlipper_AnodeType_M1, value);
        }
        private string _UpperFlipper_ProductColor_M1;
        public string UpperFlipper_ProductColor_M1
        {
            get => _UpperFlipper_ProductColor_M1;
            set => SetProperty(ref _UpperFlipper_ProductColor_M1, value);
        }
        private string _UpperFlipper_MaterialCategory_M1;
        public string UpperFlipper_MaterialCategory_M1
        {
            get => _UpperFlipper_MaterialCategory_M1;
            set => SetProperty(ref _UpperFlipper_MaterialCategory_M1, value);
        }
        private string _UpperFlipper_SandblastingLine_M1;
        public string UpperFlipper_SandblastingLine_M1
        {
            get => _UpperFlipper_SandblastingLine_M1;
            set => SetProperty(ref _UpperFlipper_SandblastingLine_M1, value);
        }
        private string _LowerFlipper_ProjectNumber_M1;
        public string LowerFlipper_ProjectNumber_M1
        {
            get => _LowerFlipper_ProjectNumber_M1;
            set => SetProperty(ref _LowerFlipper_ProjectNumber_M1, value);
        }
        private string _LowerFlipper_ProductCategory_M1;
        public string LowerFlipper_ProductCategory_M1
        {
            get => _LowerFlipper_ProductCategory_M1;
            set => SetProperty(ref _LowerFlipper_ProductCategory_M1, value);
        }
        private string _LowerFlipper_AnodeType_M1;
        public string LowerFlipper_AnodeType_M1
        {
            get => _LowerFlipper_AnodeType_M1;
            set => SetProperty(ref _LowerFlipper_AnodeType_M1, value);
        }
        private string _LowerFlipper_ProductColor_M1;
        public string LowerFlipper_ProductColor_M1
        {
            get => _LowerFlipper_ProductColor_M1;
            set => SetProperty(ref _LowerFlipper_ProductColor_M1, value);
        }
        private string _LowerFlipper_MaterialCategory_M1;
        public string LowerFlipper_MaterialCategory_M1
        {
            get => _LowerFlipper_MaterialCategory_M1;
            set => SetProperty(ref _LowerFlipper_MaterialCategory_M1, value);
        }
        private string _LowerFlipper_SandblastingLine_M1;
        public string LowerFlipper_SandblastingLine_M1
        {
            get => _LowerFlipper_SandblastingLine_M1;
            set => SetProperty(ref _LowerFlipper_SandblastingLine_M1, value);
        }
        private bool _DropModuleA_SensorFault_M1;
        public bool DropModuleA_SensorFault_M1
        {
            get => _DropModuleA_SensorFault_M1;
            set => SetProperty(ref _DropModuleA_SensorFault_M1, value);
        }
        private bool _DropModuleA_ComponentFault_M1;
        public bool DropModuleA_ComponentFault_M1
        {
            get => _DropModuleA_ComponentFault_M1;
            set => SetProperty(ref _DropModuleA_ComponentFault_M1, value);
        }
        private bool _DropModuleA_TraceCommError_M1;
        public bool DropModuleA_TraceCommError_M1
        {
            get => _DropModuleA_TraceCommError_M1;
            set => SetProperty(ref _DropModuleA_TraceCommError_M1, value);
        }
        private bool _DropModuleA_MasterCommError_M1;
        public bool DropModuleA_MasterCommError_M1
        {
            get => _DropModuleA_MasterCommError_M1;
            set => SetProperty(ref _DropModuleA_MasterCommError_M1, value);
        }
        private bool _UpperFlipper_SensorFault_M1;
        public bool UpperFlipper_SensorFault_M1
        {
            get => _UpperFlipper_SensorFault_M1;
            set => SetProperty(ref _UpperFlipper_SensorFault_M1, value);
        }
        private bool _UpperFlipper_ComponentFault_M1;
        public bool UpperFlipper_ComponentFault_M1
        {
            get => _UpperFlipper_ComponentFault_M1;
            set => SetProperty(ref _UpperFlipper_ComponentFault_M1, value);
        }
        private bool _UpperFlipper_TraceCommError_M1;
        public bool UpperFlipper_TraceCommError_M1
        {
            get => _UpperFlipper_TraceCommError_M1;
            set => SetProperty(ref _UpperFlipper_TraceCommError_M1, value);
        }
        private bool _UpperFlipper_HMI_DataExchangeFault_M1;
        public bool UpperFlipper_HMI_DataExchangeFault_M1
        {
            get => _UpperFlipper_HMI_DataExchangeFault_M1;
            set => SetProperty(ref _UpperFlipper_HMI_DataExchangeFault_M1, value);
        }
        private bool _UpperFlipper_Robot_DataExchangeFault_M1;
        public bool UpperFlipper_Robot_DataExchangeFault_M1
        {
            get => _UpperFlipper_Robot_DataExchangeFault_M1;
            set => SetProperty(ref _UpperFlipper_Robot_DataExchangeFault_M1, value);
        }
        private bool _LowerFlipper_SensorFault_M1;
        public bool LowerFlipper_SensorFault_M1
        {
            get => _LowerFlipper_SensorFault_M1;
            set => SetProperty(ref _LowerFlipper_SensorFault_M1, value);
        }
        private bool _LowerFlipper_ComponentFault_M1;
        public bool LowerFlipper_ComponentFault_M1
        {
            get => _LowerFlipper_ComponentFault_M1;
            set => SetProperty(ref _LowerFlipper_ComponentFault_M1, value);
        }
        private bool _LowerFlipper_TraceCommError_M1;
        public bool LowerFlipper_TraceCommError_M1
        {
            get => _LowerFlipper_TraceCommError_M1;
            set => SetProperty(ref _LowerFlipper_TraceCommError_M1, value);
        }
        private bool _LowerFlipper_HMI_DataExchangeFault_M1;
        public bool LowerFlipper_HMI_DataExchangeFault_M1
        {
            get => _LowerFlipper_HMI_DataExchangeFault_M1;
            set => SetProperty(ref _LowerFlipper_HMI_DataExchangeFault_M1, value);
        }
        private bool _LowerFlipper_Robot_DataExchangeFault_M1;
        public bool LowerFlipper_Robot_DataExchangeFault_M1
        {
            get => _LowerFlipper_Robot_DataExchangeFault_M1;
            set => SetProperty(ref _LowerFlipper_Robot_DataExchangeFault_M1, value);
        }
        private string _UpperHangFlipper_ProductCodeTriggerRead_M1;
        public string UpperHangFlipper_ProductCodeTriggerRead_M1
        {
            get => _UpperHangFlipper_ProductCodeTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_ProductCodeTriggerRead_M1, value);
        }
        private string _UpperHangFlipper_FixtureCodeTriggerRead_M1;
        public string UpperHangFlipper_FixtureCodeTriggerRead_M1
        {
            get => _UpperHangFlipper_FixtureCodeTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_FixtureCodeTriggerRead_M1, value);
        }
        private string _UpperHangFlipper_ProjectNumberTriggerRead_M1;
        public string UpperHangFlipper_ProjectNumberTriggerRead_M1
        {
            get => _UpperHangFlipper_ProjectNumberTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_ProjectNumberTriggerRead_M1, value);
        }
        private string _UpperHangFlipper_MaterialCategoryTriggerRead_M1;
        public string UpperHangFlipper_MaterialCategoryTriggerRead_M1
        {
            get => _UpperHangFlipper_MaterialCategoryTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_MaterialCategoryTriggerRead_M1, value);
        }
        private string _UpperHangFlipper_AnodeTypeTriggerRead_M1;
        public string UpperHangFlipper_AnodeTypeTriggerRead_M1
        {
            get => _UpperHangFlipper_AnodeTypeTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_AnodeTypeTriggerRead_M1, value);
        }
        private string _UpperHangFlipper_ColorTriggerRead_M1;
        public string UpperHangFlipper_ColorTriggerRead_M1
        {
            get => _UpperHangFlipper_ColorTriggerRead_M1;
            set => SetProperty(ref _UpperHangFlipper_ColorTriggerRead_M1, value);
        }
        private string _LowerFlipper_FixtureCodeTriggerRead_M1;
        public string LowerFlipper_FixtureCodeTriggerRead_M1
        {
            get => _LowerFlipper_FixtureCodeTriggerRead_M1;
            set => SetProperty(ref _LowerFlipper_FixtureCodeTriggerRead_M1, value);
        }
        private string _DropModuleA_HourlyProjectNumber_M1;
        public string DropModuleA_HourlyProjectNumber_M1
        {
            get => _DropModuleA_HourlyProjectNumber_M1;
            set => SetProperty(ref _DropModuleA_HourlyProjectNumber_M1, value);
        }
        private int[] _DropModuleA_HourlyCapacity1_M1 = new int[12];
        public int[] DropModuleA_HourlyCapacity1_M1
        {
            get => _DropModuleA_HourlyCapacity1_M1;
            set => SetProperty(ref _DropModuleA_HourlyCapacity1_M1, value);
        }
        private int[] _DropModuleA_HourlyCapacity2_M1 = new int[12];
        public int[] DropModuleA_HourlyCapacity2_M1
        {
            get => _DropModuleA_HourlyCapacity2_M1;
            set => SetProperty(ref _DropModuleA_HourlyCapacity2_M1, value);
        }
        private int _DropModuleA_HourlyStandbyTime_M1;
        public int DropModuleA_HourlyStandbyTime_M1
        {
            get => _DropModuleA_HourlyStandbyTime_M1;
            set => SetProperty(ref _DropModuleA_HourlyStandbyTime_M1, value);
        }
        private int _DropModuleA_HourlyFaultTime_M1;
        public int DropModuleA_HourlyFaultTime_M1
        {
            get => _DropModuleA_HourlyFaultTime_M1;
            set => SetProperty(ref _DropModuleA_HourlyFaultTime_M1, value);
        }
        private short _DropModuleA_HourlyFaultCount_M1;
        public short DropModuleA_HourlyFaultCount_M1
        {
            get => _DropModuleA_HourlyFaultCount_M1;
            set => SetProperty(ref _DropModuleA_HourlyFaultCount_M1, value);
        }
        private short _DropModuleA_HourlySystemNGCount_M1;
        public short DropModuleA_HourlySystemNGCount_M1
        {
            get => _DropModuleA_HourlySystemNGCount_M1;
            set => SetProperty(ref _DropModuleA_HourlySystemNGCount_M1, value);
        }
        private short _DropModuleA_HourlyMaterialLoss_M1;
        public short DropModuleA_HourlyMaterialLoss_M1
        {
            get => _DropModuleA_HourlyMaterialLoss_M1;
            set => SetProperty(ref _DropModuleA_HourlyMaterialLoss_M1, value);
        }
        private string _UpperFlipper_HourlyProductTypeFlag_M1;
        public string UpperFlipper_HourlyProductTypeFlag_M1
        {
            get => _UpperFlipper_HourlyProductTypeFlag_M1;
            set => SetProperty(ref _UpperFlipper_HourlyProductTypeFlag_M1, value);
        }
        private string _UpperFlipper_HourlyProjectNumber_M1;
        public string UpperFlipper_HourlyProjectNumber_M1
        {
            get => _UpperFlipper_HourlyProjectNumber_M1;
            set => SetProperty(ref _UpperFlipper_HourlyProjectNumber_M1, value);
        }
        private string _UpperFlipper_HourlyBatch_M1;
        public string UpperFlipper_HourlyBatch_M1
        {
            get => _UpperFlipper_HourlyBatch_M1;
            set => SetProperty(ref _UpperFlipper_HourlyBatch_M1, value);
        }
        private string _UpperFlipper_HourlyAnodeType_M1;
        public string UpperFlipper_HourlyAnodeType_M1
        {
            get => _UpperFlipper_HourlyAnodeType_M1;
            set => SetProperty(ref _UpperFlipper_HourlyAnodeType_M1, value);
        }
        private string _UpperFlipper_HourlyMaterialCategory_M1;
        public string UpperFlipper_HourlyMaterialCategory_M1
        {
            get => _UpperFlipper_HourlyMaterialCategory_M1;
            set => SetProperty(ref _UpperFlipper_HourlyMaterialCategory_M1, value);
        }
        private int[] _UpperFlipper_HourlyCapacity1_M1 = new int[12];
        public int[] UpperFlipper_HourlyCapacity1_M1
        {
            get => _UpperFlipper_HourlyCapacity1_M1;
            set => SetProperty(ref _UpperFlipper_HourlyCapacity1_M1, value);
        }
        private int[] _UpperFlipper_HourlyCapacity2_M1 = new int[12];
        public int[] UpperFlipper_HourlyCapacity2_M1
        {
            get => _UpperFlipper_HourlyCapacity2_M1;
            set => SetProperty(ref _UpperFlipper_HourlyCapacity2_M1, value);
        }
        private int _UpperFlipper_HourlyStandbyTime_M1;
        public int UpperFlipper_HourlyStandbyTime_M1
        {
            get => _UpperFlipper_HourlyStandbyTime_M1;
            set => SetProperty(ref _UpperFlipper_HourlyStandbyTime_M1, value);
        }
        private int _UpperFlipper_HourlyFaultTime_M1;
        public int UpperFlipper_HourlyFaultTime_M1
        {
            get => _UpperFlipper_HourlyFaultTime_M1;
            set => SetProperty(ref _UpperFlipper_HourlyFaultTime_M1, value);
        }
        private short _UpperFlipper_HourlyFaultCount_M1;
        public short UpperFlipper_HourlyFaultCount_M1
        {
            get => _UpperFlipper_HourlyFaultCount_M1;
            set => SetProperty(ref _UpperFlipper_HourlyFaultCount_M1, value);
        }
        private short _UpperFlipper_HourlyMixCount_M1;
        public short UpperFlipper_HourlyMixCount_M1
        {
            get => _UpperFlipper_HourlyMixCount_M1;
            set => SetProperty(ref _UpperFlipper_HourlyMixCount_M1, value);
        }
        private short _UpperFlipper_HourlyScanNGCount_M1;
        public short UpperFlipper_HourlyScanNGCount_M1
        {
            get => _UpperFlipper_HourlyScanNGCount_M1;
            set => SetProperty(ref _UpperFlipper_HourlyScanNGCount_M1, value);
        }
        private short _UpperFlipper_HourlySystemFeedbackCount_M1;
        public short UpperFlipper_HourlySystemFeedbackCount_M1
        {
            get => _UpperFlipper_HourlySystemFeedbackCount_M1;
            set => SetProperty(ref _UpperFlipper_HourlySystemFeedbackCount_M1, value);
        }
        private string _LowerFlipper_HourlyProductTypeFlag_M1;
        public string LowerFlipper_HourlyProductTypeFlag_M1
        {
            get => _LowerFlipper_HourlyProductTypeFlag_M1;
            set => SetProperty(ref _LowerFlipper_HourlyProductTypeFlag_M1, value);
        }
        private string _LowerFlipper_HourlyProjectNumber_M1;
        public string LowerFlipper_HourlyProjectNumber_M1
        {
            get => _LowerFlipper_HourlyProjectNumber_M1;
            set => SetProperty(ref _LowerFlipper_HourlyProjectNumber_M1, value);
        }
        private string _LowerFlipper_HourlyBatch_M1;
        public string LowerFlipper_HourlyBatch_M1
        {
            get => _LowerFlipper_HourlyBatch_M1;
            set => SetProperty(ref _LowerFlipper_HourlyBatch_M1, value);
        }
        private string _LowerFlipper_HourlyAnodeType_M1;
        public string LowerFlipper_HourlyAnodeType_M1
        {
            get => _LowerFlipper_HourlyAnodeType_M1;
            set => SetProperty(ref _LowerFlipper_HourlyAnodeType_M1, value);
        }
        private string _LowerFlipper_HourlyMaterialCategory_M1;
        public string LowerFlipper_HourlyMaterialCategory_M1
        {
            get => _LowerFlipper_HourlyMaterialCategory_M1;
            set => SetProperty(ref _LowerFlipper_HourlyMaterialCategory_M1, value);
        }
        private int[] _LowerFlipper_HourlyCapacity1_M1 = new int[12];
        public int[] LowerFlipper_HourlyCapacity1_M1
        {
            get => _LowerFlipper_HourlyCapacity1_M1;
            set => SetProperty(ref _LowerFlipper_HourlyCapacity1_M1, value);
        }
        private int[] _LowerFlipper_HourlyCapacity2_M1 = new int[12];
        public int[] LowerFlipper_HourlyCapacity2_M1
        {
            get => _LowerFlipper_HourlyCapacity2_M1;
            set => SetProperty(ref _LowerFlipper_HourlyCapacity2_M1, value);
        }
        private int _LowerFlipper_HourlyCapacityHelper1_M1;
        public int LowerFlipper_HourlyCapacityHelper1_M1
        {
            get => _LowerFlipper_HourlyCapacityHelper1_M1;
            set => SetProperty(ref _LowerFlipper_HourlyCapacityHelper1_M1, value);
        }
        private int _LowerFlipper_HourlyCapacityHelper2_M1;
        public int LowerFlipper_HourlyCapacityHelper2_M1
        {
            get => _LowerFlipper_HourlyCapacityHelper2_M1;
            set => SetProperty(ref _LowerFlipper_HourlyCapacityHelper2_M1, value);
        }
        private int _LowerFlipper_HourlyStandbyTime_M1;
        public int LowerFlipper_HourlyStandbyTime_M1
        {
            get => _LowerFlipper_HourlyStandbyTime_M1;
            set => SetProperty(ref _LowerFlipper_HourlyStandbyTime_M1, value);
        }
        private int _LowerFlipper_HourlyFaultTime_M1;
        public int LowerFlipper_HourlyFaultTime_M1
        {
            get => _LowerFlipper_HourlyFaultTime_M1;
            set => SetProperty(ref _LowerFlipper_HourlyFaultTime_M1, value);
        }
        private short _LowerFlipper_HourlyFaultCount_M1;
        public short LowerFlipper_HourlyFaultCount_M1
        {
            get => _LowerFlipper_HourlyFaultCount_M1;
            set => SetProperty(ref _LowerFlipper_HourlyFaultCount_M1, value);
        }
        private short _LowerFlipper_HourlyMixCount_M1;
        public short LowerFlipper_HourlyMixCount_M1
        {
            get => _LowerFlipper_HourlyMixCount_M1;
            set => SetProperty(ref _LowerFlipper_HourlyMixCount_M1, value);
        }
        private short _LowerFlipper_HourlyScanNGCount_M1;
        public short LowerFlipper_HourlyScanNGCount_M1
        {
            get => _LowerFlipper_HourlyScanNGCount_M1;
            set => SetProperty(ref _LowerFlipper_HourlyScanNGCount_M1, value);
        }
        private short _LowerFlipper_HourlySystemFeedbackCount_M1;
        public short LowerFlipper_HourlySystemFeedbackCount_M1
        {
            get => _LowerFlipper_HourlySystemFeedbackCount_M1;
            set => SetProperty(ref _LowerFlipper_HourlySystemFeedbackCount_M1, value);
        }
        private short _DropModuleB_DeviceStatus_M1;
        public short DropModuleB_DeviceStatus_M1
        {
            get => _DropModuleB_DeviceStatus_M1;
            set => SetProperty(ref _DropModuleB_DeviceStatus_M1, value);
        }
        private short _DropModuleB_TotalCapacity_M1;
        public short DropModuleB_TotalCapacity_M1
        {
            get => _DropModuleB_TotalCapacity_M1;
            set => SetProperty(ref _DropModuleB_TotalCapacity_M1, value);
        }
        private string _DropModuleB_ProjectNumber_M1;
        public string DropModuleB_ProjectNumber_M1
        {
            get => _DropModuleB_ProjectNumber_M1;
            set => SetProperty(ref _DropModuleB_ProjectNumber_M1, value);
        }
        private string _DropModuleB_ProductCategory_M1;
        public string DropModuleB_ProductCategory_M1
        {
            get => _DropModuleB_ProductCategory_M1;
            set => SetProperty(ref _DropModuleB_ProductCategory_M1, value);
        }
        private string _DropModuleB_AnodeType_M1;
        public string DropModuleB_AnodeType_M1
        {
            get => _DropModuleB_AnodeType_M1;
            set => SetProperty(ref _DropModuleB_AnodeType_M1, value);
        }
        private string _DropModuleB_ProductColor_M1;
        public string DropModuleB_ProductColor_M1
        {
            get => _DropModuleB_ProductColor_M1;
            set => SetProperty(ref _DropModuleB_ProductColor_M1, value);
        }
        private string _DropModuleB_MaterialCategory_M1;
        public string DropModuleB_MaterialCategory_M1
        {
            get => _DropModuleB_MaterialCategory_M1;
            set => SetProperty(ref _DropModuleB_MaterialCategory_M1, value);
        }
        private string _DropModuleB_SandblastingLine_M1;
        public string DropModuleB_SandblastingLine_M1
        {
            get => _DropModuleB_SandblastingLine_M1;
            set => SetProperty(ref _DropModuleB_SandblastingLine_M1, value);
        }
        private bool _DropModuleB_SensorFault_M1;
        public bool DropModuleB_SensorFault_M1
        {
            get => _DropModuleB_SensorFault_M1;
            set => SetProperty(ref _DropModuleB_SensorFault_M1, value);
        }
        private bool _DropModuleB_ComponentFault_M1;
        public bool DropModuleB_ComponentFault_M1
        {
            get => _DropModuleB_ComponentFault_M1;
            set => SetProperty(ref _DropModuleB_ComponentFault_M1, value);
        }
        private bool _DropModuleB_TraceCommError_M1;
        public bool DropModuleB_TraceCommError_M1
        {
            get => _DropModuleB_TraceCommError_M1;
            set => SetProperty(ref _DropModuleB_TraceCommError_M1, value);
        }
        private bool _DropModuleB_MasterCommError_M1;
        public bool DropModuleB_MasterCommError_M1
        {
            get => _DropModuleB_MasterCommError_M1;
            set => SetProperty(ref _DropModuleB_MasterCommError_M1, value);
        }
        private string _DropModuleB_HourlyProjectNumber_M1;
        public string DropModuleB_HourlyProjectNumber_M1
        {
            get => _DropModuleB_HourlyProjectNumber_M1;
            set => SetProperty(ref _DropModuleB_HourlyProjectNumber_M1, value);
        }
        private int[] _DropModuleB_HourlyCapacity1_M1 = new int[12];
        public int[] DropModuleB_HourlyCapacity1_M1
        {
            get => _DropModuleB_HourlyCapacity1_M1;
            set => SetProperty(ref _DropModuleB_HourlyCapacity1_M1, value);
        }
        private int[] _DropModuleB_HourlyCapacity2_M1 = new int[12];
        public int[] DropModuleB_HourlyCapacity2_M1
        {
            get => _DropModuleB_HourlyCapacity2_M1;
            set => SetProperty(ref _DropModuleB_HourlyCapacity2_M1, value);
        }
        private int _DropModuleB_HourlyStandbyTime_M1;
        public int DropModuleB_HourlyStandbyTime_M1
        {
            get => _DropModuleB_HourlyStandbyTime_M1;
            set => SetProperty(ref _DropModuleB_HourlyStandbyTime_M1, value);
        }
        private int _DropModuleB_HourlyFaultTime_M1;
        public int DropModuleB_HourlyFaultTime_M1
        {
            get => _DropModuleB_HourlyFaultTime_M1;
            set => SetProperty(ref _DropModuleB_HourlyFaultTime_M1, value);
        }
        private short _DropModuleB_HourlyFaultCount_M1;
        public short DropModuleB_HourlyFaultCount_M1
        {
            get => _DropModuleB_HourlyFaultCount_M1;
            set => SetProperty(ref _DropModuleB_HourlyFaultCount_M1, value);
        }
        private short _DropModuleB_HourlySystemNGCount_M1;
        public short DropModuleB_HourlySystemNGCount_M1
        {
            get => _DropModuleB_HourlySystemNGCount_M1;
            set => SetProperty(ref _DropModuleB_HourlySystemNGCount_M1, value);
        }
        private short _DropModuleB_HourlyMaterialLoss_M1;
        public short DropModuleB_HourlyMaterialLoss_M1
        {
            get => _DropModuleB_HourlyMaterialLoss_M1;
            set => SetProperty(ref _DropModuleB_HourlyMaterialLoss_M1, value);
        }
        #endregion

        #region Task Helpers
        private Dictionary<string, CancellationTokenSource> _tasks = new Dictionary<string, CancellationTokenSource>();

        private void StartTask(string name, Func<CancellationToken, Task> action)
        {
            var cts = new CancellationTokenSource();
            _tasks[name] = cts;
            Task.Run(() => action(cts.Token), cts.Token);
        }

        private async Task BatchMonitorRegisters(CancellationToken token, IModbusService plc, int start, int length, Action<ushort[]> mapData)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(Frequency, token);
                    if (plc == null || !plc.IsConnected) continue;
                    string raw = await plc.ReadRegistersAsync(start.ToString(), (ushort)length);
                    ushort[] data = ParseRegisters(raw);
                    if (data.Length > 0) mapData(data);
                }
                catch {}
            }
        }

        private async Task BatchMonitorCoils(CancellationToken token, IModbusService plc, int start, int length, Action<bool[]> mapData)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(Frequency, token);
                    if (plc == null || !plc.IsConnected) continue;
                    string raw = await plc.ReadCoilsAsync(start.ToString(), (ushort)length);
                    bool[] data = ParseCoils(raw);
                    if (data.Length > 0) mapData(data);
                }
                catch {}
            }
        }

        private async Task RunPeriodicLog<T>(CancellationToken token, int period, IModbusService plc, Func<T> createEntity, Action<T, IModbusService> fillEntity, Func<T, Task> saveEntity)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(period, token);
                    if (plc == null || !plc.IsConnected) continue;
                    var entity = createEntity();
                    fillEntity(entity, plc);
                    await saveEntity(entity);
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
        }

        private async Task RunChangeLog<T>(CancellationToken token, int period, IModbusService plc, Func<T> createEntity, Action<T, IModbusService> fillEntity, Func<T, Task> saveEntity, Func<T, T, bool> isDifferent)
        {
            T lastEntity = default;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(period, token);
                    if (plc == null || !plc.IsConnected) continue;
                    var entity = createEntity();
                    fillEntity(entity, plc);

                    if (lastEntity == null || isDifferent(entity, lastEntity))
                    {
                        await saveEntity(entity);
                        lastEntity = entity;
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
        }

        private async Task RunHandshakeLog<T>(CancellationToken token, int period, IModbusService plc, string triggerAddr, string returnAddr, Func<T> createEntity, Action<T, IModbusService> fillEntity, Func<T, Task> saveEntity)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(period, token);
                    if (plc == null || !plc.IsConnected) continue;
                    // Use ReadRegisters for trigger check to avoid byte order issues
                    string tStr = plc.ReadRegisters(triggerAddr, 1);
                    if (ParseInt(tStr) != 11) continue;

                    var entity = createEntity();
                    fillEntity(entity, plc);
                    await saveEntity(entity);

                    plc.WriteRegisters(returnAddr, 11);

                    Stopwatch sw = Stopwatch.StartNew();
                    while (sw.ElapsedMilliseconds < 5000)
                    {
                        string rStr = plc.ReadRegisters(returnAddr, 1);
                        if (ParseInt(rStr) == 0) break;
                        await Task.Delay(100, token);
                    }

                    sw.Restart();
                    while (sw.ElapsedMilliseconds < 5000)
                    {
                        string tEndStr = plc.ReadRegisters(triggerAddr, 1);
                        if (ParseInt(tEndStr) == 0) break;
                        await Task.Delay(100, token);
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
        }
        #endregion

        public void StartAllTasks()
        {
            foreach (var kvp in _tasks) kvp.Value.Cancel();
            _tasks.Clear();

            if (Frequency <= 0) return;

            StartTask("UnLoadModuleA_M1_Coils_0", t => BatchMonitorCoils(t, Global._1UnLoadModuleAPLCModbus, 8688, 1, data => {
                if (0 < data.Length) this.UnloadModuleA_ProductionConversionTriggered_M1 = data[0];
            }));
            StartTask("UnLoadModuleA_M1_Coils_1", t => BatchMonitorCoils(t, Global._1UnLoadModuleAPLCModbus, 15292, 4, data => {
                if (0 < data.Length) this.UnloadModuleA_SensorFault_M1 = data[0];
                if (1 < data.Length) this.UnloadModuleA_ComponentFault_M1 = data[1];
                if (2 < data.Length) this.UnloadModuleA_TraceCommError_M1 = data[2];
                if (3 < data.Length) this.UnloadModuleA_MasterCommError_M1 = data[3];
            }));
            StartTask("UnLoadModuleA_M1_Regs_0", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 4752, 1, data => {
                this.UnloadModuleA_HourlySystemNGCount_M1 = GetShort(data, 0);
            }));
            StartTask("UnLoadModuleA_M1_Regs_1", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 5100, 54, data => {
                this.UnloadModuleA_ProductCodeTriggerRead_M1 = GetString(data, 0, 54);
            }));
            StartTask("UnLoadModuleA_M1_Regs_2", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 6700, 68, data => {
                this.UnloadModuleA_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.UnloadModuleA_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
                this.UnloadModuleA_TotalCapacity_M1 = GetShort(data, 64);
                this.UnloadModuleA_HourlyStandbyTime_M1 = GetInt(data, 66);
            }));
            StartTask("UnLoadModuleA_M1_Regs_3", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 6966, 2, data => {
                this.UnloadModuleA_HourlyFaultTime_M1 = GetInt(data, 0);
            }));
            StartTask("UnLoadModuleA_M1_Regs_4", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 6998, 7, data => {
                this.UnloadModuleA_HourlyFaultCount_M1 = GetShort(data, 0);
                this.UnloadModuleA_HourlyMaterialLoss_M1 = GetShort(data, 1);
                this.UnloadModuleA_DeviceStatus_M1 = GetShort(data, 6);
            }));
            StartTask("UnLoadModuleA_M1_Regs_5", t => BatchMonitorRegisters(t, Global._1UnLoadModuleAPLCModbus, 7400, 39, data => {
                this.UnloadModuleA_ProjectNumber_M1 = GetString(data, 0, 4);
                this.UnloadModuleA_HourlyProjectNumber_M1 = GetString(data, 0, 4);
                this.UnloadModuleA_ProductCategory_M1 = GetString(data, 10, 2);
                this.UnloadModuleA_AnodeType_M1 = GetString(data, 20, 4);
                this.UnloadModuleA_ProductColor_M1 = GetString(data, 25, 4);
                this.UnloadModuleA_MaterialCategory_M1 = GetString(data, 30, 4);
                this.UnloadModuleA_SandblastingLine_M1 = GetString(data, 35, 4);
            }));
            StartTask("UnLoadModuleB_M1_Coils_0", t => BatchMonitorCoils(t, Global._1UnLoadModuleBPLCModbus, 15292, 4, data => {
                if (0 < data.Length) this.UnloadModuleB_SensorFault_M1 = data[0];
                if (1 < data.Length) this.UnloadModuleB_ComponentFault_M1 = data[1];
                if (2 < data.Length) this.UnloadModuleB_TraceCommError_M1 = data[2];
                if (3 < data.Length) this.UnloadModuleB_MasterCommError_M1 = data[3];
            }));
            StartTask("UnLoadModuleB_M1_Regs_0", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 4752, 1, data => {
                this.UnloadModuleB_HourlySystemNGCount_M1 = GetShort(data, 0);
            }));
            StartTask("UnLoadModuleB_M1_Regs_1", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 5100, 54, data => {
                this.UnloadModuleB_ProductCodeTriggerRead_M1 = GetString(data, 0, 54);
            }));
            StartTask("UnLoadModuleB_M1_Regs_2", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 6700, 68, data => {
                this.UnloadModuleB_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.UnloadModuleB_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
                this.UnloadModuleB_TotalCapacity_M1 = GetShort(data, 64);
                this.UnloadModuleB_HourlyStandbyTime_M1 = GetInt(data, 66);
            }));
            StartTask("UnLoadModuleB_M1_Regs_3", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 6966, 2, data => {
                this.UnloadModuleB_HourlyFaultTime_M1 = GetInt(data, 0);
            }));
            StartTask("UnLoadModuleB_M1_Regs_4", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 6998, 7, data => {
                this.UnloadModuleB_HourlyFaultCount_M1 = GetShort(data, 0);
                this.UnloadModuleB_HourlyMaterialLoss_M1 = GetShort(data, 1);
                this.UnloadModuleB_DeviceStatus_M1 = GetShort(data, 6);
            }));
            StartTask("UnLoadModuleB_M1_Regs_5", t => BatchMonitorRegisters(t, Global._1UnLoadModuleBPLCModbus, 7400, 39, data => {
                this.UnloadModuleB_ProjectNumber_M1 = GetString(data, 0, 4);
                this.UnloadModuleB_HourlyProjectNumber_M1 = GetString(data, 0, 4);
                this.UnloadModuleB_ProductCategory_M1 = GetString(data, 10, 2);
                this.UnloadModuleB_AnodeType_M1 = GetString(data, 20, 4);
                this.UnloadModuleB_ProductColor_M1 = GetString(data, 25, 4);
                this.UnloadModuleB_MaterialCategory_M1 = GetString(data, 30, 4);
                this.UnloadModuleB_SandblastingLine_M1 = GetString(data, 35, 4);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Coils_0", t => BatchMonitorCoils(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 15202, 7, data => {
                if (0 < data.Length) this.LoadingPier1_Status_M1 = data[0];
                if (1 < data.Length) this.LoadingPier2_Status_M1 = data[1];
                if (2 < data.Length) this.HangingOKPier_M1 = data[2];
                if (3 < data.Length) this.PlaceNGPier_M1 = data[3];
                if (4 < data.Length) this.UnhangingOKPier_M1 = data[4];
                if (5 < data.Length) this.UnloadingPier1_Status_M1 = data[5];
                if (6 < data.Length) this.UnloadingPier2_Status_M1 = data[6];
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Coils_1", t => BatchMonitorCoils(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 15292, 5, data => {
                if (0 < data.Length) this.DropModuleA_SensorFault_M1 = data[0];
                if (0 < data.Length) this.UpperFlipper_SensorFault_M1 = data[0];
                if (0 < data.Length) this.LowerFlipper_SensorFault_M1 = data[0];
                if (1 < data.Length) this.DropModuleA_ComponentFault_M1 = data[1];
                if (1 < data.Length) this.UpperFlipper_ComponentFault_M1 = data[1];
                if (1 < data.Length) this.LowerFlipper_ComponentFault_M1 = data[1];
                if (2 < data.Length) this.DropModuleA_TraceCommError_M1 = data[2];
                if (2 < data.Length) this.UpperFlipper_TraceCommError_M1 = data[2];
                if (2 < data.Length) this.LowerFlipper_TraceCommError_M1 = data[2];
                if (3 < data.Length) this.DropModuleA_MasterCommError_M1 = data[3];
                if (3 < data.Length) this.UpperFlipper_HMI_DataExchangeFault_M1 = data[3];
                if (3 < data.Length) this.LowerFlipper_HMI_DataExchangeFault_M1 = data[3];
                if (4 < data.Length) this.UpperFlipper_Robot_DataExchangeFault_M1 = data[4];
                if (4 < data.Length) this.LowerFlipper_Robot_DataExchangeFault_M1 = data[4];
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_0", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 530, 67, data => {
                this.LowerFlipper_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.LowerFlipper_HourlyCapacityHelper2_M1 = GetInt(data, 0);
                this.LowerFlipper_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
                this.LowerFlipper_TotalCapacity_M1 = GetShort(data, 66);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_1", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 780, 65, data => {
                this.UpperFlipper_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.UpperFlipper_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
                this.UpperFlipper_TotalCapacity_M1 = GetShort(data, 64);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_2", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 2820, 30, data => {
                this.LowerFlipper_HourlyBatch_M1 = GetString(data, 0, 6);
                this.LowerFlipper_ProjectNumber_M1 = GetString(data, 10, 4);
                this.LowerFlipper_HourlyProjectNumber_M1 = GetString(data, 10, 4);
                this.LowerFlipper_ProductCategory_M1 = GetString(data, 15, 2);
                this.LowerFlipper_AnodeType_M1 = GetString(data, 17, 4);
                this.LowerFlipper_HourlyAnodeType_M1 = GetString(data, 17, 2);
                this.LowerFlipper_ProductColor_M1 = GetString(data, 20, 4);
                this.LowerFlipper_MaterialCategory_M1 = GetString(data, 23, 4);
                this.LowerFlipper_HourlyMaterialCategory_M1 = GetString(data, 23, 2);
                this.LowerFlipper_SandblastingLine_M1 = GetString(data, 26, 4);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_3", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 3000, 51, data => {
                this.UpperHangFlipper_ProductCodeTriggerRead_M1 = GetString(data, 0, 51);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_4", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 4230, 2, data => {
                this.LowerFlipper_HourlyCapacityHelper1_M1 = GetInt(data, 0);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_5", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 4298, 2, data => {
                this.LowerFlipper_HourlyStandbyTime_M1 = GetInt(data, 0);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_6", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 4458, 6, data => {
                this.UpperFlipper_HourlyFaultTime_M1 = GetInt(data, 0);
                this.UpperFlipper_HourlyFaultCount_M1 = GetShort(data, 2);
                this.UpperFlipper_HourlyMixCount_M1 = GetShort(data, 3);
                this.UpperFlipper_HourlyScanNGCount_M1 = GetShort(data, 4);
                this.UpperFlipper_HourlySystemFeedbackCount_M1 = GetShort(data, 5);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_7", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 4546, 2, data => {
                this.UpperFlipper_HourlyStandbyTime_M1 = GetInt(data, 0);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_8", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 4752, 18, data => {
                this.DropModuleA_HourlySystemNGCount_M1 = GetShort(data, 0);
                this.LowerFlipper_HourlyFaultTime_M1 = GetInt(data, 12);
                this.LowerFlipper_HourlyFaultCount_M1 = GetShort(data, 14);
                this.LowerFlipper_HourlyMixCount_M1 = GetShort(data, 15);
                this.LowerFlipper_HourlySystemFeedbackCount_M1 = GetShort(data, 17);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_9", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 5000, 4, data => {
                this.UpperHangFlipper_FixtureCodeTriggerRead_M1 = GetString(data, 0, 4);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_10", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 5070, 4, data => {
                this.LowerFlipper_FixtureCodeTriggerRead_M1 = GetString(data, 0, 4);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_11", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 6000, 54, data => {
                this.DropModuleA_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.DropModuleA_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_12", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 6090, 1, data => {
                this.DropModuleA_TotalCapacity_M1 = GetShort(data, 0);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_13", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 6766, 2, data => {
                this.DropModuleA_HourlyStandbyTime_M1 = GetInt(data, 0);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_14", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 6850, 2, data => {
                this.LowerFlipper_HourlyProductTypeFlag_M1 = GetString(data, 0, 2);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_15", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 6966, 41, data => {
                this.DropModuleA_HourlyFaultTime_M1 = GetInt(data, 0);
                this.LowerFlipper_HourlyScanNGCount_M1 = GetShort(data, 14);
                this.DropModuleA_HourlyFaultCount_M1 = GetShort(data, 32);
                this.DropModuleA_HourlyMaterialLoss_M1 = GetShort(data, 33);
                this.LoadProductRobot_Status_M1 = GetShort(data, 34);
                this.LoadFixtureRobot_Status_M1 = GetShort(data, 35);
                this.UnloadProductRobot_Status_M1 = GetShort(data, 36);
                this.UnloadFixtureRobot_Status_M1 = GetShort(data, 37);
                this.DropModuleA_DeviceStatus_M1 = GetShort(data, 38);
                this.UpperFlipper_DeviceStatus_M1 = GetShort(data, 39);
                this.LowerFlipper_DeviceStatus_M1 = GetShort(data, 40);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_16", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 7100, 39, data => {
                this.UpperFlipper_ProjectNumber_M1 = GetString(data, 0, 4);
                this.UpperHangFlipper_ProjectNumberTriggerRead_M1 = GetString(data, 0, 4);
                this.UpperFlipper_HourlyProjectNumber_M1 = GetString(data, 0, 4);
                this.UpperFlipper_ProductCategory_M1 = GetString(data, 10, 2);
                this.UpperFlipper_AnodeType_M1 = GetString(data, 20, 4);
                this.UpperHangFlipper_AnodeTypeTriggerRead_M1 = GetString(data, 20, 2);
                this.UpperFlipper_ProductColor_M1 = GetString(data, 25, 4);
                this.UpperHangFlipper_ColorTriggerRead_M1 = GetString(data, 25, 2);
                this.UpperFlipper_MaterialCategory_M1 = GetString(data, 30, 4);
                this.UpperHangFlipper_MaterialCategoryTriggerRead_M1 = GetString(data, 30, 3);
                this.UpperFlipper_HourlyAnodeType_M1 = GetString(data, 30, 2);
                this.UpperFlipper_HourlyMaterialCategory_M1 = GetString(data, 30, 2);
                this.UpperFlipper_SandblastingLine_M1 = GetString(data, 35, 4);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_17", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 7160, 2, data => {
                this.UpperFlipper_HourlyProductTypeFlag_M1 = GetString(data, 0, 2);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_18", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 7200, 6, data => {
                this.UpperFlipper_HourlyBatch_M1 = GetString(data, 0, 6);
            }));
            StartTask("DropModuleA_Hang_Flipper_M1_Regs_19", t => BatchMonitorRegisters(t, Global._1DropModuleA_Hang_FlipperPLCModbus, 7400, 39, data => {
                this.DropModuleA_ProjectNumber_M1 = GetString(data, 0, 4);
                this.DropModuleA_HourlyProjectNumber_M1 = GetString(data, 0, 4);
                this.DropModuleA_ProductCategory_M1 = GetString(data, 10, 2);
                this.DropModuleA_AnodeType_M1 = GetString(data, 20, 4);
                this.DropModuleA_ProductColor_M1 = GetString(data, 25, 4);
                this.DropModuleA_MaterialCategory_M1 = GetString(data, 30, 4);
                this.DropModuleA_SandblastingLine_M1 = GetString(data, 35, 4);
            }));
            StartTask("DropModuleB_M1_Coils_0", t => BatchMonitorCoils(t, Global._1DropModuleBPLCModbus, 15292, 4, data => {
                if (0 < data.Length) this.DropModuleB_SensorFault_M1 = data[0];
                if (1 < data.Length) this.DropModuleB_ComponentFault_M1 = data[1];
                if (2 < data.Length) this.DropModuleB_TraceCommError_M1 = data[2];
                if (3 < data.Length) this.DropModuleB_MasterCommError_M1 = data[3];
            }));
            StartTask("DropModuleB_M1_Regs_0", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 4752, 1, data => {
                this.DropModuleB_HourlySystemNGCount_M1 = GetShort(data, 0);
            }));
            StartTask("DropModuleB_M1_Regs_1", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 6090, 1, data => {
                this.DropModuleB_TotalCapacity_M1 = GetShort(data, 0);
            }));
            StartTask("DropModuleB_M1_Regs_2", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 6700, 68, data => {
                this.DropModuleB_HourlyCapacity1_M1 = GetIntArray(data, 0, 12);
                this.DropModuleB_HourlyCapacity2_M1 = GetIntArray(data, 30, 12);
                this.DropModuleB_HourlyStandbyTime_M1 = GetInt(data, 66);
            }));
            StartTask("DropModuleB_M1_Regs_3", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 6966, 2, data => {
                this.DropModuleB_HourlyFaultTime_M1 = GetInt(data, 0);
            }));
            StartTask("DropModuleB_M1_Regs_4", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 6998, 7, data => {
                this.DropModuleB_HourlyFaultCount_M1 = GetShort(data, 0);
                this.DropModuleB_HourlyMaterialLoss_M1 = GetShort(data, 1);
                this.DropModuleB_DeviceStatus_M1 = GetShort(data, 6);
            }));
            StartTask("DropModuleB_M1_Regs_5", t => BatchMonitorRegisters(t, Global._1DropModuleBPLCModbus, 7400, 39, data => {
                this.DropModuleB_ProjectNumber_M1 = GetString(data, 0, 4);
                this.DropModuleB_HourlyProjectNumber_M1 = GetString(data, 0, 4);
                this.DropModuleB_ProductCategory_M1 = GetString(data, 10, 2);
                this.DropModuleB_AnodeType_M1 = GetString(data, 20, 4);
                this.DropModuleB_ProductColor_M1 = GetString(data, 25, 4);
                this.DropModuleB_MaterialCategory_M1 = GetString(data, 30, 4);
                this.DropModuleB_SandblastingLine_M1 = GetString(data, 35, 4);
            }));

            StartTask("UnLoadModuleA_M1_Handshake_T7010", t => RunHandshakeLog(t, 500, Global._1UnLoadModuleAPLCModbus, "7010", "7011",
                () => new UnLoadModuleA_PeriodAbs_500 { ModuleNum = 1 },
                (e, plc) => {
                    e.UnloadModuleA_ProductCodeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("5100", 54)), 0, 54);
                },
                e => Global.repo_UnLoadModuleA_PeriodAbs_500.InsertAsync(e)
            ));
            StartTask("UnLoadModuleA_M1_ChangeLog_0_501", t => RunChangeLog(t, 501, Global._1UnLoadModuleAPLCModbus,
                () => new UnLoadModuleA_PeriodAbs_0_501 { ModuleNum = 1 },
                (e, plc) => {
                    e.UnloadModuleA_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("7400", 4)), 0, 4);
                    e.UnloadModuleA_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("6700", 24), 12);
                    e.UnloadModuleA_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("6730", 24), 12);
                    e.UnloadModuleA_HourlyStandbyTime = ParseInt(plc.ReadRegisters("6766", 2));
                    e.UnloadModuleA_HourlyFaultTime = ParseInt(plc.ReadRegisters("6966", 2));
                    e.UnloadModuleA_HourlyFaultCount = ParseShort(plc.ReadRegisters("6998", 1));
                    e.UnloadModuleA_HourlySystemNGCount = ParseShort(plc.ReadRegisters("4752", 1));
                    e.UnloadModuleA_HourlyMaterialLoss = ParseShort(plc.ReadRegisters("6999", 1));
                },
                e => Global.repo_UnLoadModuleA_PeriodAbs_0_501.InsertAsync(e),
                (a, b) => a.UnloadModuleA_HourlyProjectNumber != b.UnloadModuleA_HourlyProjectNumber || !Enumerable.SequenceEqual(a.UnloadModuleA_HourlyCapacity1 ?? new int[0], b.UnloadModuleA_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.UnloadModuleA_HourlyCapacity2 ?? new int[0], b.UnloadModuleA_HourlyCapacity2 ?? new int[0]) || a.UnloadModuleA_HourlyStandbyTime != b.UnloadModuleA_HourlyStandbyTime || a.UnloadModuleA_HourlyFaultTime != b.UnloadModuleA_HourlyFaultTime || a.UnloadModuleA_HourlyFaultCount != b.UnloadModuleA_HourlyFaultCount || a.UnloadModuleA_HourlySystemNGCount != b.UnloadModuleA_HourlySystemNGCount || a.UnloadModuleA_HourlyMaterialLoss != b.UnloadModuleA_HourlyMaterialLoss
            ));
            StartTask("UnLoadModuleA_M1_ChangeLog_0_5", t => RunChangeLog(t, 500, Global._1UnLoadModuleAPLCModbus,
                () => new UnLoadModuleA_PeriodAbs_0_5 { ModuleNum = 1 },
                (e, plc) => {
                    e.UnloadModuleA_ProductionConversionTriggered = ParseBool(plc.ReadCoils("8688", 1));
                },
                e => Global.repo_UnLoadModuleA_PeriodAbs_0_5.InsertAsync(e),
                (a, b) => a.UnloadModuleA_ProductionConversionTriggered != b.UnloadModuleA_ProductionConversionTriggered
            ));
            StartTask("UnLoadModuleB_M1_Handshake_T7010", t => RunHandshakeLog(t, 500, Global._1UnLoadModuleBPLCModbus, "7010", "7011",
                () => new UnLoadModuleB_PeriodAbs_500 { ModuleNum = 1 },
                (e, plc) => {
                    e.UnloadModuleB_ProductCodeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("5100", 54)), 0, 54);
                },
                e => Global.repo_UnLoadModuleB_PeriodAbs_500.InsertAsync(e)
            ));
            StartTask("UnLoadModuleB_M1_ChangeLog_0_501", t => RunChangeLog(t, 501, Global._1UnLoadModuleBPLCModbus,
                () => new UnLoadModuleB_PeriodAbs_0_501 { ModuleNum = 1 },
                (e, plc) => {
                    e.UnloadModuleB_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("7400", 4)), 0, 4);
                    e.UnloadModuleB_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("6700", 24), 12);
                    e.UnloadModuleB_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("6730", 24), 12);
                    e.UnloadModuleB_HourlyStandbyTime = ParseInt(plc.ReadRegisters("6766", 2));
                    e.UnloadModuleB_HourlyFaultTime = ParseInt(plc.ReadRegisters("6966", 2));
                    e.UnloadModuleB_HourlyFaultCount = ParseShort(plc.ReadRegisters("6998", 1));
                    e.UnloadModuleB_HourlySystemNGCount = ParseShort(plc.ReadRegisters("4752", 1));
                    e.UnloadModuleB_HourlyMaterialLoss = ParseShort(plc.ReadRegisters("6999", 1));
                },
                e => Global.repo_UnLoadModuleB_PeriodAbs_0_501.InsertAsync(e),
                (a, b) => a.UnloadModuleB_HourlyProjectNumber != b.UnloadModuleB_HourlyProjectNumber || !Enumerable.SequenceEqual(a.UnloadModuleB_HourlyCapacity1 ?? new int[0], b.UnloadModuleB_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.UnloadModuleB_HourlyCapacity2 ?? new int[0], b.UnloadModuleB_HourlyCapacity2 ?? new int[0]) || a.UnloadModuleB_HourlyStandbyTime != b.UnloadModuleB_HourlyStandbyTime || a.UnloadModuleB_HourlyFaultTime != b.UnloadModuleB_HourlyFaultTime || a.UnloadModuleB_HourlyFaultCount != b.UnloadModuleB_HourlyFaultCount || a.UnloadModuleB_HourlySystemNGCount != b.UnloadModuleB_HourlySystemNGCount || a.UnloadModuleB_HourlyMaterialLoss != b.UnloadModuleB_HourlyMaterialLoss
            ));
            StartTask("DropModuleA_Hang_Flipper_M1_Handshake_T7010", t => RunHandshakeLog(t, 500, Global._1DropModuleA_Hang_FlipperPLCModbus, "7010", "7011",
                () => new DropModuleA_Hang_Flipper_PeriodAbs_500 { ModuleNum = 1 },
                (e, plc) => {
                    e.UpperHangFlipper_ProductCodeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("3000", 51)), 0, 51);
                    e.UpperHangFlipper_FixtureCodeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("5000", 4)), 0, 4);
                    e.UpperHangFlipper_ProjectNumberTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("7100", 4)), 0, 4);
                    e.UpperHangFlipper_MaterialCategoryTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("7130", 3)), 0, 3);
                    e.UpperHangFlipper_AnodeTypeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("7120", 2)), 0, 2);
                    e.UpperHangFlipper_ColorTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("7125", 2)), 0, 2);
                },
                e => Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_500.InsertAsync(e)
            ));
            StartTask("DropModuleA_Hang_Flipper_M1_Handshake_T7015", t => RunHandshakeLog(t, 499, Global._1DropModuleA_Hang_FlipperPLCModbus, "7015", "7016",
                () => new DropModuleA_Hang_Flipper_PeriodAbs_499 { ModuleNum = 1 },
                (e, plc) => {
                    e.LowerFlipper_FixtureCodeTriggerRead = GetString(ParseRegisters(plc.ReadRegisters("5070", 4)), 0, 4);
                },
                e => Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_499.InsertAsync(e)
            ));
            StartTask("DropModuleA_Hang_Flipper_M1_ChangeLog_0_5", t => RunChangeLog(t, 500, Global._1DropModuleA_Hang_FlipperPLCModbus,
                () => new DropModuleA_Hang_Flipper_PeriodAbs_0_5 { ModuleNum = 1 },
                (e, plc) => {
                    e.DropModuleA_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("7400", 4)), 0, 4);
                    e.DropModuleA_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("6000", 24), 12);
                    e.DropModuleA_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("6030", 24), 12);
                    e.DropModuleA_HourlyStandbyTime = ParseInt(plc.ReadRegisters("6766", 2));
                    e.DropModuleA_HourlyFaultTime = ParseInt(plc.ReadRegisters("6966", 2));
                    e.DropModuleA_HourlyFaultCount = ParseShort(plc.ReadRegisters("6998", 1));
                    e.DropModuleA_HourlySystemNGCount = ParseShort(plc.ReadRegisters("4752", 1));
                    e.DropModuleA_HourlyMaterialLoss = ParseShort(plc.ReadRegisters("6999", 1));
                },
                e => Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_0_5.InsertAsync(e),
                (a, b) => a.DropModuleA_HourlyProjectNumber != b.DropModuleA_HourlyProjectNumber || !Enumerable.SequenceEqual(a.DropModuleA_HourlyCapacity1 ?? new int[0], b.DropModuleA_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.DropModuleA_HourlyCapacity2 ?? new int[0], b.DropModuleA_HourlyCapacity2 ?? new int[0]) || a.DropModuleA_HourlyStandbyTime != b.DropModuleA_HourlyStandbyTime || a.DropModuleA_HourlyFaultTime != b.DropModuleA_HourlyFaultTime || a.DropModuleA_HourlyFaultCount != b.DropModuleA_HourlyFaultCount || a.DropModuleA_HourlySystemNGCount != b.DropModuleA_HourlySystemNGCount || a.DropModuleA_HourlyMaterialLoss != b.DropModuleA_HourlyMaterialLoss
            ));
            StartTask("DropModuleA_Hang_Flipper_M1_ChangeLog_0_501", t => RunChangeLog(t, 501, Global._1DropModuleA_Hang_FlipperPLCModbus,
                () => new DropModuleA_Hang_Flipper_PeriodAbs_0_501 { ModuleNum = 1 },
                (e, plc) => {
                    e.UpperFlipper_HourlyProductTypeFlag = GetString(ParseRegisters(plc.ReadRegisters("7160", 2)), 0, 2);
                    e.UpperFlipper_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("7100", 4)), 0, 4);
                    e.UpperFlipper_HourlyBatch = GetString(ParseRegisters(plc.ReadRegisters("7200", 6)), 0, 6);
                    e.UpperFlipper_HourlyAnodeType = GetString(ParseRegisters(plc.ReadRegisters("7130", 2)), 0, 2);
                    e.UpperFlipper_HourlyMaterialCategory = GetString(ParseRegisters(plc.ReadRegisters("7130", 2)), 0, 2);
                    e.UpperFlipper_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("780", 24), 12);
                    e.UpperFlipper_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("810", 24), 12);
                    e.UpperFlipper_HourlyStandbyTime = ParseInt(plc.ReadRegisters("4546", 2));
                    e.UpperFlipper_HourlyFaultTime = ParseInt(plc.ReadRegisters("4458", 2));
                    e.UpperFlipper_HourlyFaultCount = ParseShort(plc.ReadRegisters("4460", 1));
                    e.UpperFlipper_HourlyMixCount = ParseShort(plc.ReadRegisters("4461", 1));
                    e.UpperFlipper_HourlyScanNGCount = ParseShort(plc.ReadRegisters("4462", 1));
                    e.UpperFlipper_HourlySystemFeedbackCount = ParseShort(plc.ReadRegisters("4463", 1));
                },
                e => Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_0_501.InsertAsync(e),
                (a, b) => a.UpperFlipper_HourlyProductTypeFlag != b.UpperFlipper_HourlyProductTypeFlag || a.UpperFlipper_HourlyProjectNumber != b.UpperFlipper_HourlyProjectNumber || a.UpperFlipper_HourlyBatch != b.UpperFlipper_HourlyBatch || a.UpperFlipper_HourlyAnodeType != b.UpperFlipper_HourlyAnodeType || a.UpperFlipper_HourlyMaterialCategory != b.UpperFlipper_HourlyMaterialCategory || !Enumerable.SequenceEqual(a.UpperFlipper_HourlyCapacity1 ?? new int[0], b.UpperFlipper_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.UpperFlipper_HourlyCapacity2 ?? new int[0], b.UpperFlipper_HourlyCapacity2 ?? new int[0]) || a.UpperFlipper_HourlyStandbyTime != b.UpperFlipper_HourlyStandbyTime || a.UpperFlipper_HourlyFaultTime != b.UpperFlipper_HourlyFaultTime || a.UpperFlipper_HourlyFaultCount != b.UpperFlipper_HourlyFaultCount || a.UpperFlipper_HourlyMixCount != b.UpperFlipper_HourlyMixCount || a.UpperFlipper_HourlyScanNGCount != b.UpperFlipper_HourlyScanNGCount || a.UpperFlipper_HourlySystemFeedbackCount != b.UpperFlipper_HourlySystemFeedbackCount
            ));
            StartTask("DropModuleA_Hang_Flipper_M1_ChangeLog_0_502", t => RunChangeLog(t, 502, Global._1DropModuleA_Hang_FlipperPLCModbus,
                () => new DropModuleA_Hang_Flipper_PeriodAbs_0_502 { ModuleNum = 1 },
                (e, plc) => {
                    e.LowerFlipper_HourlyProductTypeFlag = GetString(ParseRegisters(plc.ReadRegisters("6850", 2)), 0, 2);
                    e.LowerFlipper_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("2830", 4)), 0, 4);
                    e.LowerFlipper_HourlyBatch = GetString(ParseRegisters(plc.ReadRegisters("2820", 6)), 0, 6);
                    e.LowerFlipper_HourlyAnodeType = GetString(ParseRegisters(plc.ReadRegisters("2837", 2)), 0, 2);
                    e.LowerFlipper_HourlyMaterialCategory = GetString(ParseRegisters(plc.ReadRegisters("2843", 2)), 0, 2);
                    e.LowerFlipper_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("530", 24), 12);
                    e.LowerFlipper_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("560", 24), 12);
                    e.LowerFlipper_HourlyCapacityHelper1 = ParseInt(plc.ReadRegisters("4230", 2));
                    e.LowerFlipper_HourlyCapacityHelper2 = ParseInt(plc.ReadRegisters("530", 2));
                    e.LowerFlipper_HourlyStandbyTime = ParseInt(plc.ReadRegisters("4298", 2));
                    e.LowerFlipper_HourlyFaultTime = ParseInt(plc.ReadRegisters("4764", 2));
                    e.LowerFlipper_HourlyFaultCount = ParseShort(plc.ReadRegisters("4766", 1));
                    e.LowerFlipper_HourlyMixCount = ParseShort(plc.ReadRegisters("4767", 1));
                    e.LowerFlipper_HourlyScanNGCount = ParseShort(plc.ReadRegisters("6980", 1));
                    e.LowerFlipper_HourlySystemFeedbackCount = ParseShort(plc.ReadRegisters("4769", 1));
                },
                e => Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_0_502.InsertAsync(e),
                (a, b) => a.LowerFlipper_HourlyProductTypeFlag != b.LowerFlipper_HourlyProductTypeFlag || a.LowerFlipper_HourlyProjectNumber != b.LowerFlipper_HourlyProjectNumber || a.LowerFlipper_HourlyBatch != b.LowerFlipper_HourlyBatch || a.LowerFlipper_HourlyAnodeType != b.LowerFlipper_HourlyAnodeType || a.LowerFlipper_HourlyMaterialCategory != b.LowerFlipper_HourlyMaterialCategory || !Enumerable.SequenceEqual(a.LowerFlipper_HourlyCapacity1 ?? new int[0], b.LowerFlipper_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.LowerFlipper_HourlyCapacity2 ?? new int[0], b.LowerFlipper_HourlyCapacity2 ?? new int[0]) || a.LowerFlipper_HourlyCapacityHelper1 != b.LowerFlipper_HourlyCapacityHelper1 || a.LowerFlipper_HourlyCapacityHelper2 != b.LowerFlipper_HourlyCapacityHelper2 || a.LowerFlipper_HourlyStandbyTime != b.LowerFlipper_HourlyStandbyTime || a.LowerFlipper_HourlyFaultTime != b.LowerFlipper_HourlyFaultTime || a.LowerFlipper_HourlyFaultCount != b.LowerFlipper_HourlyFaultCount || a.LowerFlipper_HourlyMixCount != b.LowerFlipper_HourlyMixCount || a.LowerFlipper_HourlyScanNGCount != b.LowerFlipper_HourlyScanNGCount || a.LowerFlipper_HourlySystemFeedbackCount != b.LowerFlipper_HourlySystemFeedbackCount
            ));
            StartTask("DropModuleB_M1_ChangeLog_0_5", t => RunChangeLog(t, 500, Global._1DropModuleBPLCModbus,
                () => new DropModuleB_PeriodAbs_0_5 { ModuleNum = 1 },
                (e, plc) => {
                    e.DropModuleB_HourlyProjectNumber = GetString(ParseRegisters(plc.ReadRegisters("7400", 4)), 0, 4);
                    e.DropModuleB_HourlyCapacity1 = ParseIntArray(plc.ReadRegisters("6700", 24), 12);
                    e.DropModuleB_HourlyCapacity2 = ParseIntArray(plc.ReadRegisters("6730", 24), 12);
                    e.DropModuleB_HourlyStandbyTime = ParseInt(plc.ReadRegisters("6766", 2));
                    e.DropModuleB_HourlyFaultTime = ParseInt(plc.ReadRegisters("6966", 2));
                    e.DropModuleB_HourlyFaultCount = ParseShort(plc.ReadRegisters("6998", 1));
                    e.DropModuleB_HourlySystemNGCount = ParseShort(plc.ReadRegisters("4752", 1));
                    e.DropModuleB_HourlyMaterialLoss = ParseShort(plc.ReadRegisters("6999", 1));
                },
                e => Global.repo_DropModuleB_PeriodAbs_0_5.InsertAsync(e),
                (a, b) => a.DropModuleB_HourlyProjectNumber != b.DropModuleB_HourlyProjectNumber || !Enumerable.SequenceEqual(a.DropModuleB_HourlyCapacity1 ?? new int[0], b.DropModuleB_HourlyCapacity1 ?? new int[0]) || !Enumerable.SequenceEqual(a.DropModuleB_HourlyCapacity2 ?? new int[0], b.DropModuleB_HourlyCapacity2 ?? new int[0]) || a.DropModuleB_HourlyStandbyTime != b.DropModuleB_HourlyStandbyTime || a.DropModuleB_HourlyFaultTime != b.DropModuleB_HourlyFaultTime || a.DropModuleB_HourlyFaultCount != b.DropModuleB_HourlyFaultCount || a.DropModuleB_HourlySystemNGCount != b.DropModuleB_HourlySystemNGCount || a.DropModuleB_HourlyMaterialLoss != b.DropModuleB_HourlyMaterialLoss
            ));
        }
    }

    public class ArrayToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is System.Collections.IEnumerable enumerable && !(value is string))
            {
                var list = new List<string>();
                foreach (var item in enumerable) list.Add(item?.ToString() ?? "");
                return string.Join(", ", list);
            }
            return value?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}