using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public static class SCADA
    {
        //static int Timeout = 5000;
        //static string TriggerStart = "11";
        //static string TriggerDone = "10";
        //static string ReturnDone = "0";
        //private static CancellationTokenSource cts = new CancellationTokenSource();
        //private static List<Task> loopTasks = new List<Task>();
        //public static int Modules = Global.Modules;

        //public static void SCADAInit()
        //{
        //    // 👇 先取消之前的任务
        //    try
        //    {
        //        if (!cts.IsCancellationRequested)
        //            cts.Cancel();
        //    }
        //    catch { /* 忽略取消异常 */ }

        //    // 👇 可选：清理旧任务（防止累积）
        //    loopTasks.RemoveAll(t => t.IsCompleted);

        //    // 👇 重新创建新的令牌源
        //    cts = new CancellationTokenSource();


        //    _ = RestartLoopTask();

        //    //根据全局变量Modules变化，动态调整采集任务的数量
        //    Task.Run(async () =>
        //    {
        //        while (true)
        //        {
        //            await Task.Delay(1000);

        //            if (Global.Modules != Modules)
        //            {
        //                Modules = Global.Modules;
        //                _ = RestartLoopTask();
        //            }
        //        }
        //    });
        //}


        //public static async Task RestartLoopTask()
        //{
        //    if (cts == null && loopTasks.Count == 0) return;
        //    cts.Cancel();
        //    await Task.WhenAll(loopTasks);
        //    cts?.Dispose();
        //    cts = null;
        //    loopTasks.Clear();

        //    cts = new CancellationTokenSource();
        //    loopTasks = new List<Task>();

        //    //数据采集任务
        //    TimeSpan timeSpan = TimeSpan.FromMilliseconds(double.Parse(Global.GetValue("ReadMissionTimeSpan")));
        //    TimeSpan timeSpanWarning = TimeSpan.FromMilliseconds(double.Parse(Global.GetValue("ReadMissionTimeSpan")) + 2000);
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpLoad1ReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpLoad2ReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpByHangerReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DownByHangerReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpModel1CapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpModel2CapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DownModel1CapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DownModel2CapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpTurnTableCapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DownTurnTableCapacityReadMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, SetTimeMission, timeSpan, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpModel1WarningReadMission, timeSpanWarning, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, UpModel2WarningReadMission, timeSpanWarning, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DnModel1WarningReadMission, timeSpanWarning, cts.Token));
        //    loopTasks.AddRange(StartModuleLoops(Modules, DnModel2WarningReadMission, timeSpanWarning, cts.Token));
        //   // loopTasks.AddRange(StartModuleLoops(Modules, IsConnectMissionAsync, timeSpan, cts.Token));
        //}

        //private static Task[] StartModuleLoops(
        //     int modules,
        //     Func<int, Task> body,
        //     TimeSpan period,
        //     CancellationToken ct)
        //{
        //    return Enumerable.Range(1, modules)
        //        .Select(id => Task.Run(() => RunLoopAsync(id, body, period, ct), ct))
        //        .ToArray();
        //}
        //抽象出一个通用的存储产品数据的方法
        //public static async Task<List<string>> ReadProductData(
        //    int ModelNum,
        //    string ModeFrontName,
        //    string[] AimNames,
        //    ushort[] AimLengths, int Timeout)
        //{
        //    var i = 0;
        //    var resultList = new List<string>();
        //    try
        //    {
        //        if (AimNames.Length != AimLengths.Length)
        //            throw new ArgumentException("AimNames 和 AimLengths 长度不一致");

        //        if (Timeout > 0)
        //        {
        //            // 一、读触发地址，如果没有11，立即返回，等待下次读取
        //            if (Global.ModbusReadRegister(ModelNum, $"{ModeFrontName}_触发") != TriggerStart)
        //            {
        //                return null;
        //            }
        //            // 触发地址读取到11，表示开始读取数据
        //            //Global.TriggerLog.Info($"模组{ModelNum,-5} : {($"{ModeFrontName}_触发"),-36} : 读取: {TriggerStart,-5}");
        //            if (i == 0)
        //            {
        //                await Global.InserTriggerAsync(ModelNum, $"{ModeFrontName}_触发", $"读取: {TriggerStart}");
        //                i++;
        //            }

        //        }

        //        // 二、开始读取多个目标数据,这里要区分读字符串还是DINT
        //        try
        //        {
        //            for (int j = 0; j < AimNames.Length; j++)
        //            {
        //                string data = string.Empty;
        //                if (AimLengths[j] == 0)
        //                    data = Global.ModbusReadDInt(ModelNum, AimNames[j]).ToString();
        //                else if (AimLengths[j] == 1)
        //                {
        //                    data = Global.ModbusReadRegister(ModelNum, AimNames[j]).ToString();
        //                }
        //                else
        //                {
        //                    data = Global.ModbusReadString(ModelNum, AimNames[j], AimLengths[j]);
        //                }
        //                resultList.Add(data);
        //            }
        //            if (i == 1)
        //            {
        //                Global.TriggerLog.Debug($"模组{ModelNum,-5} : {ModeFrontName,-36} 读取数据：{string.Join(", ", resultList)}");
        //                i++;
        //            }
        //            if (Timeout > 0)
        //            {
        //                // 三、返回结果地址写入11
        //                if (!Global.ModbusWriteRegisters(ModelNum, $"{ModeFrontName}_返回结果", 11))
        //                    throw new Exception($"{ModeFrontName}_返回结果写入失败");
        //                //Global.TriggerLog.Info($"模组{ModelNum,-5} : {($"{ModeFrontName}_返回结果"),-36} : 写入: {11,-5}");
        //                if (i == 2)
        //                {
        //                    await Global.InserTriggerAsync(ModelNum, $"{ModeFrontName}_返回结果", $"写入: {TriggerStart}");
        //                    i++;
        //                }

        //                // 四、读取返回结果地址，直到读取到0
        //                var elapsed = 0;
        //                while (Global.ModbusReadRegister(ModelNum, $"{ModeFrontName}_返回结果") != ReturnDone)
        //                {
        //                    if (elapsed >= Timeout)
        //                        throw new TimeoutException($"{ModeFrontName}_返回结果超时");
        //                    await Task.Delay(500);
        //                    elapsed += 500;
        //                }
        //                //Global.TriggerLog.Info($"模组{ModelNum,-5} : {($"{ModeFrontName}_返回结果"),-36} : 读取: {ReturnDone,-5}");
        //                if (i == 3)
        //                {
        //                    await Global.InserTriggerAsync(ModelNum, $"{ModeFrontName}_返回结果", $"读取: {ReturnDone}");
        //                    i++;
        //                }
        //                // 五、读取触发点地址，直到读取到10，PLC交互结束
        //                elapsed = 0;
        //                while (Global.ModbusReadRegister(ModelNum, $"{ModeFrontName}_触发") != TriggerDone)
        //                {
        //                    if (elapsed >= Timeout)
        //                        throw new TimeoutException($"{ModeFrontName}_触发重置超时");

        //                    await Task.Delay(500);
        //                    elapsed += 500;
        //                }
        //                //Global.TriggerLog.Info($"模组{ModelNum,-5} : {($"{ModeFrontName}_触发"),-36} : 读取: {TriggerDone,-5}");
        //                if (i == 4)
        //                {
        //                    await Global.InserTriggerAsync(ModelNum, $"{ModeFrontName}_触发", $"读取: {TriggerDone}");
        //                }
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            //Global.TriggerLog.Error($"{e.Message}");
        //            throw;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        //Global.TriggerLog.Error($"{e.Message}");
        //        throw;
        //    }
        //    return resultList;
        //}

        //    public static List<int> ReadProductData(int ModelNum, string[] AimNames)
        //    {
        //        var resultList = new List<int>();

        //        for (int i = 0; i < AimNames.Length; i++)
        //        {
        //            try
        //            {
        //                int data = int.Parse(Global.ModbusReadDInt(ModelNum, AimNames[i]));
        //                resultList.Add(data);
        //            }
        //            catch (Exception e)
        //            {
        //                //Global.MyLogAService.Error($"{e.Message}");
        //                throw;
        //            }
        //        }
        //        return resultList;
        //    }
        //    private static async Task RunLoopAsync(int ModelNum, Func<int, Task> job, TimeSpan interval, CancellationToken token)
        //    {
        //        try
        //        {
        //            while (!token.IsCancellationRequested)
        //            {
        //                try
        //                {
        //                    await job(ModelNum);
        //                }
        //                catch (Exception e)
        //                {
        //                    Global.MyLogAService.Error($"{e.Message}");//这里处理各种异常，内部的方法都抛出到这里即可
        //                    //throw;//这里如果抛出，将会退出循环任务
        //                }

        //                // ② 让位给线程池，按 interval 再继续 --------
        //                await Task.Delay(interval, token);
        //            }
        //        }
        //        catch (OperationCanceledException)
        //        {
        //        }

        //    }
        //    // 启动 N 个模块任务：moduleId = 1..modules

        //    public static List<int> ReadDeviceWarning(int ModelNum, string[] AimNames)
        //    {
        //        var resultList = new List<int>();

        //        for (int i = 0; i < AimNames.Length; i++)
        //        {
        //            try
        //            {
        //                int data = int.Parse(Global.ModbusReadCoil(ModelNum, AimNames[i]));
        //                resultList.Add(data);
        //            }
        //            catch (Exception e)
        //            {
        //                //Global.MyLogAService.Error($"{e.Message}");
        //                throw;
        //            }
        //        }
        //        return resultList;
        //    }

    }
}
