using System;
using System.Windows.Controls;

namespace MitLib.Components.CustomTabControl
{
    public class CustomVisibilityTabControl : TabControl
    {
        //public static readonly DependencyProperty ItemVisibilityChangedProperty
        //    = DependencyProperty.Register("ItemVisibilityChanged", typeof(DependencyPropertyChangedEventHandler), typeof(CustomVisibilityTabControl), new PropertyMetadata(null, ItemVisibility_EventHandlerChanged));

        //public static readonly DependencyProperty ItemVisibilityChanged2Property
        //    = DependencyProperty.Register("ItemVisibilityChanged2", typeof(EventHandler), typeof(CustomVisibilityTabControl), new PropertyMetadata(null, ItemVisibility_EventHandlerChanged2));

        //public DependencyPropertyChangedEventHandler ItemVisibilityChangedEvent
        //{
        //    get { return (DependencyPropertyChangedEventHandler)GetValue(ItemVisibilityChangedProperty); }
        //    set { SetValue(ItemVisibilityChangedProperty, value); }
        //}

        //public EventHandler ItemVisibilityChangedEvent2
        //{
        //    get { return (EventHandler)GetValue(ItemVisibilityChanged2Property); }
        //    set { SetValue(ItemVisibilityChanged2Property, value); }
        //}

        //public PropertyChangedCallback ItemVisibilityChanged;

        public CustomVisibilityTabControl()
            : base()
        {
            //var view = CollectionViewSource.GetDefaultView(this.Items);
            //view.CollectionChanged += TabControl_CollectionChanged;
        }

        protected override System.Windows.DependencyObject GetContainerForItemOverride()
        {
            CustomVisibilityTabItem cti = new CustomVisibilityTabItem();
            cti.NotifyParentEvent += new NotifyParentDelegate(_tabItem_NotifyParentEvent);
            return cti;
            //return new CustomVisibilityTabItem();
        }

        private void _tabItem_NotifyParentEvent(object sender)
        {
            var ti_sender = sender as CustomVisibilityTabItem;
            var next_index = 0;
            //ti_sender.IsSelected = false;
            if (this.SelectedContent != null && this.SelectedContent == ti_sender.Content)
            {
                var curr_index = this.Items.IndexOf(ti_sender.Content);
                if (curr_index != -1)
                {
                    if (curr_index == 0)
                    {
                        next_index = 1;
                    }
                    else
                    {
                        next_index = GetNextAvailIndex(curr_index);
                        if (next_index != -1)
                        {
                            this.SelectedIndex = next_index;
                            return;
                        }

                        next_index = GetPreviousAvailIndex(curr_index);
                        if (next_index != -1)
                        {
                            this.SelectedIndex = next_index;
                            return;
                        }

                        ti_sender.IsSelected = false;
                    }
                }
            }
        }

        private int GetNextAvailIndex(int curr_index)
        {
            int next_index = curr_index + 1 <= this.Items.Count - 1 ? curr_index + 1 : -1;
            if (next_index == -1)
                return -1;
            var item = this.Items[next_index];
            var cc_item = item as UserControl;
            var viewmodel = cc_item.DataContext;
            Type vmType = viewmodel.GetType();
            var accessrightPI = vmType.GetProperty("isaccessright");
            bool isright = true;
            if (accessrightPI != null)
                isright = (bool)accessrightPI.GetValue(viewmodel, null);

            if (isright)
                return next_index;
            else
            {
                return GetNextAvailIndex(next_index);
            }
        }

        private int GetPreviousAvailIndex(int curr_index)
        {
            int next_index = curr_index - 1 >= 0 ? curr_index - 1 : -1;
            if (next_index == -1)
                return -1;
            var item = this.Items[next_index];
            var cc_item = item as UserControl;
            var viewmodel = cc_item.DataContext;
            Type vmType = viewmodel.GetType();
            var accessrightPI = vmType.GetProperty("isaccessright");
            bool isright = true;
            if (accessrightPI != null)
                isright = (bool)accessrightPI.GetValue(viewmodel, null);

            if (isright)
                return next_index;
            else
            {
                return GetPreviousAvailIndex(next_index);
            }
        }

        //private void TabControl_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        //{
        //    if (ItemVisibilityChangedEvent2 != null)
        //    {
        //        //if (e.NewItems != null)
        //        //{
        //        //    foreach (CustomVisibilityTabItem tabItem in e.NewItems)
        //        //    {
        //        //        //tabItem.VisibilityChanged = ItemVisibilityChanged;
        //        //        tabItem.eh = ItemVisibilityChangedEvent2;
        //        //    }
        //        //}
        //        //else if (this.Items != null)
        //        //{
        //        //    foreach (CustomVisibilityTabItem tabItem in this.Items)
        //        //    {
        //        //        //tabItem.VisibilityChanged = ItemVisibilityChanged;
        //        //        tabItem.eh = ItemVisibilityChangedEvent2;
        //        //    }
        //        //}
        //    }
        //}

        //private static void ItemVisibility_EventHandlerChanged(object sender, DependencyPropertyChangedEventArgs e)
        //{
        //    var s = sender as CustomVisibilityTabControl;
        //    if (s != null)
        //        s.OnItemVisibilityEventHandlerCHanged((DependencyPropertyChangedEventHandler)e.OldValue, (DependencyPropertyChangedEventHandler)e.NewValue);

        //}

        //private void OnItemVisibilityEventHandlerCHanged(DependencyPropertyChangedEventHandler oldValue, DependencyPropertyChangedEventHandler newValue)
        //{
        //    ItemVisibilityChanged = new PropertyChangedCallback(ItemVisibilityChangedEvent);
        //    foreach (CustomVisibilityTabItem item in this.Items)
        //    {
        //        item.VisibilityChanged = ItemVisibilityChanged;
        //    }
        //}

        //private static void ItemVisibility_EventHandlerChanged2(object sender, DependencyPropertyChangedEventArgs e)
        //{
        //    var s = sender as CustomVisibilityTabControl;
        //    if (s != null)
        //        s.OnItemVisibilityEventHandlerCHanged2((EventHandler)e.OldValue, (EventHandler)e.NewValue);

        //}

        //private void OnItemVisibilityEventHandlerCHanged2(EventHandler oldValue, EventHandler newValue)
        //{
        //    foreach (CustomVisibilityTabItem item in this.Items)
        //    {
        //        item.eh = ItemVisibilityChangedEvent2;
        //    }
        //}
    }
}