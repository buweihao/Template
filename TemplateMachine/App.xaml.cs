using Prism.DryIoc;
using Prism.Ioc;
using System;
using System.Windows;
using TemplateMachine.Services;
using TemplateMachine.Views;

namespace TemplateMachine
{
    public partial class App : PrismApplication
    {
        public App()
        {
            // Debugging startup
            // MessageBox.Show("App Constructor Hit");
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // MessageBox.Show("OnStartup Hit");
        }

        protected override Window CreateShell()
        {
            try
            {
                return Container.Resolve<MainWindow>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Startup Error: {ex.Message}\n\n{ex.InnerException?.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }


        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<IConfigService, JsonConfigService>();
            containerRegistry.RegisterSingleton<IUserService, UserService>();
            containerRegistry.RegisterForNavigation<Views.SystemMonitorView>("SystemMonitorView");
            containerRegistry.RegisterForNavigation<Views.UserManageView>("UserManageView");
            containerRegistry.RegisterForNavigation<Views.EfficiencyMonitorView>("EfficiencyMonitorView");
        }
    }
}
