using MitLib.UserInterface.CustomComponents.UIObjectDataClasses;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MitLib.UserInterface.CustomControls
{
    internal class DynamicGrid : Grid
    {
        static DynamicGrid()
        {
            DataContextProperty.OverrideMetadata(typeof(DynamicGrid), new FrameworkPropertyMetadata(onDataContextChanged));
        }

        private static void onDataContextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var sender = d as DynamicGrid;
            if (sender != null)
            {
                var disconnectedItem = typeof(System.Windows.Data.BindingExpressionBase)
                    .GetField("DisconnectedItem", BindingFlags.Static | BindingFlags.NonPublic)
                    .GetValue(null);

                if (e.NewValue == disconnectedItem)
                {
                    return;
                }

                var newValue = (DynamicGridData)e.NewValue;
                if (newValue != null && !newValue.IsEmpty)
                    sender.UpdateUI(newValue);
            }
        }

        public static readonly DependencyProperty ColumnsProperty =
           DependencyProperty.Register("Columns", typeof(List<int>), typeof(DynamicGrid), new PropertyMetadata(null));

        public List<int> Columns
        {
            get { return (List<int>)GetValue(ColumnsProperty); }
            set { SetValue(ColumnsProperty, value); }
        }

        public static readonly DependencyProperty WidthsProperty =
           DependencyProperty.Register("Widths", typeof(List<double>), typeof(DynamicGrid), new PropertyMetadata(null));

        public List<double> Widths
        {
            get { return (List<double>)GetValue(WidthsProperty); }
            set { SetValue(WidthsProperty, value); }
        }

        public static readonly DependencyProperty SharedSizeGroupsProperty =
           DependencyProperty.Register("SharedSizeGroups", typeof(IList<string>), typeof(DynamicGrid), new PropertyMetadata(null));

        public IList<string> SharedSizeGroups
        {
            get { return (IList<string>)GetValue(SharedSizeGroupsProperty); }
            set { SetValue(SharedSizeGroupsProperty, value); }
        }

        public static readonly DependencyProperty ContentTypesProperty =
           DependencyProperty.Register("ContentTypes", typeof(IList<string>), typeof(DynamicGrid), new PropertyMetadata(null));

        public IList<string> ContentTypes
        {
            get { return (IList<string>)GetValue(ContentTypesProperty); }
            set { SetValue(ContentTypesProperty, value); }
        }

        public static readonly DependencyProperty ItemSourceProperty =
           DependencyProperty.Register("ItemSource", typeof(IList<object>), typeof(DynamicGrid), new PropertyMetadata(null));

        public IList<object> ItemSource
        {
            get { return (IList<object>)GetValue(ItemSourceProperty); }
            set { SetValue(ItemSourceProperty, value); }
        }

        public static readonly DependencyProperty EventHandlersProperty =
           DependencyProperty.Register("EventHandlers", typeof(Dictionary<int, Dictionary<string, object>>), typeof(DynamicGrid), new PropertyMetadata(null));

        public Dictionary<int, Dictionary<string, object>> EventHandlers
        {
            get { return (Dictionary<int, Dictionary<string, object>>)GetValue(EventHandlersProperty); }
            set { SetValue(EventHandlersProperty, value); }
        }

        private void GenerateUIElementBasedOnType(string contentType, int column)
        {
            switch (contentType)
            {
                case "TextBlock":
                    {
                        TextBlock textBlock = new TextBlock
                        {
                            Height = 20,
                            Text = ItemSource[column].ToString(),
                            FontSize = 15,
                            FontWeight = FontWeights.Bold,
                        };

                        if (Widths[column] != -1)
                            textBlock.Width = Widths[column];

                        Binding binding = new Binding
                        {
                            Source = this,
                            Path = new PropertyPath(string.Format("ItemSource[{0}]", column)),
                            Mode = BindingMode.TwoWay
                        };
                        BindingOperations.SetBinding(textBlock, TextBlock.TextProperty, binding);

                        Grid.SetColumn(textBlock, column);
                        this.Children.Add(textBlock);
                    }
                    break;

                case "TreeViewItem":
                    {
                        TreeViewItem treeViewItem = new TreeViewItem();
                        Grid.SetColumn(treeViewItem, column);
                        this.Children.Add(treeViewItem);
                    }
                    break;

                case "CheckBox":
                    {
                        CheckBox checkBox = new CheckBox
                        {
                            IsChecked = true
                        };

                        Binding binding = new Binding
                        {
                            Source = this,
                            Path = new PropertyPath(string.Format("ItemSource[{0}]", column)),
                            Mode = BindingMode.TwoWay
                        };
                        BindingOperations.SetBinding(checkBox, CheckBox.IsCheckedProperty, binding);

                        Grid.SetColumn(checkBox, column);
                        this.Children.Add(checkBox);
                    }
                    break;

                case "Rectangle":
                    {
                        Rectangle rectangle = new Rectangle
                        {
                            Width = 15,
                            Height = 15,
                            //Fill = new SolidColorBrush(MethodPool.IntToColor((int)ItemSource[column]))
                            Fill = (SolidColorBrush)ItemSource[column]
                        };

                        Binding binding = new Binding
                        {
                            Source = this,
                            Path = new PropertyPath(string.Format("ItemSource[{0}]", column)),
                            Mode = BindingMode.TwoWay
                        };
                        BindingOperations.SetBinding(rectangle, Rectangle.FillProperty, binding);

                        //Binding mouseClickEventbinding = new Binding
                        //{
                        //    Source = this,
                        //    Path = new PropertyPath(string.Format("EventHandlers[{0}][\"MouseDown\"]", column)),
                        //    Mode = BindingMode.OneWay
                        //};

                        if (EventHandlers[column].Count > 0)
                            rectangle.MouseDown += (MouseButtonEventHandler)EventHandlers[column]["MouseDown"];

                        Grid.SetColumn(rectangle, column);
                        this.Children.Add(rectangle);
                    }
                    break;
            }
        }

        public void UpdateUI(DynamicGridData newValue)
        {
            this.Columns = newValue.Columns;
            this.SharedSizeGroups = newValue.SharedSizeGroups;
            this.ContentTypes = newValue.ContentTypes;
            this.ItemSource = newValue.ItemSource;
            this.Widths = newValue.Widths;
            this.EventHandlers = newValue.EventHandlers;
            this.Children.Clear();
            this.ColumnDefinitions.Clear();
            for (int i = 0; i < Columns.Count; i++)
            {
                ColumnDefinition columnDefinition = new ColumnDefinition();
                if (!string.IsNullOrEmpty(SharedSizeGroups[i]))
                    columnDefinition.SharedSizeGroup = SharedSizeGroups[i];
                this.ColumnDefinitions.Add(columnDefinition);

                if (i == -1)
                    return;

                GenerateUIElementBasedOnType(ContentTypes[i], i);

                //switch (i)
                //{
                //    case 0:
                //        {
                //            GenerateUIElementBasedOnType("TextBlock", i);
                //        }
                //        break;
                //    case 1:
                //        {
                //            GenerateUIElementBasedOnType("TreeViewItem", i);
                //        }
                //        break;
                //    default:
                //        {
                //            GenerateUIElementBasedOnType(ContentTypes[i], i);
                //        }
                //        break;
                //}
            }
        }
    }
}