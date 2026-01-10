using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using HandyControl.Controls;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MyDatabase.Table;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Windows;
using Axis = LiveChartsCore.SkiaSharpView.Axis;

namespace BasicRegionNavigation.ViewModels
{
    // 1. Partial 类
    // 2. 继承 ObservableObject
    internal partial class ProductivityViewModel : ObservableObject, INavigationAware
    {
        // -----------------------------------------------------------------------
        // 筛选条件属性 (Filter Properties)
        // -----------------------------------------------------------------------
        #region Filters

        [ObservableProperty]
        private ObservableCollection<string> _projectList = new ObservableCollection<string> { "", "CY50132", "CY50146", "CY50168" };

        [ObservableProperty]
        private string _selectedProject;

        [ObservableProperty]
        private List<string> _mouduleList = new List<string> { "", "模组1", "模组2", "模组3" };

        [ObservableProperty]
        private string _selectedMoudule;

        [ObservableProperty]
        private List<string> _deviceIdList = new List<string> { "上料机A", "上料机B", "" };

        [ObservableProperty]
        private string _selectedDeviceId;

        [ObservableProperty]
        private List<string> _productTypeList = new List<string> { "", "DH", "TC", "BC" };

        [ObservableProperty]
        private string _selectedProductType;

        [ObservableProperty]
        private List<string> _rawMaterialList = new List<string> { "", "UACJ", "ALNAN", "CHALCO" };

        [ObservableProperty]
        private string _selectedRawMaterial;

        [ObservableProperty]
        private List<string> _anodeTypeList = new List<string> { "", "一阳", "二阳" };

        [ObservableProperty]
        private string _selectedAnodeType;

        [ObservableProperty]
        private List<string> _timeList = new List<string> { "年", "月", "日", "时" };

        [ObservableProperty]
        private string _selectedTime = "时";

        [ObservableProperty]
        private DateTime _start = DateTime.Now.AddYears(-1);

        [ObservableProperty]
        private DateTime _end = DateTime.Now;

        [ObservableProperty]
        private string _name = "hello"; // 替代了原本手写的 SetProperty

        #endregion

        // -----------------------------------------------------------------------
        // 图表属性 (Chart Properties)
        // -----------------------------------------------------------------------
        #region Charts

        // 产能图
        [ObservableProperty]
        private ObservableCollection<ISeries> _series = new ObservableCollection<ISeries>();

        [ObservableProperty]
        private ObservableCollection<Axis> _xAxes = new ObservableCollection<Axis>();

        [ObservableProperty]
        private Axis[] _yAxes;

        // 上挂率图 (Down 对应的图表)
        [ObservableProperty]
        private ObservableCollection<ISeries> _series_Down = new ObservableCollection<ISeries>();

        [ObservableProperty]
        private ObservableCollection<Axis> _xAxes_Down = new ObservableCollection<Axis>();

        [ObservableProperty]
        private Axis[] _yAxes_Down;

        private static SKTypeface ChineseFont => SKTypeface.FromFamilyName("Microsoft YaHei");

        #endregion

        // -----------------------------------------------------------------------
        // 构造函数
        // -----------------------------------------------------------------------
        public ProductivityViewModel()
        {
            InitializeCharts();
        }

        private void InitializeCharts()
        {
            // 初始化下部图表 (上挂率)
            var values_down = new double[] { 95.2, 93.8, 96.5, 94.9, 97.2, 95.8, 98.1, 97.5, 96.8, 98.5, 97.9, 98.8 };
            Series_Down.Clear();
            Series_Down.Add(new LineSeries<double>
            {
                Values = values_down,
                Fill = new SolidColorPaint(new SKColor(30, 80, 130, 50)),
                GeometrySize = 8,
                Stroke = new SolidColorPaint(SKColors.DodgerBlue, 2),
                GeometryStroke = new SolidColorPaint(SKColors.White, 2),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsSize = 14,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString("0")
            });

            XAxes_Down.Clear();
            XAxes_Down.Add(new Axis
            {
                Labels = new[] { "1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月" },
                LabelsPaint = new SolidColorPaint { Color = SKColors.White, SKTypeface = ChineseFont },
                TextSize = 14,
                SeparatorsPaint = new SolidColorPaint(SKColors.Gray.WithAlpha(100))
            });

            YAxes_Down = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 110,
                    LabelsPaint = new SolidColorPaint { Color = SKColors.White, SKTypeface = ChineseFont },
                    TextSize = 14,
                    SeparatorsPaint = new SolidColorPaint(SKColors.Gray.WithAlpha(100)),
                    Labeler = value => value.ToString("0") + "%"
                }
            };

