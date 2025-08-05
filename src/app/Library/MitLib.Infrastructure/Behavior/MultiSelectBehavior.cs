using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;

namespace MitLib.Infrastructure.Behavior
{
    /// <summary>
    /// Provide bindable DependencyProperty for read-only DataGrid.SelectedItems property.
    /// </summary>
    public class MultiSelectBehavior : Behavior<DataGrid>
    {
        #region DPs

        public static readonly DependencyProperty SelectedItemsProperty = DependencyProperty.Register("SelectedItems", typeof(ObservableCollection<object>), typeof(MultiSelectBehavior), new PropertyMetadata(new ObservableCollection<object>()));

        public ObservableCollection<object> SelectedItems
        {
            get { return (ObservableCollection<object>)GetValue(SelectedItemsProperty); }
            set { SetValue(SelectedItemsProperty, value); }
        }

        #endregion DPs

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.MouseUp += AssociatedObject_MouseUp;
        }

        private void AssociatedObject_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                DataGrid ctrl = sender as DataGrid;
                SetValue(SelectedItemsProperty, ctrl.SelectedItems);
            }
            catch (Exception exc)
            {
                Console.WriteLine(exc.ToString());
                return;
            }
        }
    }
}