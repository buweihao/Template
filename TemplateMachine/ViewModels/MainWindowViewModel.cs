using TemplateMachine.Helper;
using Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using Prism.Commands;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using TemplateMachine.Services;
using Window = System.Windows.Window;

namespace TemplateMachine.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly IRegionManager _regionManager;
        private readonly IConfigService _configService;
        private readonly IUserService _userService;
        private readonly DispatcherTimer _timer = new DispatcherTimer();


        // ========================== 属性区域 ==========================

        [ObservableProperty]
        private string _loadingText;

        [ObservableProperty]
        private string _title_ch;

        [ObservableProperty]
        private string _title_en;

        [ObservableProperty]
        private Visibility _isLoading = Visibility.Collapsed;

        [ObservableProperty]
        private string _currentView;

        [ObservableProperty]
        private string _title = "Template Machine";

        [ObservableProperty]
        private Visibility _loginedSign = Visibility.Collapsed;

        [ObservableProperty]
        private Visibility _loginingSign = Visibility.Visible;

        [ObservableProperty]
        private string _currentTime;

        [ObservableProperty]
        private string _bindingRole;

        [ObservableProperty]
        private string _loginUserName = "Admin";

        [ObservableProperty]
        private string _loginPassword = "Admin";


        // ========================== 构造函数 ==========================

        public MainWindowViewModel(IConfigService configService, IUserService userService, IRegionManager regionManager)
        {
            _regionManager = regionManager;
            _configService = configService;
            _userService = userService;

            BindingRole = _userService.CurrentUserRole.ToString();

            NavigateCommand = new DelegateCommand<string>(NavigateProxy);

            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) =>
            {
                CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            };
            _timer.Start();

            var loadingManager = new LoadingManager(this);
            
            // Use ConfigService
            // Ensure ConfigService can handle missing keys gracefully
            Title_ch = _configService.GetConfigValue("Title_ch");
            Title_en = _configService.GetConfigValue("Title_en");
        }

        // ========================== 命令区域 ==========================

        public DelegateCommand<string> NavigateCommand { get; private set; }

        [RelayCommand]
        private async Task AddModule()
        {
            if (int.TryParse(_configService.GetConfigValue("Modules"), out int count))
            {
                if (count >= 12)
                {
                    GrowlHelper.Warning($"添加失败,已达最大值");
                    return;
                }

                if (_configService.SetConfig("Modules", (count + 1).ToString()))
                    GrowlHelper.Success($"添加成功，当前模组数:{count + 1}");

                _configService.Reload();
            }
        }

        [RelayCommand]
        private async Task MinusModule()
        {
            if (int.TryParse(_configService.GetConfigValue("Modules"), out int count))
            {
                if (count <= 0)
                {
                    GrowlHelper.Warning($"减少失败，已达最小值");
                    return;
                }
                if (_configService.SetConfig("Modules", (count - 1).ToString()))
                    GrowlHelper.Success($"减少成功，当前模组数:{count - 1}");

                _configService.Reload();
            }
        }

        [RelayCommand]
        private void Login(object parameter)
        {
            string password = "";
            if (parameter is HandyControl.Controls.PasswordBox pb)
            {
                password = pb.Password;
            }
            // Fallback just in case standard PasswordBox is used
            else if (parameter is System.Windows.Controls.PasswordBox stdPb)
            {
                password = stdPb.Password;
            }

            // Simple mock login
            if (LoginUserName == "Admin" && password == "Admin")
            {
                _userService.CurrentUserName = LoginUserName;
                
                // Assuming Admin Role for mock login
                _userService.CurrentUserRole = Role.Admin;
                BindingRole = Role.Admin.ToString();

                LoginingSign = Visibility.Collapsed;
                LoginedSign = Visibility.Visible;
                
                GrowlHelper.Success("登录成功");
            }
            else
            {
                GrowlHelper.Error("用户名或密码错误");
            }
        }

        [RelayCommand]
        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        [RelayCommand]
        private void MinimizeWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.WindowState = WindowState.Minimized;
            }
        }



        // ========================== 逻辑方法 ==========================

        public void NavigateProxy(string navigatePath)
        {
            Navigate(navigatePath);
        }

        public void Navigate(string navigatePath)
        {
            if (navigatePath == CurrentView)
                return;

            CurrentView = navigatePath;

            if (navigatePath != null)
                _regionManager.RequestNavigate("ContentRegion", navigatePath);
        }

    }

    public class LoadingManager : ILoadingManager
    {
        private readonly MainWindowViewModel _vm;

        public LoadingManager(MainWindowViewModel vm)
        {
            _vm = vm;
        }

        public void StartLoading(string mes = "")
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (!string.IsNullOrEmpty(mes))
                    _vm.LoadingText = mes;
                else
                    _vm.LoadingText = "加载中...";

                _vm.IsLoading = Visibility.Visible;
            });
        }

        public void StopLoading()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _vm.IsLoading = Visibility.Collapsed;
            });
        }
    }
}
