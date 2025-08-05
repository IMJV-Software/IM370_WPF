using System.Windows;

namespace MitLib.Infrastructure.Behavior
{
    /// <summary>
    /// Provide a DependencyProperty proxy for elements that are not part of the visual tree to access the DataContext property
    /// </summary>
    public class BindingProxy : Freezable
    {
        public static readonly DependencyProperty DataProperty = DependencyProperty.Register("Data", typeof(object), typeof(BindingProxy));

        public object Data
        {
            get { return (object)GetValue(DataProperty); }
            set { SetValue(DataProperty, value); }
        }

        protected override Freezable CreateInstanceCore()
        {
            return new BindingProxy();
        }
    }
}