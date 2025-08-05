using System.Windows;
using System.Windows.Controls;

namespace MitLib.Infrastructure.Behavior
{
    public class AutoScrollBehavior
    {
        private static bool m_autoScroll;

        private static readonly DependencyProperty AutoScrollProperty = DependencyProperty.RegisterAttached("AutoScroll", typeof(bool), typeof(AutoScrollBehavior), new FrameworkPropertyMetadata(OnAutoScroll));

        private static readonly DependencyProperty VerticalOffsetProperty = DependencyProperty.RegisterAttached("VerticalOffset", typeof(double), typeof(AutoScrollBehavior), new FrameworkPropertyMetadata(OnVerticalScroll));
        private static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.RegisterAttached("HorizontalOffset", typeof(double), typeof(AutoScrollBehavior), new FrameworkPropertyMetadata(OnHorizontalScroll));

        private static readonly DependencyProperty ScrollableHeightProperty = DependencyProperty.RegisterAttached("ScrollableHeight", typeof(double), typeof(AutoScrollBehavior));
        private static readonly DependencyProperty ScrollableWidthProperty = DependencyProperty.RegisterAttached("ScrollableWidth", typeof(double), typeof(AutoScrollBehavior));

        private static readonly DependencyProperty ExtentHeightProperty = DependencyProperty.RegisterAttached("ExtentHeight", typeof(double), typeof(AutoScrollBehavior));
        private static readonly DependencyProperty ExtentWidthProperty = DependencyProperty.RegisterAttached("ExtentWidth", typeof(double), typeof(AutoScrollBehavior));

        private static void OnAutoScroll(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ScrollViewer sv = d as ScrollViewer;
            if (sv == null)
                return;

            m_autoScroll = (bool)e.NewValue;

            if (m_autoScroll)
                sv.ScrollChanged += ScrollViewer_ScrollChanged;
            else
                sv.ScrollChanged -= ScrollViewer_ScrollChanged;
        }

        private static void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            ScrollViewer sv = sender as ScrollViewer;
            if (e.ExtentHeightChange != 0 || e.ExtentWidthChange != 0)
            {
                sv.SetCurrentValue(ScrollableHeightProperty, sv.ScrollableHeight);
                sv.SetCurrentValue(ScrollableWidthProperty, sv.ScrollableWidth);
                sv.SetCurrentValue(ExtentHeightProperty, sv.ExtentHeight);
                sv.SetCurrentValue(ExtentWidthProperty, sv.ExtentWidth);
            }
        }

        private static void OnVerticalScroll(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ScrollViewer sv = d as ScrollViewer;
            if (sv == null)
                return;
            if (m_autoScroll)
                sv.ScrollToVerticalOffset((double)e.NewValue);
        }

        private static void OnHorizontalScroll(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ScrollViewer sv = d as ScrollViewer;
            if (sv == null)
                return;
            if (m_autoScroll)
                sv.ScrollToHorizontalOffset((double)e.NewValue);
        }

        #region Get & Set functions

        public static bool GetAutoScroll(FrameworkElement frameworkElement)
        {
            return (bool)frameworkElement.GetValue(AutoScrollProperty);
        }

        public static void SetAutoScroll(FrameworkElement frameworkElement, bool track)
        {
            frameworkElement.SetValue(AutoScrollProperty, track);
        }

        public static double GetVerticalOffset(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(VerticalOffsetProperty);
        }

        public static void SetVerticalOffset(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(VerticalOffsetProperty, position);
        }

        public static double GetHorizontalOffset(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(HorizontalOffsetProperty);
        }

        public static void SetHorizontalOffset(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(HorizontalOffsetProperty, position);
        }

        public static double GetScrollableHeight(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ScrollableHeightProperty);
        }

        public static void SetScrollableHeight(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(ScrollableHeightProperty, position);
        }

        public static double GetScrollableWidth(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ScrollableWidthProperty);
        }

        public static void SetScrollableWidth(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(ScrollableWidthProperty, position);
        }

        public static double GetExtentHeight(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ExtentHeightProperty);
        }

        public static void SetExtentHeight(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(ExtentHeightProperty, position);
        }

        public static double GetExtentWidth(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ExtentWidthProperty);
        }

        public static void SetExtentWidth(FrameworkElement frameworkElement, double position)
        {
            frameworkElement.SetValue(ExtentWidthProperty, position);
        }

        #endregion Get & Set functions
    }
}