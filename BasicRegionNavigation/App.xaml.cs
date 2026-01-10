using BasicRegionNavigation.ViewModels;
using BasicRegionNavigation.Views;
using HandyControl.Controls;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.Configuration;
using BasicRegionNavigation.Views;
using BasicRegionNavigation;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Unity;
using SkiaSharp;
using System.Windows;
using System.Windows.Threading;

namespace BasicRegionNavigation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        public App()
        {
            InitializeComponent();              // 一定要有这一行
            // UI 线程未捕获异常
            this.DispatcherUnhandledException += OnDispatcherUnhandledException;

            // 非 UI 线程未捕获异常
            AppDomain.CurrentDomain.UnhandledException += OnCurrentDomainUnhandledException;

            // Task 异常（在 Task.Run/async void 中未观察到的异常）
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ShowException(e.Exception, "UI 线程发生未捕获的异常");
            e.Handled = true;   // 阻止程序崩溃，你也可以设为 false 让程序终止
        }

        private void OnCurrentDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            ShowException(ex, "应用程序域发生未捕获的异常");
            // 注意：这里无法阻止进程终止（取决于 CLR 设置）
        }

        private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            ShowException(e.Exception, "任务调度器发生未观察到的异常");
            e.SetObserved();  // 标记已观察，防止默认行为导致进程终止
        }

        private void ShowException(Exception ex, string title)
        {
            if (ex == null) return;

            // 构造一个详细的错误信息
            var msg =
                $"{title}：\n\n" +
                $"消息：{ex.Message}\n\n" +
                $"堆栈：{ex.StackTrace}";

            // 如果有 InnerException，也可以一并显示
            if (ex.InnerException != null)
            {
                msg += "\n\n内部异常：\n" +
                       $"{ex.InnerException.Message}\n\n{ex.InnerException.StackTrace}";
            }
            Console.WriteLine(msg);
            // 弹窗显示
            Application.Current.Dispatcher.Invoke(() =>
            {
                //MessageBox.Show(
                //    Application.Current.MainWindow,   // 指定主窗口为 owner
                //    msg,
                //    "程序异常",
                //    MessageBoxButton.OK,
                //    MessageBoxImage.Error
                //);
             GrowlHelper.Warning(ex.Message);
            });

        }
        protected override System.Windows.Window CreateShell()
        {
            return Container.Resolve<MainWindow>();


        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<AlarmMonitor>();
            containerRegistry.RegisterForNavigation<Analysis>();
            containerRegistry.RegisterForNavigation<ComMonitor>();
            containerRegistry.RegisterForNavigation<Query>();
            containerRegistry.RegisterForNavigation<Setting>();
            containerRegistry.RegisterForNavigation<UserManage>();
            containerRegistry.RegisterForNavigation<ViewA>();
            containerRegistry.RegisterForNavigation<ViewB>();

            containerRegistry.RegisterForNavigation<Productivity>();
            containerRegistry.RegisterForNavigation<ExceptionData>();
            containerRegistry.RegisterForNavigation<HangerQuery>();
        }

        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            LiveCharts.Configure(config =>
            config.HasGlobalSKTypeface(SKTypeface.FromFamilyName("Microsoft YaHei")));
        }

    }
    public static class GrowlHelper
    {
        private const string Token = "GlobalGrowl";

        public static void Success(string msg, int time = 0) =>
            Application.Current.Dispatcher.Invoke(() =>
            {
                Growl.Success(new HandyControl.Data.GrowlInfo
                {
                    Message = msg,
                    Token = Token,
                    WaitTime = time,                // 默认 0 秒后自动关闭
                                                    //ShowDateTime = true,
                                                    //ShowCloseButton = true
                });
            });

        public static void Error(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Error(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                                //ShowDateTime = true,
                                //ShowCloseButton = true
                            });
                        });
        public static void Info(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Info(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                                //ShowDateTime = true,
                                //ShowCloseButton = true
                            });
                        });
        public static void Warning(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Warning(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                                //ShowDateTime = true,
                                //ShowCloseButton = true
                            });
                        });
    }
}
