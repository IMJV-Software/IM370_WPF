using System.Windows;
using System.Windows.Controls;

namespace MitLib.Components.CustomTabControl
{
    public class CustomVisibilityTabItem : TabItem
    {
        public event NotifyParentDelegate NotifyParentEvent;

        public CustomVisibilityTabItem()
            : base()
        {
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomVisibilityTabItem), new FrameworkPropertyMetadata(typeof(UserControl)));
            //UIElement.VisibilityProperty.AddOwner(
            //    typeof(CustomVisibilityTabItem),
            //    new PropertyMetadata(Visibility.Visible, VisibilityChangedEvent));
            //DependencyPropertyDescriptor.FromProperty(CustomVisibilityTabItem.VisibilityProperty, typeof(CustomVisibilityTabItem)).AddValueChanged(this, VisibilityChangedEvent);
        }

        static CustomVisibilityTabItem()
        {
            CustomVisibilityTabItem.VisibilityProperty.OverrideMetadata(typeof(CustomVisibilityTabItem), new PropertyMetadata(Visibility.Visible, VisibilityChangedEvent));
        }

        private static void VisibilityChangedEvent(object sender, DependencyPropertyChangedEventArgs e) //Would be more preferable if able to add event from outside, especially from tab control.
        {
            var obj = sender as CustomVisibilityTabItem;
            if (obj != null)
                obj.OnVisibilityChanged(obj, (Visibility)e.NewValue, (Visibility)e.OldValue);
        }

        private void OnVisibilityChanged(CustomVisibilityTabItem sender, Visibility newValue, Visibility oldValue)
        {
            if ((Visibility)newValue == Visibility.Collapsed)
            {
                if (NotifyParentEvent != null)
                {
                    NotifyParentEvent(sender);
                }
            }
        }
    }
}