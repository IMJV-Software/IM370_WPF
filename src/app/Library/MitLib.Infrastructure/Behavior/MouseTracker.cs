using System.Windows;
using System.Windows.Input;

namespace MitLib.Infrastructure.Behavior
{
    public class MouseTracker
    {
        private static readonly DependencyProperty MousePositionProperty = DependencyProperty.RegisterAttached("MousePosition", typeof(Point), typeof(MouseTracker));
        private static readonly DependencyProperty MousePositionExProperty = DependencyProperty.RegisterAttached("MousePositionEx", typeof(double[]), typeof(MouseTracker));
        private static readonly DependencyProperty TrackProperty = DependencyProperty.RegisterAttached("Track", typeof(bool), typeof(MouseTracker), new FrameworkPropertyMetadata(OnTrackChanged));

        #region DPs set & get

        public static bool GetTrack(FrameworkElement frameworkElement)
        {
            return (bool)frameworkElement.GetValue(TrackProperty);
        }

        public static void SetTrack(FrameworkElement frameworkElement, bool track)
        {
            frameworkElement.SetValue(TrackProperty, track);
        }

        public static Point GetMousePosition(FrameworkElement frameworkElement)
        {
            return (Point)frameworkElement.GetValue(MousePositionProperty);
        }

        public static void SetMousePosition(FrameworkElement frameworkElement, Point position)
        {
            frameworkElement.SetValue(MousePositionProperty, position);
        }

        public static double[] GetMousePositionEx(FrameworkElement frameworkElement)
        {
            return (double[])frameworkElement.GetValue(MousePositionExProperty);
        }

        public static void SetMousePositionEx(FrameworkElement frameworkElement, double[] position)
        {
            frameworkElement.SetValue(MousePositionExProperty, position);
        }

        #endregion DPs set & get

        private static void OnTrackChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var frameworkElement = (FrameworkElement)dependencyObject;

            if ((bool)e.NewValue)
                frameworkElement.MouseMove += DependencyObject_MouseMoved;
            else
                frameworkElement.MouseMove -= DependencyObject_MouseMoved;
        }

        private static void DependencyObject_MouseMoved(object sender, MouseEventArgs e)
        {
            var frameworkElement = (FrameworkElement)sender;
            Point p = e.GetPosition(frameworkElement);
            SetMousePosition(frameworkElement, p);

            double[] pos = new double[] { p.X, p.Y };
            SetMousePositionEx(frameworkElement, pos);
        }
    }
}