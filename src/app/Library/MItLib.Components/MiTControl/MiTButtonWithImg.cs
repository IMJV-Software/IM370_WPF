namespace MitLib.Components.MiTControl
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;

    public class ButtonWithImg : Button
    {
        static ButtonWithImg()
        {
        }

        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ButtonWithImg), new UIPropertyMetadata(null));
        public static readonly DependencyProperty ImageWidthProperty = DependencyProperty.Register("ImageWidth", typeof(double), typeof(ButtonWithImg), new UIPropertyMetadata(null));

        public ImageSource ImageSource
        {
            get { return (ImageSource)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        public double ImageWidth
        {
            get { return (double)GetValue(ImageWidthProperty); }
            set { SetValue(ImageWidthProperty, value); }
        }
    }
}