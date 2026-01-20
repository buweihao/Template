using System.Windows;
using System.Windows.Input;

namespace TemplateMachine.Helper
{
    public static class WindowHelper
    {
        public static readonly DependencyProperty EnableDragMoveProperty =
            DependencyProperty.RegisterAttached(
                "EnableDragMove",
                typeof(bool),
                typeof(WindowHelper),
                new PropertyMetadata(false, OnEnableDragMoveChanged));

        public static bool GetEnableDragMove(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableDragMoveProperty);
        }

        public static void SetEnableDragMove(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableDragMoveProperty, value);
        }

        private static void OnEnableDragMoveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                if ((bool)e.NewValue)
                {
                    element.MouseLeftButtonDown += Element_MouseLeftButtonDown;
                }
                else
                {
                    element.MouseLeftButtonDown -= Element_MouseLeftButtonDown;
                }
            }
        }

        private static void Element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                var window = Window.GetWindow(sender as DependencyObject);
                if (window != null)
                {
                    window.DragMove();
                }
            }
        }
    }
}
