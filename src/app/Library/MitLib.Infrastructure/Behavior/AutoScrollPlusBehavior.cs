using System.Windows;
using System.Windows.Controls;

namespace MitLib.Infrastructure.Behavior
{
    /// <summary>
    /// Auto scroll behavior for non-ScrollViewer control
    /// </summary>
    public class AutoScrollPlusBehavior
    {
        private static bool m_autoScroll;

        //static readonly DependencyProperty AutoScrollDGProperty = DependencyProperty.RegisterAttached("AutoScrollDG", typeof(bool), typeof(AutoScrollPlusBehavior), new FrameworkPropertyMetadata(OnAutoScroll));
        private static readonly DependencyProperty DisplayItemProperty = DependencyProperty.RegisterAttached("DisplayItem", typeof(object), typeof(AutoScrollPlusBehavior), new FrameworkPropertyMetadata(OnDisplayItem));

        private static void OnDisplayItem(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid datagrid = d as DataGrid;
            if (datagrid == null)
                return;
            //if (m_autoScroll)
            datagrid.ScrollIntoView(e.NewValue);
        }

        //private static void OnAutoScroll(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    DataGrid datagrid = d as DataGrid;
        //    if (datagrid == null)
        //        return;

        //    m_autoScroll = (bool)e.NewValue;

        //}

        #region Get & Set functions

        //public static bool GetAutoScrollDG(FrameworkElement frameworkElement)
        //{
        //    return (bool)frameworkElement.GetValue(AutoScrollDGProperty);
        //}

        //public static void SetAutoScrollDG(FrameworkElement frameworkElement, bool track)
        //{
        //    frameworkElement.SetValue(AutoScrollDGProperty, track);
        //}

        public static object GetDisplayItem(FrameworkElement frameworkElement)
        {
            return (object)frameworkElement.GetValue(DisplayItemProperty);
        }

        public static void SetDisplayItem(FrameworkElement frameworkElement, object item)
        {
            frameworkElement.SetValue(DisplayItemProperty, item);
        }

        #endregion Get & Set functions
    }
}