            // 初始化上部图表 (产能)
            var values = new double[] { 120, 132, 145, 160, 178, 200, 190, 185, 172, 168, 150, 180, 120, 140 };
            Series.Clear();
            Series.Add(new LineSeries<double>
            {
                Values = values,
                Fill = new SolidColorPaint(new SKColor(30, 80, 130, 50)),
                GeometrySize = 8,
                Stroke = new SolidColorPaint(SKColors.DodgerBlue, 2),
                GeometryStroke = new SolidColorPaint(SKColors.White, 2),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsSize = 14,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString("0")
            });

            XAxes.Clear();
            XAxes.Add(new Axis
            {
                Labels = new[] { "1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月" },
                LabelsPaint = new SolidColorPaint { Color = SKColors.White, SKTypeface = ChineseFont },
                TextSize = 14,
                SeparatorsPaint = new SolidColorPaint(SKColors.Gray.WithAlpha(100))
            });

            YAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    LabelsPaint = new SolidColorPaint(SKColors.White),
                    TextSize = 14,
                    SeparatorsPaint = new SolidColorPaint(SKColors.Gray.WithAlpha(100))
                }
            };
        }

        // -----------------------------------------------------------------------
        // 导航 (Navigation)
        // -----------------------------------------------------------------------
        public void OnNavigatedTo(NavigationContext context)
        {
            Start = Global.GetCurrentClassTime().Start;
            // 执行命令
            if (QueryCommand.CanExecute(null))
            {
                QueryCommand.Execute(null);
            }
        }

        public bool IsNavigationTarget(NavigationContext c) => true;
        public void OnNavigatedFrom(NavigationContext c) { }

        // -----------------------------------------------------------------------
        // 命令 (Commands)
        // -----------------------------------------------------------------------

        [RelayCommand]
        private async Task ResetAsync()
        {
            SelectedProject = "";
            SelectedMoudule = "";
            SelectedDeviceId = "上料机1";
            SelectedProductType = "";
            SelectedRawMaterial = "";
            SelectedAnodeType = "";
            SelectedTime = "时";
            Start = Global.GetCurrentClassTime().Start;
            End = DateTime.Now;
            await Task.CompletedTask;
        }

        [RelayCommand]
        private async Task QueryAsync()
        {
            // 模拟延迟 + 异步加载防止卡顿 UI
            await Task.Delay(200);

            // 1. 收集参数（在 UI 线程读取属性）
            var filter = new ProductQueryFilter
            {
                StartTime = Start,
                EndTime = End,
                ProjectNo = SelectedProject,
                ModuleNum = int.TryParse(SelectedMoudule, out var m) ? (int?)m : null, // 修正原代码可能的解析错误
                UpHangerModule = SelectedDeviceId,
                MaterialCategory = SelectedRawMaterial,
            };

            // 注意：ModuleNum 原代码是 SelectedMoudule.Length - 1 的逻辑可能不严谨，
            // 这里我保留了你原来的 DTO 赋值逻辑，但建议这里如果 SelectedMoudule 是空字符串要处理异常。
            if (!string.IsNullOrWhiteSpace(SelectedMoudule) && int.TryParse(SelectedMoudule.Replace("模组", ""), out int modNum))
            {
                filter.ModuleNum = modNum;
            }

            // 2. 后台执行查询与数据处理
            // 注意：Series/Axes 等 ObservableCollection 的修改必须在 UI 线程，
            // 或者使用 BindingOperations.EnableCollectionSynchronization。
            // 简单的做法是：计算数据在后台，更新集合在 UI 线程。

            await Task.Run(async () =>
            {
                // 调用服务
                var report = await DataAggregationService.GenerateReportsAsync(filter);

                // 准备更新 UI 的数据
                IEnumerable<double> capacityValues = null;
                IEnumerable<double> rateValues = null;

                if (SelectedDeviceId != "翻转台")
                {
                    var data = report.LineKpis;
                    GetCapacityGroup(data, x => x.CreatedAt, x => x.Capacity, out capacityValues);
                    GetUpHangerRate(data, x => x.CreatedAt, x => x.Capacity, x => x.SystemNgCount, out rateValues);
                }
                else
                {
                    var data = report.BatchKpis;
                    GetCapacityGroup(data, x => x.CreatedAt, x => x.Capacity, out capacityValues);
                    GetUpHangerRate(data, x => x.CreatedAt, x => x.Capacity, x => x.SystemNgCount, out rateValues);
                }

                // 3. 回到 UI 线程更新图表
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // 更新 X 轴标签
                    Update.UpdateXLabels(XAxes, Start, End, (Unit)Enum.Parse(typeof(Unit), SelectedTime));
                    Update.UpdateXLabels(XAxes_Down, Start, End, (Unit)Enum.Parse(typeof(Unit), SelectedTime));

                    // 更新数据系列
                    Update.UpdateSeries(capacityValues, Series, ValueUnit.RealValue);
                    Update.UpdateSeries(rateValues, Series_Down, ValueUnit.Rate);

                    Growl.Success("查询成功", "GlobalGrowl");
                });
            });
        }

        // -----------------------------------------------------------------------
        // 数据处理辅助方法 (Logic)
        // -----------------------------------------------------------------------

        public void GetUpHangerRate<T>(
            IEnumerable<T> data,
            Func<T, DateTime> getTime,
            Func<T, double> getCapacity,
            Func<T, double> getSystemNg,
            out IEnumerable<double> values)
        {
            // ... (代码逻辑与原版完全一致，未修改)
            values = Enumerable.Empty<double>();
            var unit = (Unit)Enum.Parse(typeof(Unit), SelectedTime);

            switch (unit)
            {
                case Unit.年:
                    int startYear = Start.Year;
                    int endYear = End.Year;
                    var yearData = data.GroupBy(x => getTime(x).Year)
                                       .ToDictionary(g => g.Key, g =>
                                       {
                                           double capacity = g.Sum(getCapacity);
                                           double systemNg = g.Sum(getSystemNg);
                                           double denominator = capacity + systemNg;
                                           return denominator > 0 ? (capacity / denominator) * 100 : 0;
                                       });
                    var yearList = new List<double>();
                    for (int y = startYear; y <= endYear; y++)
                        yearList.Add(yearData.TryGetValue(y, out var val) ? val : 0);
                    values = yearList;
                    break;

                case Unit.月:
                    var monthData = data.GroupBy(x => new { getTime(x).Year, getTime(x).Month })
                                        .ToDictionary(g => g.Key, g =>
                                        {
                                            double capacity = g.Sum(getCapacity);
                                            double systemNg = g.Sum(getSystemNg);
                                            double denominator = capacity + systemNg;
                                            return denominator > 0 ? (capacity / denominator) * 100 : 0;
                                        });
                    var monthList = new List<double>();
                    DateTime monthCursor = new DateTime(Start.Year, Start.Month, 1);
                    DateTime endMonth = new DateTime(End.Year, End.Month, 1);
                    while (monthCursor <= endMonth)
                    {
                        var key = new { monthCursor.Year, monthCursor.Month };
                        monthList.Add(monthData.TryGetValue(key, out var val) ? val : 0);
                        monthCursor = monthCursor.AddMonths(1);
                    }
                    values = monthList;
                    break;

                case Unit.日:
                    var dayData = data.GroupBy(x => getTime(x).Date)
                                      .ToDictionary(g => g.Key, g =>
                                      {
                                          double capacity = g.Sum(getCapacity);
                                          double systemNg = g.Sum(getSystemNg);
                                          double denominator = capacity + systemNg;
                                          return denominator > 0 ? (capacity / denominator) * 100 : 0;
                                      });
                    var dayList = new List<double>();
                    DateTime dayCursor = Start.Date;
                    DateTime endDay = End.Date;
                    while (dayCursor <= endDay)
                    {
                        dayList.Add(dayData.TryGetValue(dayCursor, out var val) ? val : 0);
                        dayCursor = dayCursor.AddDays(1);
                    }
                    values = dayList;
                    break;

                case Unit.时:
                    var hourData = data.GroupBy(x => new { Date = getTime(x).Date, Hour = getTime(x).Hour })
                                       .ToDictionary(g => g.Key, g =>
                                       {
                                           double capacity = g.Sum(getCapacity);
                                           double systemNg = g.Sum(getSystemNg);
                                           double denominator = capacity + systemNg;
                                           return denominator > 0 ? (capacity / denominator) * 100 : 0;
                                       });

                    var hourList = new List<double>();
                    DateTime cursor = Start;
                    DateTime endTime = End;

                    if (End < Start) endTime = End.AddDays(1);

                    while (cursor <= endTime)
                    {
                        var key = new { Date = cursor.Date, Hour = cursor.Hour };
                        hourList.Add(hourData.TryGetValue(key, out var val) ? val : 0);
                        cursor = cursor.AddHours(1);
                    }
                    values = hourList;
                    break;
            }
        }

        public void GetCapacityGroup<T>(
            IEnumerable<T> data,
            Func<T, DateTime> getTime,
            Func<T, double> getCapacity,
            out IEnumerable<double> values)
        {
            // ... (代码逻辑与原版完全一致，未修改)
            values = Enumerable.Empty<double>();
            var time = (Unit)Enum.Parse(typeof(Unit), SelectedTime);

            switch (time)
            {
                case Unit.年:
                    int startYear = Start.Year;
                    int endYear = End.Year;
                    var yearData = data.GroupBy(x => getTime(x).Year)
                                       .ToDictionary(g => g.Key, g => g.Sum(getCapacity));
                    var yearList = new List<double>();
                    for (int y = startYear; y <= endYear; y++)
                        yearList.Add(yearData.TryGetValue(y, out var cap) ? cap : 0);
                    values = yearList;
                    break;

                case Unit.月:
                    var monthData = data.GroupBy(x => new { getTime(x).Year, getTime(x).Month })
                                        .ToDictionary(g => g.Key, g => g.Sum(getCapacity));
                    var monthList = new List<double>();
                    DateTime monthCursor = new DateTime(Start.Year, Start.Month, 1);
                    DateTime endMonth = new DateTime(End.Year, End.Month, 1);
                    while (monthCursor <= endMonth)
                    {
                        var key = new { monthCursor.Year, monthCursor.Month };
                        monthList.Add(monthData.TryGetValue(key, out var cap) ? cap : 0);
                        monthCursor = monthCursor.AddMonths(1);
                    }
                    values = monthList;
                    break;

                case Unit.日:
                    var dayData = data.GroupBy(x => getTime(x).Date)
                                      .ToDictionary(g => g.Key, g => g.Sum(getCapacity));
                    var dayList = new List<double>();
                    DateTime dayCursor = Start.Date;
                    DateTime endDay = End.Date;
                    while (dayCursor <= endDay)
                    {
                        dayList.Add(dayData.TryGetValue(dayCursor, out var cap) ? cap : 0);
                        dayCursor = dayCursor.AddDays(1);
                    }
                    values = dayList;
                    break;

                case Unit.时:
                    var hourData = data.GroupBy(x => new { Date = getTime(x).Date, Hour = getTime(x).Hour })
                                       .ToDictionary(g => g.Key, g => g.Sum(getCapacity));

                    var hourList = new List<double>();
                    DateTime cursor = Start;
                    DateTime endTime = End;
                    if (End < Start) endTime = End.AddDays(1);

                    while (cursor <= endTime)
                    {
                        var key = new { Date = cursor.Date, Hour = cursor.Hour };
                        hourList.Add(hourData.TryGetValue(key, out var cap) ? cap : 0);
                        cursor = cursor.AddHours(1);
                    }
                    values = hourList;
                    break;
            }
        }

        // -----------------------------------------------------------------------
        // Expression Builders (保留原样，假设 Core 包含 AndAlsoSafe 扩展方法)
        // -----------------------------------------------------------------------

        public Expression<Func<ProductLineKpi, bool>> BuildProductLinePredicate()
        {
            Expression<Func<ProductLineKpi, bool>> predicate = p => true;

            if (!string.IsNullOrWhiteSpace(SelectedProject))
                predicate = predicate.AndAlsoSafe(p => p.ProductProjectNo == SelectedProject);

            if (!string.IsNullOrWhiteSpace(SelectedMoudule) && int.TryParse(SelectedMoudule.Replace("模组", ""), out int mNum))
            {
                predicate = predicate.AndAlsoSafe(p => p.ModuleNum == mNum);
            }

            if (!string.IsNullOrWhiteSpace(SelectedDeviceId))
                predicate = predicate.AndAlsoSafe(p => p.UpDnHangerModule == SelectedDeviceId);

            if (!string.IsNullOrWhiteSpace(SelectedProductType))
                predicate = predicate.AndAlsoSafe(p => p.ProductTypeFlag == SelectedProductType);

            predicate = predicate.AndAlsoSafe(p => p.CreatedAt >= Start);
            predicate = predicate.AndAlsoSafe(p => p.CreatedAt <= End);

            return predicate;
        }

        public Expression<Func<BatchKpi, bool>> BuildBatchPredicate()
        {
            Expression<Func<BatchKpi, bool>> predicate = p => true;

            if (!string.IsNullOrWhiteSpace(SelectedProject))
                predicate = predicate.AndAlsoSafe(p => p.ProductProjectNo == SelectedProject);

            if (!string.IsNullOrWhiteSpace(SelectedProductType))
                predicate = predicate.AndAlsoSafe(p => p.ProductTypeFlag == SelectedProductType);

            if (!string.IsNullOrWhiteSpace(SelectedRawMaterial))
                predicate = predicate.AndAlsoSafe(p => p.RawMaterialCategory == SelectedRawMaterial);

            if (!string.IsNullOrWhiteSpace(SelectedAnodeType))
                predicate = predicate.AndAlsoSafe(p => p.AnodeType == SelectedAnodeType);

            predicate = predicate.AndAlsoSafe(p => p.CreatedAt >= Start);
            predicate = predicate.AndAlsoSafe(p => p.CreatedAt <= End);

            return predicate;
        }
    }
}