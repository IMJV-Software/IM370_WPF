// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SizeObserver.cs" company="MIT">
//
// </copyright>
// <summary>
//   The window/control size changing observer. To implement OnWayToSource binding on a readonly Dependency Property.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using System.Windows;

    public static class SizeObserver
    {
        #region Dependency Properties

        public static readonly DependencyProperty ObserveProperty = DependencyProperty.RegisterAttached(
            "Observe",
            typeof(bool),
            typeof(SizeObserver),
            new FrameworkPropertyMetadata(OnObserveChanged));

        public static readonly DependencyProperty ObservedSizeProperty = DependencyProperty.RegisterAttached(
           "ObservedSize",
           typeof(Size),
           typeof(SizeObserver));

        public static readonly DependencyProperty ObservedWidthProperty = DependencyProperty.RegisterAttached(
           "ObservedWidth",
           typeof(double),
           typeof(SizeObserver));

        public static readonly DependencyProperty ObservedHeightProperty = DependencyProperty.RegisterAttached(
           "ObservedHeight",
           typeof(double),
           typeof(SizeObserver));

        public static bool GetObserve(FrameworkElement frameworkElement)
        {
            return (bool)frameworkElement.GetValue(ObserveProperty);
        }

        public static void SetObserve(FrameworkElement frameworkElement, bool observe)
        {
            frameworkElement.SetValue(ObserveProperty, observe);
        }

        public static double GetObservedSize(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ObservedSizeProperty);
        }

        public static void SetObservedSize(FrameworkElement frameworkElement, double observedSize)
        {
            frameworkElement.SetValue(ObservedSizeProperty, observedSize);
        }

        public static double GetObservedWidth(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ObservedWidthProperty);
        }

        public static void SetObservedWidth(FrameworkElement frameworkElement, double observedWidth)
        {
            frameworkElement.SetValue(ObservedWidthProperty, observedWidth);
        }

        public static double GetObservedHeight(FrameworkElement frameworkElement)
        {
            return (double)frameworkElement.GetValue(ObservedHeightProperty);
        }

        public static void SetObservedHeight(FrameworkElement frameworkElement, double observedHeight)
        {
            frameworkElement.SetValue(ObservedHeightProperty, observedHeight);
        }

        #endregion Dependency Properties

        #region Private Methods

        /// <summary>
        /// Call back function.
        /// </summary>
        /// <param name="dependencyObject"></param>
        /// <param name="e"></param>
        private static void OnObserveChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var frameworkElement = (FrameworkElement)dependencyObject;

            if ((bool)e.NewValue)
            {
                frameworkElement.SizeChanged += OnFrameworkElementSizeChanged;
                UpdateObservedSizesForFrameworkElement(frameworkElement);
            }
            else
            {
                frameworkElement.SizeChanged -= OnFrameworkElementSizeChanged;
            }
        }

        /// <summary>
        /// Event handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void OnFrameworkElementSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateObservedSizesForFrameworkElement((FrameworkElement)sender);
        }

        private static void UpdateObservedSizesForFrameworkElement(FrameworkElement frameworkElement)
        {
            Size newSize = new Size(frameworkElement.ActualWidth, frameworkElement.ActualHeight);
            frameworkElement.SetCurrentValue(ObservedSizeProperty, newSize);
            frameworkElement.SetCurrentValue(ObservedWidthProperty, frameworkElement.ActualWidth);
            frameworkElement.SetCurrentValue(ObservedHeightProperty, frameworkElement.ActualHeight);
        }

        #endregion Private Methods
    }
}