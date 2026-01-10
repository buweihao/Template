using System.Windows;
using System.Windows.Controls;

namespace BasicRegionNavigation.Controls
{
    public partial class ProductInfoGroup : UserControl
    {
        public ProductInfoGroup()
        {
            InitializeComponent();
        }

        // --- 标题 ---
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(ProductInfoGroup), new PropertyMetadata("标题"));
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        #region 第1组数据
        public static readonly DependencyProperty Label1Property = DependencyProperty.Register("Label1", typeof(string), typeof(ProductInfoGroup), new PropertyMetadata("项目编号"));
        public string Label1 { get => (string)GetValue(Label1Property); set => SetValue(Label1Property, value); }

        public static readonly DependencyProperty Value1Property = DependencyProperty.Register("Value1", typeof(object), typeof(ProductInfoGroup), new PropertyMetadata(null));
        public object Value1 { get => GetValue(Value1Property); set => SetValue(Value1Property, value); }
        #endregion

        #region 第2组数据
        public static readonly DependencyProperty Label2Property = DependencyProperty.Register("Label2", typeof(string), typeof(ProductInfoGroup), new PropertyMetadata("工序"));
        public string Label2 { get => (string)GetValue(Label2Property); set => SetValue(Label2Property, value); }

        public static readonly DependencyProperty Value2Property = DependencyProperty.Register("Value2", typeof(object), typeof(ProductInfoGroup), new PropertyMetadata(null));
        public object Value2 { get => GetValue(Value2Property); set => SetValue(Value2Property, value); }
        #endregion

        #region 第3组数据
        public static readonly DependencyProperty Label3Property = DependencyProperty.Register("Label3", typeof(string), typeof(ProductInfoGroup), new PropertyMetadata("阳极类型"));
        public string Label3 { get => (string)GetValue(Label3Property); set => SetValue(Label3Property, value); }

        public static readonly DependencyProperty Value3Property = DependencyProperty.Register("Value3", typeof(object), typeof(ProductInfoGroup), new PropertyMetadata(null));
        public object Value3 { get => GetValue(Value3Property); set => SetValue(Value3Property, value); }
        #endregion

        #region 第4组数据
        public static readonly DependencyProperty Label4Property = DependencyProperty.Register("Label4", typeof(string), typeof(ProductInfoGroup), new PropertyMetadata("颜色"));
        public string Label4 { get => (string)GetValue(Label4Property); set => SetValue(Label4Property, value); }

        public static readonly DependencyProperty Value4Property = DependencyProperty.Register("Value4", typeof(object), typeof(ProductInfoGroup), new PropertyMetadata(null));
        public object Value4 { get => GetValue(Value4Property); set => SetValue(Value4Property, value); }
        #endregion
    }
}