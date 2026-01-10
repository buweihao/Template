using HslCommunication.ModBus;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Core
{
    public interface IModbusService
    {
        string Name { get; }
        bool Connect();
        Task<bool> ConnectAsync();
        // 同步读保持寄存器
        string ReadRegisters(string address, ushort length);

        // 异步读保持寄存器
        Task<string> ReadRegistersAsync(string address, ushort length);

        string ReadDInt(string address, ushort length);
        Task<string> ReadDIntAsync(string address, ushort length);

        // 同步写保持寄存器（单寄存器）
        bool WriteRegisters(string address, ushort value);

        // 异步写保持寄存器（单寄存器）
        Task<bool> WriteRegistersAsync(string address, ushort value);

        bool WriteString(string address, string asciiText);
        Task<bool> WriteStringAsync(string address, string asciiText);


        // 同步读线圈
        string ReadCoils(string address, ushort count);

        // 异步读线圈
        Task<string> ReadCoilsAsync(string address, ushort count);

        // 同步写单个线圈
        bool WriteCoil(string address, bool value);

        // 异步写单个线圈
        Task<bool> WriteCoilAsync(string address, bool value);

        // 同步读 ASCII 字符串（每寄存器 2 字节）
        string ReadString(string address, ushort length, Encoding? encoding = null);


        // 异步读 ASCII 字符串
        Task<string> ReadStringAsync(string address, ushort length);
        void Close();
        bool IsConnected { get; }
    }

    public enum ModbusType
    {
        Rtu,
        Tcp
    }

    public class ModbusManager
    {
        private void ActivateHslServer()
        {
            // 连接 HSL 服务器
            if (!HslCommunication.Authorization.SetAuthorizationCode("fe49cdb6-b388-4c05-9b66-0e3f1ad3627f"))
            {
                throw new Exception("激活失败");
            }
            //throw new Exception("HSL授权激活成功！");
        }

        public ModbusManager()
        {
            ActivateHslServer();
        }
        private readonly Dictionary<string, IModbusService> _services = new();

        //public void AddRtu(string name, string portName, int baudRate, byte station = 1)
        //{
        //    if (_services.ContainsKey(name)) return;

        //    var service = new ModbusRtuService(name, portName, baudRate, station);
        //    if (service.Connect())
        //        _services[name] = service;
        //    else
        //        throw new Exception($"RTU连接失败: {name}");
        //}

        public void AddTcp(string name, string ip, int port = 502)
        {
            if (ip == "-" || _services.ContainsKey(name)) return;

            var service = new ModbusTcpService(name, ip, port, "7050", 11, 2000);
            _services[name] = service;      // 先登记，保证有后台循环
            _ = service.ConnectAsync();     // 触发一次首连（失败也没关系，心跳会接管）
        }


        public IModbusService? GetService(string name) =>
            _services.TryGetValue(name, out var s) ? s : null;

        public void CloseAll()
        {
            foreach (var s in _services.Values)
                s.Close();
            _services.Clear();
        }
    }
    public class ModbusTcpService : IModbusService
    {
        public string Name { get; private set; }
        public bool IsConnected { get; private set; } = false;

        private readonly ModbusTcpNet _modbus;
        private readonly object _lockObj = new();

        private readonly System.Timers.Timer _heartbeatTimer;
        private readonly string _heartbeatAddress;
        private readonly ushort _heartbeatValue;

        private readonly bool isHeartBeat = false;


        public ModbusTcpNet GetModbus() => _modbus;

        public ModbusTcpService(string name, string ip, int port = 502,
                                string heartbeatAddress = "4000", ushort heartbeatValue = 1, int heartbeatIntervalMs = 3000)
        {
            Name = name;
            _modbus = new ModbusTcpNet(ip, port);
            var dataFormat = Global.GetValue("DataFormat");
            var isStringReverseByteWord = Global.GetValue("isStringReverseByteWord");

            if (dataFormat == "CDAB")
                _modbus.DataFormat = HslCommunication.Core.DataFormat.CDAB;
            if (dataFormat == "DCBA")
                _modbus.DataFormat = HslCommunication.Core.DataFormat.DCBA;
            if (dataFormat == "BADC")
                _modbus.DataFormat = HslCommunication.Core.DataFormat.BADC;
            if (dataFormat == "ABCD")
                _modbus.DataFormat = HslCommunication.Core.DataFormat.ABCD;

            if(isStringReverseByteWord == "1")
                _modbus.ByteTransform.IsStringReverseByteWord = true;
                //_modbus.IsStringReverse = true;



            _heartbeatAddress = heartbeatAddress;
            _heartbeatValue = heartbeatValue;

            _heartbeatTimer = new System.Timers.Timer(heartbeatIntervalMs);

            if (isHeartBeat)
                _heartbeatTimer.Elapsed += HeartbeatCheck;
            _heartbeatTimer.AutoReset = false;

        }

        #region 读写方法（失败即降级并触发快速重连）
        public string ReadRegisters(string address, ushort length)
        {
            lock (_lockObj)
            {
                var result = _modbus.ReadUInt16(address, length);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"ReadUInt16 {address}, len={length} failed: {result.Message}");
                    throw new Exception($"读取地址 {address} 数据失败：{result.Message}");
                }
                return string.Join(",", result.Content);
            }
        }

        public string ReadDInt(string address, ushort length)
        {
            lock (_lockObj)
            {
                var result = _modbus.ReadUInt32(address, length);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"ReadUInt32 {address}, len={length} failed: {result.Message}");
                    throw new Exception($"读取地址 {address} 数据失败：{result.Message}");
                }
                return string.Join(",", result.Content);
            }
        }

        public string ReadCoils(string address, ushort count)
        {
            lock (_lockObj)
            {
                var result = _modbus.ReadCoil(address, count);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"ReadCoil {address}, count={count} failed: {result.Message}");
                    throw new Exception($"读取地址 {address} 数据失败: {result.Message}");
                }
                return string.Join(",", result.Content.Select(b => b ? "true" : "false"));
            }
        }

        public string ReadString(string address, ushort length, Encoding? encoding = null)
        {
            lock (_lockObj)
            {
                var result = _modbus.ReadString(address, length);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"ReadString {address}, len={length} failed: {result.Message}");
                    throw new Exception($"读取地址 {address} 数据失败：{result.Message}");
                }

                // 默认 HSL 返回已按 ASCII 解的字符串；保留你的可选重编码逻辑
                var s = result.Content?.TrimEnd('\0') ?? string.Empty;
                if (encoding != null)
                    return encoding.GetString(Encoding.ASCII.GetBytes(s)).TrimEnd('\0');
                return s;
            }
        }

        public bool WriteRegisters(string address, ushort value)
        {
            lock (_lockObj)
            {
                var result = _modbus.Write(address, value);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"WriteUInt16 {address}={value} failed: {result.Message}");
                    return false;
                }
                return true;
            }
        }

        public bool WriteCoil(string address, bool value)
        {
            lock (_lockObj)
            {
                var result = _modbus.Write(address, value);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"WriteCoil {address}={value} failed: {result.Message}");
                    return false;
                }
                return true;
            }
        }

        public bool WriteString(string address, string asciiText)
        {
            lock (_lockObj)
            {
                if (string.IsNullOrEmpty(asciiText))
                    return false;

                // 1) 转 ASCII
                byte[] asciiBytes = Encoding.ASCII.GetBytes(asciiText);

                // 2) 补齐为偶数字节
                if (asciiBytes.Length % 2 != 0)
                    asciiBytes = asciiBytes.Concat(new byte[] { 0x00 }).ToArray();

                // 3) 两字节合成一个寄存器（大端）
                ushort[] registers = new ushort[asciiBytes.Length / 2];
                for (int i = 0; i < registers.Length; i++)
                    registers[i] = (ushort)((asciiBytes[i * 2] << 8) | asciiBytes[i * 2 + 1]);

                // 4) 写入
                var result = _modbus.Write(address, registers);
                if (!result.IsSuccess)
                {
                    MarkOfflineAndKickHeartbeat($"WriteString {address} len={registers.Length} failed: {result.Message}");
                    return false;
                }
                return true;
            }
        }
        #endregion

        #region  基础方法
        public bool Connect()
        {
            lock (_lockObj)
            {
                var result = _modbus.ConnectServer();
                IsConnected = result.IsSuccess;

                // ★ 关键：无论成功与否都启动心跳，让它接管重连
                if (!_heartbeatTimer.Enabled) _heartbeatTimer.Start();

                return IsConnected;
            }
        }

        public void Close()
        {
            lock (_lockObj)
            {
                _heartbeatTimer.Stop();
                _modbus.ConnectClose();
                IsConnected = false;
            }
        }
        private int _inHeartbeat = 0;
        private int _retryIntervalMs = 2000;                  // 初始 2s
        private const int MaxRetryIntervalMs = 30000;         // 上限 30s
        private const int OnlineIntervalMs = 2000;            // 在线固定 2s
        private const int FastRetryMs = 300;                  // 业务失败快速重试
        private void HeartbeatCheck(object? sender, ElapsedEventArgs e)
        {
            if (Interlocked.Exchange(ref _inHeartbeat, 1) != 0) return;

            try
            {
                lock (_lockObj)
                {
                    if (!IsConnected)
                    {
                        var ok = _modbus.ConnectServer().IsSuccess;
                        IsConnected = ok;
                        _retryIntervalMs = ok ? OnlineIntervalMs : Math.Min(_retryIntervalMs * 2, MaxRetryIntervalMs);
                    }
                    else
                    {
                        var result = _modbus.WriteOneRegister(_heartbeatAddress, _heartbeatValue);
                        if (!result.IsSuccess)
                        {
                            IsConnected = false;
                            try { _modbus.ConnectClose(); } catch { }
                            _retryIntervalMs = FastRetryMs; // 刚掉线，先快速探测
                        }
                        else
                        {
                            _retryIntervalMs = OnlineIntervalMs; // 在线保持固定周期
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Global.MyLogAService.Warn($"Heartbeat exception: {ex.Message}");
                IsConnected = false;
                try { _modbus.ConnectClose(); } catch { }
                _retryIntervalMs = Math.Min(_retryIntervalMs * 2, MaxRetryIntervalMs);
            }
            finally
            {
                Interlocked.Exchange(ref _inHeartbeat, 0);
                _heartbeatTimer.Interval = _retryIntervalMs;
                _heartbeatTimer.Start();
            }
        }
        // ★★★ 统一的降级与快速重连触发 ★★★
        private void MarkOfflineAndKickHeartbeat(string reason)
        {
            //if (isHeartBeat)
            //{
            //    IsConnected = false;
            //    try { _modbus.ConnectClose(); } catch { /* ignore */ }
            //    try
            //    {
            //        _heartbeatTimer.Interval = 300;   // 快速探测
            //        if (!_heartbeatTimer.Enabled) _heartbeatTimer.Start();
            //        else _heartbeatTimer.Start();     // AutoReset=false 时，Start() 也是“重新排期”
            //    }
            //    catch { /* ignore */ }

            //    try { Global.MyLogAService?.Warn($"{Name} offline: {reason}"); } catch { /* ignore */ }
            //}

        }

        #endregion

        #region  各种方法的异步版
        public Task<string> ReadStringAsync(string address, ushort length) =>
            Task.Run(() => ReadString(address, length));
        public Task<bool> WriteCoilAsync(string address, bool value) =>
            Task.Run(() => WriteCoil(address, value));
        public Task<string> ReadCoilsAsync(string address, ushort count) =>
            Task.Run(() => ReadCoils(address, count));
        public Task<bool> WriteStringAsync(string address, string asciiText) =>
            Task.Run(() => WriteString(address, asciiText));
        public Task<bool> WriteRegistersAsync(string address, ushort value) =>
            Task.Run(() => WriteRegisters(address, value));
        public Task<string> ReadDIntAsync(string address, ushort length) =>
            Task.Run(() => ReadDInt(address, length));
        public Task<string> ReadRegistersAsync(string address, ushort length) =>
            Task.Run(() => ReadRegisters(address, length));
        public async Task<bool> ConnectAsync() => await Task.Run(() => Connect());
        #endregion
    }

}
