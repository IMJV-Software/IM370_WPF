using System.Windows;
using System.Windows.Controls;

namespace MitLib.Components.Behavior
{
    /// <summary>
    /// For TabControl to disable its content pages that are type of UserControl, and populated with prism RegionName, but it's still switchable between
    /// each page of the TabControl
    /// </summary>
    public class DisableTabContentBehavior
    {
        private static readonly DependencyProperty IsEnableContentProperty = DependencyProperty.RegisterAttached("IsEnableContent", typeof(bool), typeof(DisableTabContentBehavior), new FrameworkPropertyMetadata(true, null, OnIsEnableContentCoerceValueCallBack));

        /// <summary>
        /// Use
        /// </summary>
        /// <param name="d"></param>
        /// <param name="baseValue"></param>
        /// <returns></returns>
        private static object OnIsEnableContentCoerceValueCallBack(DependencyObject d, object baseValue)
        {
            TabControl tabCtrl = d as TabControl;
            if (tabCtrl == null || tabCtrl.Items.Count == 0)
                return GetIsEnableContent(d as FrameworkElement);

            if ((bool)baseValue == GetIsEnableContent(d as FrameworkElement))
                return GetIsEnableContent(d as FrameworkElement);

            foreach (UserControl tabItem in tabCtrl.Items)
            {
                UIElement element = tabItem.Content as UIElement;
                if (element != null)
                    element.IsEnabled = (bool)baseValue;
            }
            return (bool)baseValue;
        }

        #region ADPs set & get

        public static bool GetIsEnableContent(FrameworkElement frameworkElement)
        {
            return (bool)frameworkElement.GetValue(IsEnableContentProperty);
        }

        public static void SetIsEnableContent(FrameworkElement frameworkElement, bool isEnable)
        {
            frameworkElement.SetValue(IsEnableContentProperty, isEnable);
        }

        #endregion ADPs set & get
    }
}