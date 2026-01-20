using MyModbus;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

namespace BasicRegionNavigation.Services
{
    public interface IModbusService
    {
        // 唯一的统一事件通道
        event Action<string, string, object> OnModuleDataChanged;

        // 【新增】暴露给顶层调用的通用订阅方法
        void SubscribeDynamicGroup(string moduleId, string category, string locationPrefix, string[] fields);

        // 也可以保留基本的产能订阅，或者同样改为通用方法
        void SubscribeCapacity(string moduleId, string category, string tagInfix, int startIndex, int count);

    }

    public class ModbusService : IModbusService
    {
        private readonly DataCollectionEngine _engine;
        private readonly DataBus _bus;
        private readonly List<Device> _devices; // 仅用于内部逻辑，或者也可以移除让外部传入DeviceID

        public event Action<bool> OnError;
        public event Action<string, string, object> OnModuleDataChanged;

        public ModbusService(DataCollectionEngine engine, DataBus bus, List<Device> devices)
        {
            _engine = engine;
            _bus = bus;
            _devices = devices;

            // 构造函数里只做最基础的初始化，不再包含具体的业务字段订阅
            // InitializeSubscriptions(); // 可以移除或只保留通用错误监听

            _bus.OnDataChanged += data =>
            {
                if (!data.IsQualityGood) OnError?.Invoke(true);
            };
        }

        /// <summary>
        /// 【核心方法】由顶层调用者使用，用于注册一组业务字段
        /// </summary>
        /// <param name="moduleId">模组ID</param>
        /// <param name="category">业务分类Key (如 "UpProductInfo")</param>
        /// <param name="locationPrefix">点位前缀 (如 "UpperFlipper")</param>
        /// <param name="fields">字段列表 (由顶层决定!)</param>
        public void SubscribeDynamicGroup(string moduleId, string category, string locationPrefix, string[] fields)
        {
            // 1. 动态生成 Modbus 点位名
            // 格式: {ModuleID}_{Location}_{Field}
            var tags = fields.Select(field => $"{moduleId}_{locationPrefix}_{field}").ToArray();

            // 2. 订阅
            _bus.Subscribe<object>(tags, (values, isGood) =>
            {
                // 确保数据完整
                if (isGood && values != null && values.Length == fields.Length)
                {
                    // 3. 动态创建 ExpandoObject
                    IDictionary<string, object> dynamicObj = new ExpandoObject();

                    for (int i = 0; i < fields.Length; i++)
                    {
                        // 键 = 传入的字段名 (由顶层定义)
                        // 值 = Modbus 返回的值
                        string key = fields[i];
                        object val = values[i]?.ToString() ?? "--";
                        dynamicObj[key] = val;
                    }

                    // 4. 发送数据
                    OnModuleDataChanged?.Invoke(moduleId, category, dynamicObj);
                }
            });
        }

        // 产能订阅逻辑保持不变，因为它是 int[] 数组，不需要动态对象映射
        public void SubscribeCapacity(string moduleId, string category, string tagInfix, int startIndex, int count)
        {
            var tags = Enumerable.Range(startIndex, count)
                .Select(i => $"{moduleId}_{tagInfix}{i:D2}")
                .ToArray();

            _bus.Subscribe<int>(tags, (values, isGood) =>
            {
                if (isGood)
                {
                    OnModuleDataChanged?.Invoke(moduleId, category, values);
                }
            });
        }
    }
}