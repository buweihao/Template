using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using System.Collections.ObjectModel;
using TemplateMachine.Controls;

namespace TemplateMachine.ViewModels
{
    public partial class SystemMonitorViewModel : ObservableObject
    {
        public SystemMonitorViewModel()
        {
            // Initialize dummy data for UI testing
            CurrentModule = new ModuleViewModel();
            DashboardViewModel = new DashboardViewModel();
            
             // Initialize names
            Model1Name = "模组1";
            Model2Name = "模组2";
            Model3Name = "模组3";
            Model4Name = "模组4";
            Model5Name = "模组5";
            Model6Name = "模组6";
            Model7Name = "模组7";
            Model8Name = "模组8";
            Model9Name = "模组9";
            Model10Name = "模组10";
            Model11Name = "模组11";
            Model12Name = "模组12";
        }

        [ObservableProperty] private string _model1Name;
        [ObservableProperty] private string _model2Name;
        [ObservableProperty] private string _model3Name;
        [ObservableProperty] private string _model4Name;
        [ObservableProperty] private string _model5Name;
        [ObservableProperty] private string _model6Name;
        [ObservableProperty] private string _model7Name;
        [ObservableProperty] private string _model8Name;
        [ObservableProperty] private string _model9Name;
        [ObservableProperty] private string _model10Name;
        [ObservableProperty] private string _model11Name;
        [ObservableProperty] private string _model12Name;


        [ObservableProperty] private ModuleViewModel _currentModule;
        [ObservableProperty] private DashboardViewModel _dashboardViewModel;

        [RelayCommand]
        private void NavigateModule(string moduleId)
        {
            // Logic to switch module view or data
            System.Console.WriteLine($"Switched to Module {moduleId}");
        }
        
        [RelayCommand]
         private void ShowText(object parameter)
        {
             System.Console.WriteLine($"Right clicked module {parameter}");
        }
    }

    public partial class ModuleViewModel : ObservableObject
    {
        public ModuleViewModel()
        {
            UpProductInfo = new ObservableCollection<ProductInfoItem>
            {
                new ProductInfoItem { Label = "产品型号:", Value = "N/A" },
                new ProductInfoItem { Label = "批次号:", Value = "BATCH-001" }
            };

            DownProductInfo = new ObservableCollection<ProductInfoItem>
            {
                new ProductInfoItem { Label = "下线数量:", Value = "100" },
                 new ProductInfoItem { Label = "良率:", Value = "98%" }
            };
            CurrentWarningInfo = new WarningInfo();
        }

        [ObservableProperty] private ObservableCollection<ProductInfoItem> _upProductInfo;
        [ObservableProperty] private ObservableCollection<ProductInfoItem> _downProductInfo;
        [ObservableProperty] private WarningInfo _currentWarningInfo;
    }

    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty] private IEnumerable<ISeries> _upperTotalSeries;
        [ObservableProperty] private IEnumerable<ISeries> _lowerTotalSeries;
        [ObservableProperty] private IList<string> _currentLabels;
        [ObservableProperty] private IList<int> _currentUpperData;
        [ObservableProperty] private IList<int> _currentLowerData;
    }

    public partial class WarningInfo : ObservableObject
    {
         [ObservableProperty] private ObservableCollection<AlarmItem> _alarmList;
         public WarningInfo()
         {
             AlarmList = new ObservableCollection<AlarmItem>();
         }
    }

    public class AlarmItem
    {
        public int Index { get; set; }
        public string TimeFormatted { get; set; }
        public string Device { get; set; }
        public string Description { get; set; }
    }
}
