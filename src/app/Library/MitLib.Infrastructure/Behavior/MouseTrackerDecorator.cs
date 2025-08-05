using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MitLib.Infrastructure.Behavior
{
    public class MouseTrackerDecorator : Decorator
    {
        private static readonly DependencyProperty MousePositionProperty = DependencyProperty.Register("MousePosition", typeof(Point), typeof(MouseTrackerDecorator));

        private static readonly DependencyProperty MousePositionExProperty = DependencyProperty.Register("MousePositionEx", typeof(double[]), typeof(MouseTrackerDecorator));

        public override UIElement Child
        {
            get { return base.Child; }
            set
            {
                if (base.Child != null)
                    base.Child.MouseMove -= ControlledObject_MouseMove;
                base.Child = value;
                base.Child.MouseMove += ControlledObject_MouseMove;
            }
        }

        public Point MousePosition
        {
            get { return (Point)GetValue(MousePositionProperty); }
            set { SetValue(MousePositionProperty, value); }
        }

        public double[] MousePositionEx
        {
            get { return (double[])GetValue(MousePositionExProperty); }
            set { SetValue(MousePositionExProperty, value); }
        }

        private void ControlledObject_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = e.GetPosition(base.Child);
            MousePosition = p;

            double[] pos = new double[] { p.X, p.Y };
            MousePositionEx = pos;
        }
    }
}