using System;
using System.Windows.Media;

namespace MitLib.Infrastructure.Attributes
{
    public class BrushAttribute : Attribute
    {
        public SolidColorBrush Brush { get; set; }

        public BrushAttribute(string colorstr)
        {
            Brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorstr));
        }
    }
}