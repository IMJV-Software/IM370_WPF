using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MitLib.Components.Behavior
{
    public class DataGridRowSelector
    {
        private static readonly DependencyProperty SelectedRowProperty = DependencyProperty.RegisterAttached("SelectedRow", typeof(DataGridRow), typeof(DataGridRowSelector));
        private static readonly DependencyProperty ClickToSelectProperty = DependencyProperty.RegisterAttached("ClickToSelect", typeof(bool), typeof(DataGridRowSelector), new FrameworkPropertyMetadata(OnClickToSelectChanged));

        #region DPs set & get

        public static bool GetClickToSelectk(FrameworkElement frameworkElement)
        {
            return (bool)frameworkElement.GetValue(ClickToSelectProperty);
        }

        public static void SetClickToSelect(FrameworkElement frameworkElement, bool track)
        {
            frameworkElement.SetValue(ClickToSelectProperty, track);
        }

        public static Point GetSelectedRow(FrameworkElement frameworkElement)
        {
            return (Point)frameworkElement.GetValue(SelectedRowProperty);
        }

        public static void SetSelectedRow(FrameworkElement frameworkElement, DataGridRow row)
        {
            frameworkElement.SetValue(SelectedRowProperty, row);
        }

        #endregion DPs set & get

        private static void OnClickToSelectChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var frameworkElement = (FrameworkElement)dependencyObject;

            if ((bool)e.NewValue)
                frameworkElement.PreviewMouseUp += DependencyObject_PreviewMouseUp;
            else
                frameworkElement.PreviewMouseUp -= DependencyObject_PreviewMouseUp;
        }

        private static void DependencyObject_PreviewMouseUp(object sender, MouseEventArgs e)
        {
            var frameworkElement = (FrameworkElement)sender;

            DependencyObject obj = (DependencyObject)e.OriginalSource;
            if (obj == null)
                return;

            while (!(obj is DataGridRow) && obj != null)
                obj = VisualTreeHelper.GetParent(obj);

            if (obj == null)
                return;

            DataGridRow selectedRow = obj as DataGridRow;
            SetSelectedRow(frameworkElement, selectedRow);
        }
    }
}