using BasicRegionNavigation.Helper;
using BasicRegionNavigation.Services;
using BasicRegionNavigation.ViewModels;
using BasicRegionNavigation.Views;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection; // 需要这个包
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.DependencyInjection;
using My.Services; // 后台任务命名空间
using Prism.Ioc;
using Prism.Modularity;
using Prism.DryIoc; // 假设你用的是 Prism.DryIoc
using SkiaSharp;
using System.Windows;

namespace BasicRegionNavigation
{
    public partial class App : PrismApplication
    {
        public App()
        {
            InitializeComponent();
            // 1. 注册全局异常捕获 
            GlobalExceptionHandler.Register();
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // A. 创建 ServiceCollection (为了复用你现有的那些扩展方法)
            var services = new ServiceCollection();

            // B. 使用我们封装好的扩展方法，注册 Modbus、DB、Config 等
            services.AddBusinessServices();

            // C. 将 ServiceCollection 注入到 Prism 的 DryIoc 容器中
            var dryIocContainer = containerRegistry.GetContainer();
            dryIocContainer.Populate(services);

            // D. 注册 Prism 导航视图 (这一块属于 View 层，留在 App.xaml 比较直观，或者也可以移出去)
            RegisterViews(containerRegistry);
        }

        private void RegisterViews(IContainerRegistry containerRegistry)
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

        // =========================================================
        // 【核心】在这里手动启动 BackgroundService
        // =========================================================
        protected override async void OnInitialized()
        {
            base.OnInitialized();

            try
            {
                // 从容器中获取后台服务
                var collectorService = Container.Resolve<HourlyDataCollectionService>();

                // 手动启动它！
                // 传入一个 CancellationToken，如果你希望随 App 关闭而关闭，可以使用 source
                await collectorService.StartAsync(new CancellationTokenSource().Token);

                Console.WriteLine("后台采集服务已启动...");
            }
            catch (Exception ex)
            {
                GrowlHelper.Error($"后台服务启动失败: {ex.Message}");
            }
        }
    }
}