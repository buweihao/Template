using BasicRegionNavigation.Controls;
using CommunityToolkit.Mvvm.ComponentModel; // 核心引用
using CommunityToolkit.Mvvm.Input;        // 核心引用
using Core;
using HandyControl.Controls;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MyConfig.Controls;
using MyDatabase;
using Prism.Events; // 假设 IEventAggregator 来自 Prism
using SkiaSharp;
using SqlSugar;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Expression = System.Linq.Expressions.Expression;
using Timer = System.Timers.Timer;

namespace BasicRegionNavigation.ViewModels
{
    // 修改 1: partial + ObservableObject
    public partial class ViewAViewModel : ObservableObject
    {
        // 跨线程事件聚合器
        private readonly IEventAggregator _ea;
        // 模组缓存
        private readonly ConcurrentDictionary<int, ModuleModel> _cache = new ConcurrentDictionary<int, ModuleModel>();
        // 取消令牌源
        private CancellationTokenSource cts = new CancellationTokenSource();

        // ========================== 属性区域 ==========================




        [ObservableProperty]
        private string _moduleNum = "0";

        [ObservableProperty]
        private DashboardViewModel _dashboardViewModel = new DashboardViewModel();

        [ObservableProperty]
        private ObservableCollection<ISeries> _revenueSeries;

        [ObservableProperty]
        private int[] _myIntDataArray = new int[] { 10, 50, 25, 60, 90 };

        [ObservableProperty]
        private ModuleModel _currentModule = new ModuleModel();

        // 模组名称属性组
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

        // ========================== 构造函数 ==========================

        public ViewAViewModel(IEventAggregator ea)
        {
            // 初始化模组名称
            ModelNameInit();

            // 默认先放3个模组
            _cache.GetOrAdd(3, i => GetModule(i));
            _cache.GetOrAdd(2, i => GetModule(i));
            CurrentModule = _cache.GetOrAdd(1, i => GetModule(i));

            _ea = ea;
            // 订阅设置界面的事件
            ea.GetEvent<MyDataUpdatedSettingEvent>().Subscribe(OnMyDataUpdated, ThreadOption.UIThread);

            // 执行初始导航
            NavigateModule("1");

            MyConfigCommand.Confirmed += () =>
            {
                Global.ReInit();
                ModelNameInit();
                GrowlHelper.Success("修改成功，已重新连接");
            };
        }

        public void ModelNameInit()
        {
            Model1Name = "模组1" + Global.GetValue("1_备注");
            Model2Name = "模组2" + Global.GetValue("2_备注");
            Model3Name = "模组3" + Global.GetValue("3_备注");
            Model4Name = "模组4" + Global.GetValue("4_备注");
            Model5Name = "模组5" + Global.GetValue("5_备注");
            Model6Name = "模组6" + Global.GetValue("6_备注");
            Model7Name = "模组7" + Global.GetValue("6_备注");
            Model8Name = "模组8" + Global.GetValue("6_备注");
            Model9Name = "模组9" + Global.GetValue("6_备注");
            Model10Name = "模组10" + Global.GetValue("6_备注");
            Model11Name = "模组11" + Global.GetValue("6_备注");
            Model12Name = "模组12" + Global.GetValue("6_备注");
        }

        private void OnMyDataUpdated(Core.TableRowViewModel value)
        {
            // 你的逻辑代码...
            // var model = _cache.GetOrAdd(value.ModuleNum, i => GetModule(i));
            // ...
        }

        public void NotifyChanges(IEnumerable<AlarmInfo> newValue)
        {
            _ea.GetEvent<MyDataUpdatedEvent>().Publish(newValue);
        }

        public static string[] WarningName = new string[] { /* 省略长列表，保持原样 */ "上料模组1_传感器故障", "..." };

        // ========================== 命令 ==========================

