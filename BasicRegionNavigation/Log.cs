using Core;
using MethodDecorator.Fody.Interfaces;
using MyLog;
using Serilog;
using Serilog.Events;
using System.Reflection;

namespace BasicRegionNavigation
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)]
    public class MethodLoggerAttribute : Attribute, IMethodDecorator
    {
        [MethodDecorator]
        public MethodLoggerAttribute()
        {
        }
        private MethodBase _method;
        private object[] _arguments;
        private static readonly SerilogLoggerService _logger = LogHelper.GetAopLogger();
        string argStr;

        public void Init(object instance, MethodBase method, object[] args)
        {
            _method = method;
            _arguments = args;
             argStr = FormatArguments(_arguments);
        }

        public void OnEntry()
        {
            _logger.Debug($"-->> Entering:\t{_method.Name} with arguments: {argStr}");
        }

        public void OnExit()
        {
            _logger.Debug($"<<-- Exiting:\t{_method.Name} with arguments: {argStr}");
        }

        public void OnException(Exception exception)
        {
            _logger.Error($"-!!- Exception:\t{_method.Name} with arguments: {argStr}\tMessage: {exception.Message}");
        }
        public string FormatArguments(object[] args)
        {
            if (args == null || args.Length == 0)
                return "(no arguments)";

            var formatted = new List<string>();
            foreach (var arg in args)
            {
                if (arg == null)
                {
                    formatted.Add("null");
                }
                else if (arg.GetType().IsPrimitive || arg is string)
                {
                    formatted.Add(arg.ToString());
                }
                else
                {
                    var type = arg.GetType();

                    // 安全读取属性
                    var props = type
                        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.CanRead && p.GetIndexParameters().Length == 0) // ✅ 跳过索引器
                        .Select(p =>
                        {
                            try
                            {
                                return $"{p.Name}={p.GetValue(arg)}";
                            }
                            catch
                            {
                                return $"{p.Name}=<error>";
                            }
                        });

                    // 安全读取字段
                    var fields = type
                        .GetFields(BindingFlags.Public | BindingFlags.Instance)
                        .Select(f =>
                        {
                            try
                            {
                                return $"{f.Name}={f.GetValue(arg)}";
                            }
                            catch
                            {
                                return $"{f.Name}=<error>";
                            }
                        });

                    formatted.Add($"{type.Name}{{{string.Join(", ", props.Concat(fields))}}}");
                }
            }

            return string.Join("; ", formatted);
        }

    }

}