        [RelayCommand]
        private async Task NavigateModule(string param)
        {
            // 保留原有逻辑结构
            // if (param != null && Global.GetValue("isViewAReadMission") == "1")
            // {
            //    ModuleNum = param;
            //    var model = _cache.GetOrAdd(int.Parse(ModuleNum), i => GetModule(i));
            //    CurrentModule = model;
            //    cts.Cancel();
            //    cts = new CancellationTokenSource();
            //    var loopTasks = new[] { ... };
            // }
            await Task.CompletedTask; // 占位
        }

        [RelayCommand]
        private void ShowText(string param)
        {
            MyConfigCommand.configHelper = Global._config;
            MyConfigCommand.ShowText(param);
        }

        // ========================== 工具方法 ==========================

        private async Task RunLoopAsync(int ModelNum, Func<int, Task> job, TimeSpan interval, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await job(ModelNum);
                    }
                    catch (Exception ex)
                    {
                        Global.MyLogAService.Error($"任务执行失败: {ex.Message}");
                    }
                    await Task.Delay(interval, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        private Brush GetBrushByStatus(string value)
        {
            return value switch
            {
                "3" => Brushes.Gray,
                "2" => Brushes.Red,
                "1" => Brushes.Lime,
                "0" => Brushes.Red,
                _ => Brushes.Aqua
            };
        }

        public void UpdateXLabelsByTime()
        {
            if (CurrentModule.CurrentColumnInfo.XAxes == null || CurrentModule.CurrentColumnInfo.XAxes.Length == 0)
                return;

            string[] labels;
            var currentClassTime = Global.GetCurrentClassTime();
            if (currentClassTime.Status == ClassStatus.白班)
                labels = new[] { "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19" };
            else
                labels = new[] { "20", "21", "22", "23", "0", "1", "2", "3", "4", "5", "6", "7" };

            CurrentModule.CurrentColumnInfo.XAxes[0].Labels = labels;
        }

        public void UpdateAlarmList(IEnumerable<AlarmInfo> newAlarms)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                CurrentModule.CurrentWarningInfo.AlarmList.Clear();
                foreach (var alarm in newAlarms)
                {
                    CurrentModule.CurrentWarningInfo.AlarmList.Add(alarm);
                }
            });
        }

        public ModuleModel GetModule(int id)
        {
            return new ModuleModel { Num = id.ToString() };
        }
    }

    // ========================== Models ==========================

    // 修改: 继承 ObservableObject
    public partial class ModuleModel : ObservableObject
    {
        [ObservableProperty]
        private string _num = "0";

        [ObservableProperty]
        private CurrentStatus _currentStatus = new CurrentStatus();

        [ObservableProperty]
        private CurrentProductInfo _currentProductInfo = new CurrentProductInfo();

        [ObservableProperty]
        private CurrentPieInfo _currentPieInfo = new CurrentPieInfo();

        [ObservableProperty]
        private CurrentColumnInfo _currentColumnInfo = new CurrentColumnInfo();

        [ObservableProperty]
        private CurrentWarningInfo _currentWarningInfo = new CurrentWarningInfo();
    }
    // 修改: 继承 ObservableObject
    public partial class DashboardViewModel : ObservableObject
    {
        private Timer _timer;

        private readonly string[] _dayLabels = { "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19" };
        private readonly string[] _nightLabels = { "20", "21", "22", "23", "0", "1", "2", "3", "4", "5", "6", "7" };

        // 现有的演示数据
        public IEnumerable<ISeries> MyChartData { get; set; }

        // ==========================================
        // 1. 新增的两个属性：上挂总产量 & 下挂总产量
        // 使用 ObservableCollection 以便 LiveCharts 能更好监听变化（虽然 IEnumerable 也可以）
        // ==========================================
        public ObservableCollection<ISeries> UpperTotalSeries { get; set; }
        public ObservableCollection<ISeries> LowerTotalSeries { get; set; }


        // 计算属性：当前时间轴标签
        public IList<string> CurrentLabels
        {
            get
            {
                var hour = DateTime.Now.Hour;
                return (hour >= 8 && hour < 20) ? _dayLabels : _nightLabels;
            }
        }

        // 计算属性：当前上挂每小时数据
        public int[] CurrentUpperData
        {
            get
            {
                var hour = DateTime.Now.Hour;
                int[] source = (hour >= 8 && hour < 20) ? PLCPointProperty.Instance.CurrentUpperFlipper_HourlyCapacity1 : PLCPointProperty.Instance.CurrentUpperFlipper_HourlyCapacity2;
                return source?.ToArray() ?? new int[12];
            }
        }

        // 计算属性：当前下挂每小时数据
        public int[] CurrentLowerData
        {
            get
            {
                var hour = DateTime.Now.Hour;
                int[] source = (hour >= 8 && hour < 20) ? PLCPointProperty.Instance.CurrentLowerFlipper_HourlyCapacity1 : PLCPointProperty.Instance.CurrentLowerFlipper_HourlyCapacity2;
                return source?.ToArray() ?? new int[12];
            }
        }

        public DashboardViewModel()
        {
            // 初始化 MyChartData (你原有的饼图代码)
            MyChartData = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 2 }, Name = "Chrome", Fill = new SolidColorPaint(SKColors.CornflowerBlue) },
                new PieSeries<double> { Values = new double[] { 4 }, Name = "Firefox", InnerRadius = 50 },
                new PieSeries<double> { Values = new double[] { 1 }, Name = "Safari", Pushout = 10 },
                new PieSeries<double> { Values = new double[] { 3 }, Name = "Edge" }
            };

            // ==========================================
            // 2. 初始化新增的 Series
            // 我们这里使用 ColumnSeries<int>，如果你想要饼图显示，可以换成 PieSeries<int>
            // ==========================================

            // 初始化上挂 Series
            UpperTotalSeries = new ObservableCollection<ISeries>
            {
                new PieSeries<int>
                {
        Values = new int[] { 1 },
        Name = "Loading...",
        Fill = new SolidColorPaint(SKColors.Orange),

        DataLabelsPaint = new SolidColorPaint(SKColors.White),
        DataLabelsSize = 20,
        DataLabelsPosition = PolarLabelsPosition.Middle,

        // --- 修改这里 ---
        DataLabelsFormatter = point =>
        {
            var name = point.Context.Series.Name;
            var dash = name.IndexOf('-');
            var cleanName = dash >= 0 ? name.Substring(0, dash) : name;
            
            // 修改处：使用 point.Model (因为你是 PieSeries<int>，Model 就是那个 int 值)
            // 或者使用 point.Coordinate.PrimaryValue
            var val = point.Model;

            return $"{cleanName}: {val}";
        },
            }
        };

            // 初始化下挂 Series
            LowerTotalSeries = new ObservableCollection<ISeries>
            {
                new PieSeries<int>
                {
        Values = new int[] { 1 },
        Name = "Loading...",
        Fill = new SolidColorPaint(SKColors.Orange),

        DataLabelsPaint = new SolidColorPaint(SKColors.White),
        DataLabelsSize = 20,
        DataLabelsPosition = PolarLabelsPosition.Middle,

        // --- 修改这里 ---
        DataLabelsFormatter = point =>
        {
            var name = point.Context.Series.Name;
            var dash = name.IndexOf('-');
            var cleanName = dash >= 0 ? name.Substring(0, dash) : name;
            
            // 修改处：使用 point.Model (因为你是 PieSeries<int>，Model 就是那个 int 值)
            // 或者使用 point.Coordinate.PrimaryValue
            var val = point.Model;

            return $"{cleanName}: {val}";
        },
            }
        };

            _timer = new Timer(1000);
            _timer.Elapsed += (s, e) =>
            {
                // 触发原有属性通知
                OnPropertyChanged(nameof(CurrentUpperData));
                OnPropertyChanged(nameof(CurrentLowerData));
                OnPropertyChanged(nameof(CurrentLabels));

                // ==========================================
                // 3. 在 Timer 中动态更新 Series 的值和名称
                // ==========================================
                _ = Task.Run(() =>
                {
                    UpdateTotalSeriesData(Global.Modules);
                });
            };
            _timer.Start();
        }


        private async void UpdateTotalSeriesData(int moduleNum)
        {
            try
            {
                // ==========================================
                // 1. 计算当班时间范围 (逻辑保持不变)
                // ==========================================
                DateTime now = DateTime.Now;
                DateTime start, end;
                bool isDayShift = false;

                // 逻辑：白班 8:00-20:00，夜班 20:00-次日8:00
                if (now.Hour >= 8 && now.Hour < 20)
                {
                    start = now.Date.AddHours(8);
                    end = now.Date.AddHours(20);
                    isDayShift = true;
                }
                else
                {
                    if (now.Hour >= 20)
                    {
                        start = now.Date.AddHours(20);
                        end = now.Date.AddDays(1).AddHours(8);
                    }
                    else
                    {
                        start = now.Date.AddDays(-1).AddHours(20);
                        end = now.Date.AddHours(8);
                    }
                    isDayShift = false;
                }

                // ==========================================
                // 2. 异步并行获取数据 (逻辑变更：单源直接读取)
                // ==========================================

                // --- 2.1 上挂 (Upper) ---
                // 数据源：repo_DropModuleA_Hang_Flipper_PeriodAbs_0_501
                var tUpper = GetAndProcessSource(
                    Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_0_501,
                    start, end, moduleNum, isDayShift,
                    // 字段映射：UpperFlipper 系列
                    e => e.UpperFlipper_HourlyProjectNumber,
                    e => isDayShift ? e.UpperFlipper_HourlyCapacity1 : e.UpperFlipper_HourlyCapacity2
                );

                // --- 2.2 下挂 (Lower) ---
                // 数据源：repo_DropModuleA_Hang_Flipper_PeriodAbs_0_502
                var tLower = GetAndProcessSource(
                    Global.repo_DropModuleA_Hang_Flipper_PeriodAbs_0_502,
                    start, end, moduleNum, isDayShift,
                    // 字段映射：LowerFlipper 系列
                    e => e.LowerFlipper_HourlyProjectNumber,
                    e => isDayShift ? e.LowerFlipper_HourlyCapacity1 : e.LowerFlipper_HourlyCapacity2
                );

                // 等待两个数据库查询任务完成
                await Task.WhenAll(tUpper, tLower);

                // ==========================================
                // 3. 更新 UI (不再需要 Merge 步骤，直接使用结果)
                // ==========================================
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // tUpper.Result 已经是处理好的 Dictionary<string, int> 或类似结构
                    UpdateSeriesCollection(UpperTotalSeries, tUpper.Result);

                    // tLower.Result 同理
                    UpdateSeriesCollection(LowerTotalSeries, tLower.Result);
                });
            }
            catch (Exception ex)
            {
                // 建议保留日志记录
                Console.WriteLine($"Chart Update Error: {ex.Message}");
            }
        }
        /// <summary>
        /// 动态构建 x => x.ModuleNum == moduleNum 的表达式树
        /// </summary>
        private Expression<Func<T, bool>> BuildModuleNumPredicate<T>(int moduleNum)
        {
            // 定义参数 x
            var parameter = Expression.Parameter(typeof(T), "x");

            // 获取属性 x.ModuleNum
            // 注意：这里的字符串 "ModuleNum" 必须和你实体类里的属性名完全一致，区分大小写
            var property = Expression.Property(parameter, "ModuleNum");

            // 定义常量值 moduleNum
            var constant = Expression.Constant(moduleNum);

            // 定义相等比较 x.ModuleNum == moduleNum
            var body = Expression.Equal(property, constant);

            // 生成 lambda
            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }
        private async Task<List<(string Name, int Value)>> GetAndProcessSource<T>(
            IRepository<T> repo,
            DateTime start,
            DateTime end,
            int moduleNum,
            bool isDayShift,
            Func<T, string> projectSelector,
            Func<T, int[]> capacitySelector) where T : class, new()
        {
            // 1. 动态构建过滤条件表达式
            // 这行代码等效于生成了： x => x.ModuleNum == moduleNum
            var predicate = BuildModuleNumPredicate<T>(moduleNum);

            // 2. 传入生成的 predicate
            var rawList = await repo.GetTimeRangeListAsync(
                start, end,
                predicate, // <--- 修改了这里，传入构建好的表达式
                limit: 2000,
                orderByDesc: true
            );

            if (rawList == null || !rawList.Any())
                return new List<(string Name, int Value)>();

            // ... 后面的逻辑保持不变 ...
            var processed = rawList
                .GroupBy(x => projectSelector(x) ?? "Unknown")
                .Select(g =>
                {
                    var entity = g.First();
                    var arr = capacitySelector(entity);
                    int sum = (arr != null) ? arr.Sum() : 0;
                    return (Name: g.Key, Value: sum);
                })
                .ToList();

            return processed;
        }
        /// <summary>
        /// 合并两台机器的数据 (List A + List B -> Group By Name -> Sum)
        /// </summary>
        private List<(string Name, int Value)> MergeMachineData(
            List<(string Name, int Value)> listA,
            List<(string Name, int Value)> listB)
        {
            // 将两个列表连接起来，然后再次按名字分组求和
            return listA.Concat(listB)
                .GroupBy(x => x.Name)
                .Select(g => (Name: g.Key, Value: g.Sum(x => x.Value)))
                .ToList();
        }

        /// <summary>
        /// 智能 UI 更新 (Add/Remove/Update)
        /// </summary>
        private void UpdateSeriesCollection(ObservableCollection<ISeries> currentSeries, List<(string Name, int Value)> newData)
        {
            // 1. Remove: 图表有，但新数据没有
            var toRemove = currentSeries
                .Where(s => s is PieSeries<int> && !newData.Any(d => d.Name == s.Name))
                .ToList();

            foreach (var item in toRemove) currentSeries.Remove(item);

            // 2. Add or Update
            foreach (var data in newData)
            {
                var existing = currentSeries.FirstOrDefault(s => s.Name == data.Name) as PieSeries<int>;

                if (existing != null)
                {
                    // Update: 仅当数值变化时更新
                    if (existing.Values is not int[] vals || vals.Length == 0 || vals[0] != data.Value)
                    {
                        existing.Values = new int[] { data.Value };
                    }
                }
                else
                {
                    // Add: 新增 Series
                    currentSeries.Add(new PieSeries<int>
                    {
                        Values = new int[] { data.Value },
                        Name = data.Name,
                        InnerRadius = 50,
                        DataLabelsPaint = new SolidColorPaint(SKColors.White),
                        DataLabelsSize = 20,
                        DataLabelsPosition = PolarLabelsPosition.Middle,
                        DataLabelsFormatter = point =>
                        {
                            // 格式化: 截取横杠前名字 + 数值
                            var n = point.Context.Series.Name;
                            var dash = n.IndexOf('-');
                            var cleanName = dash >= 0 ? n.Substring(0, dash) : n;
                            return $"{cleanName}: {point.Model}";
                        }
                    });
                }
            }
        }
        /// <summary>
        /// 通用数据处理逻辑：分组 -> 取最新 -> 解析 -> 求和
        /// </summary>
        private List<(string Name, int Value)> ProcessDataToChartModel<T>(
                List<T> rawData,
                bool isDayShift,
                Func<T, string> projectNumberSelector,
                Func<T, string> capacityStringSelector)
        {
            if (rawData == null || !rawData.Any())
                return new List<(string Name, int Value)>();

            // 1. 分组并取每组时间最新的 (GetTimeRangeListAsync 已经按时间倒序，所以 First 就是最新的)
            // 假设 UnloadModuleA_HourlyProjectNumber 不为空，如果为空归类为 "Unknown"
            var groups = rawData
                .GroupBy(x => projectNumberSelector(x) ?? "Unknown")
                .Select(g => g.First())
                .ToList();

            var result = new List<(string Name, int Value)>();

            foreach (var item in groups)
            {
                string name = projectNumberSelector(item) ?? "Unknown";
                string jsonArrayStr = capacityStringSelector(item);
                int total = 0;

                // 2. 解析 JSON 数组并求和
                if (!string.IsNullOrEmpty(jsonArrayStr))
                {
                    try
                    {
                        // 解析字符串 "[11,20,3...]"
                        var arr = JsonSerializer.Deserialize<int[]>(jsonArrayStr);
                        if (arr != null)
                        {
                            total = arr.Sum();
                        }
                    }
                    catch
                    {
                        // 解析失败视为 0，防止崩溃
                        total = 0;
                    }
                }

                result.Add((name, total));
            }

            return result;
        }

    }
    public partial class CurrentStatus : ObservableObject
    {
        // 默认颜色提取
        private static readonly Brush DefaultColor = new SolidColorBrush(Color.FromArgb(255, 0, 235, 246));

        [ObservableProperty] private Brush _feedLift1Status = DefaultColor;
        [ObservableProperty] private Brush _feedLift2Status = DefaultColor;
        [ObservableProperty] private Brush _hangOkSensor = DefaultColor;
        [ObservableProperty] private Brush _dropNgSensor = DefaultColor;
        [ObservableProperty] private Brush _dropOkSensor = DefaultColor;
        [ObservableProperty] private Brush _downloadLift1Status = DefaultColor;
        [ObservableProperty] private Brush _downloadLift2Status = DefaultColor;
        [ObservableProperty] private Brush _loadProductArmStatus = DefaultColor;
        [ObservableProperty] private Brush _loadHangStatus = DefaultColor;
        [ObservableProperty] private Brush _dropProductArmStatus = DefaultColor;
        [ObservableProperty] private Brush _dropHangStatus = DefaultColor;
        [ObservableProperty] private Brush _unLoadModule1Status = DefaultColor;
        [ObservableProperty] private Brush _unLoadModule2Status = DefaultColor;
        [ObservableProperty] private Brush _dropModule1Status = DefaultColor;
        [ObservableProperty] private Brush _dropModule2Status = DefaultColor;

        [ObservableProperty] private int _unLoadModule1Capacity = -1;
        [ObservableProperty] private int _unLoadModule2Capacity = -1;
        [ObservableProperty] private int _dropModule1Capacity = -1;
        [ObservableProperty] private int _dropModule2Capacity = -1;

        [ObservableProperty] private Brush _upFlipperTableStatus = DefaultColor;
        [ObservableProperty] private Brush _dnFlipperTableStatus = DefaultColor;
        [ObservableProperty] private int _upFlipperTableCapacity = -1;
        [ObservableProperty] private int _dnFlipperTableCapacity = -1;
    }

    public partial class CurrentProductInfo : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ProductInfoItem> _upProductInfo = new ObservableCollection<ProductInfoItem>
        {
            new ProductInfoItem { Label = "项目编号", Value = "----" },
            new ProductInfoItem { Label = "原料", Value = "--" },
            new ProductInfoItem { Label = "阳极类型", Value = "--" },
            new ProductInfoItem { Label = "颜色", Value = "--" }
        };

        [ObservableProperty]
        private ObservableCollection<ProductInfoItem> _dnProductInfo = new ObservableCollection<ProductInfoItem>
        {
            new ProductInfoItem { Label = "项目编号", Value = "----" },
            new ProductInfoItem { Label = "原料", Value = "--" },
            new ProductInfoItem { Label = "阳极类型", Value = "--" },
            new ProductInfoItem { Label = "颜色", Value = "--" }
        };
    }

    public partial class CurrentPieInfo : ObservableObject
    {
        public CurrentPieInfo()
        {
            Update.UpdatePieData(UpMyPieSeries, new[] { 1, 1, 1, 1, 1 }, new[] { "Maria", "Susan", "Charles", "Fiona", "George" });
            Update.UpdatePieData(DnMyPieSeries, new[] { 1, 1, 1, 1, 1 }, new[] { "Maria", "Susan", "Charles", "Fiona", "George" });
        }

        [ObservableProperty]
        private ObservableCollection<ISeries> _upMyPieSeries = new();

        [ObservableProperty]
        private ObservableCollection<ISeries> _dnMyPieSeries = new();
    }

    public partial class CurrentColumnInfo : ObservableObject
    {
        [ObservableProperty]
        private Axis[] _xAxes =
        [
            new Axis{
                Labels = new[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" },
                LabelsPaint = new SolidColorPaint(SKColors.White),
                TextSize = 15,
                IsVisible = true,
                MinStep = 1,
            }
        ];

        [ObservableProperty]
        private Axis[] _yAxes = [
            new Axis{
                MinLimit = 0,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                TextSize = 15,
                SeparatorsPaint = new SolidColorPaint(SKColors.White)
            }
        ];

        [ObservableProperty]
        private ISeries[] _cSeriesUp = [
            new ColumnSeries<double>
            {
                Values = [ 5, 15, 25, 35, 45, 55, 65, 75 ,85, 95 ],
                Padding = 0,
                MaxBarWidth = 20,
                DataLabelsFormatter = p => (double)p.Model == 0? string.Empty: ((double)p.Model).ToString("0"),
                Fill = new SolidColorPaint(new SKColor(0, 235, 246)),
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                Stroke = null
            }
        ];

        [ObservableProperty]
        private ISeries[] _cSeriesDn = [
            new ColumnSeries<double>
            {
                Values = [ 5, 15, 25, 35, 45, 55, 65, 75 ,85, 95 ],
                Padding = 0,
                MaxBarWidth = 20,
                DataLabelsFormatter = p => (double)p.Model == 0? string.Empty: ((double)p.Model).ToString("0"),
                Fill = new SolidColorPaint(new SKColor(0, 235, 246)),
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                Stroke = null
            }
        ];
    }

    public partial class CurrentWarningInfo : ObservableObject
    {
        private readonly Dictionary<string, (string DeviceName, string Description)> _alarmConfig;
        // 引用全局数据源
        private readonly PLCPointProperty _plcStatus;

        public CurrentWarningInfo()
        {
            // 1. 获取全局实例 (如果你用依赖注入，应该放在构造函数参数里)
            _plcStatus = PLCPointProperty.Instance;

            // 2. 订阅事件：当 _plcStatus 里的属性变化时，通知我
            _plcStatus.PropertyChanged += OnPlcStatusChanged;
            _alarmConfig = new()
    {
        // --- 上料机 A ---
        { nameof(_plcStatus.CurrentUnloadModuleA_SensorFault),      ("上料机A", "传感器故障") },
        { nameof(_plcStatus.CurrentUnloadModuleA_ComponentFault),   ("上料机A", "元器件故障") },
        { nameof(_plcStatus.CurrentUnloadModuleA_TraceCommError),   ("上料机A", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentUnloadModuleA_MasterCommError),  ("上料机A", "与总控通讯异常") },

        // --- 上料机 B ---
        { nameof(_plcStatus.CurrentUnloadModuleB_SensorFault),      ("上料机B", "传感器故障") },
        { nameof(_plcStatus.CurrentUnloadModuleB_ComponentFault),   ("上料机B", "元器件故障") },
        { nameof(_plcStatus.CurrentUnloadModuleB_TraceCommError),   ("上料机B", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentUnloadModuleB_MasterCommError),  ("上料机B", "与总控通讯异常") },

        // --- 下料机 A ---
        { nameof(_plcStatus.CurrentDropModuleA_SensorFault),        ("下料机A", "传感器故障") },
        { nameof(_plcStatus.CurrentDropModuleA_ComponentFault),     ("下料机A", "元器件故障") },
        { nameof(_plcStatus.CurrentDropModuleA_TraceCommError),     ("下料机A", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentDropModuleA_MasterCommError),    ("下料机A", "与总控通讯异常") },

        // --- 下料机 B ---
        { nameof(_plcStatus.CurrentDropModuleB_SensorFault),        ("下料机B", "传感器故障") },
        { nameof(_plcStatus.CurrentDropModuleB_ComponentFault),     ("下料机B", "元器件故障") },
        { nameof(_plcStatus.CurrentDropModuleB_TraceCommError),     ("下料机B", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentDropModuleB_MasterCommError),    ("下料机B", "与总控通讯异常") },

        // --- 上翻转台 ---
        { nameof(_plcStatus.CurrentUpperFlipper_SensorFault),             ("上翻转台", "传感器故障") },
        { nameof(_plcStatus.CurrentUpperFlipper_ComponentFault),          ("上翻转台", "元器件故障") },
        { nameof(_plcStatus.CurrentUpperFlipper_TraceCommError),          ("上翻转台", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentUpperFlipper_HMI_DataExchangeFault),   ("上翻转台", "与上位机数据交互故障") },
        { nameof(_plcStatus.CurrentUpperFlipper_Robot_DataExchangeFault), ("上翻转台", "与机械手数据交互故障") },

        // --- 下翻转台 ---
        { nameof(_plcStatus.CurrentLowerFlipper_SensorFault),             ("下翻转台", "传感器故障") },
        { nameof(_plcStatus.CurrentLowerFlipper_ComponentFault),          ("下翻转台", "元器件故障") },
        { nameof(_plcStatus.CurrentLowerFlipper_TraceCommError),          ("下翻转台", "与Trace通讯异常") },
        { nameof(_plcStatus.CurrentLowerFlipper_HMI_DataExchangeFault),   ("下翻转台", "与上位机数据交互故障") },
        { nameof(_plcStatus.CurrentLowerFlipper_Robot_DataExchangeFault), ("下翻转台", "与机械手数据交互故障") },
    };
        }

        [ObservableProperty]
        private ObservableCollection<AlarmInfo> _alarmList = new();

        // 依然需要这个字典来追踪报警
        private readonly Dictionary<string, AlarmInfo> _activeAlarms = new();

        /// <summary>
        /// 核心监听函数：当全局对象的属性变化时触发
        /// </summary>
        private void OnPlcStatusChanged(object? sender, PropertyChangedEventArgs e)
        {
            // 1. 检查变化的属性是否在配置表中
            if (e.PropertyName != null && _alarmConfig.TryGetValue(e.PropertyName, out var config))
            {
                // 2. 使用反射获取该属性当前的 bool 值
                var propInfo = _plcStatus.GetType().GetProperty(e.PropertyName);
                if (propInfo != null)
                {
                    var isFaulty = (bool)propInfo.GetValue(_plcStatus);

                    // 3. 更新报警
                    UpdateAlarmState(isFaulty, e.PropertyName, config.DeviceName, config.Description);
                }
            }
        }

        // 通用的更新逻辑（和之前一样，加上了线程安全保护）
        private void UpdateAlarmState(bool isFaulty, string key, string device, string description)
        {
            // 确保在 UI 线程执行，因为全局属性可能是在 PLC 后台线程修改的
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (isFaulty)
                {
                    if (_activeAlarms.ContainsKey(key)) return;

                    var newAlarm = new AlarmInfo
                    {
                        Time = DateTime.Now,
                        Device = device,
                        Description = description
                    };

                    _activeAlarms.Add(key, newAlarm);
                    AlarmList.Insert(0, newAlarm);
                }
                else
                {
                    if (_activeAlarms.TryGetValue(key, out var existingAlarm))
                    {
                        AlarmList.Remove(existingAlarm);
                        _activeAlarms.Remove(key);
                    }
                }
                RefreshIndexes();
            });
        }

        private void RefreshIndexes()
        {
            for (int i = 0; i < AlarmList.Count; i++) AlarmList[i].Index = i + 1;
        }


        // 记得销毁时取消订阅，防止内存泄漏 (如果 CurrentWarningInfo 是单例或伴随程序生命周期则不需要)
        ~CurrentWarningInfo()
        {
            if (_plcStatus != null)
                _plcStatus.PropertyChanged -= OnPlcStatusChanged;
        }
    }
}