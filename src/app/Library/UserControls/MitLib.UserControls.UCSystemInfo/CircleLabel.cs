using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MitLib.UserControls.UCSystemInfo
{
    public abstract class CircleLabel : FrameworkElement
    {
        private double m_dfontWidthInPx;
        private double m_dfontHeightInPx;
        private IEnumerable m_ItemsSource;
        private string[] m_Labels;
        private Brush[] m_Background;

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public string Labels
        {
            get { return (string)GetValue(LabelsProperty); }
            set { SetValue(LabelsProperty, value); }
        }

        public Brush Background
        {
            get { return (Brush)GetValue(BackgroundProperty); }
            set { SetValue(BackgroundProperty, value); }
        }

        public int ThetaOffset
        {
            get { return (int)GetValue(ThetaOffsetProperty); }
            set { SetValue(ThetaOffsetProperty, value); }
        }

        private DependencyProperty[] AllLabelsProperty;

        private DependencyProperty[] AllBackgroundProperty;

        public static DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(CircleLabel), new PropertyMetadata(null, OnItemsSourcePropertyChanged));

        public static readonly DependencyProperty LabelsProperty =
            DependencyProperty.Register("Labels", typeof(string), typeof(CircleLabel));

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.Register("Background", typeof(Brush), typeof(CircleLabel), new PropertyMetadata(null, OnBackgroundChanged));

        public static readonly DependencyProperty ThetaOffsetProperty =
            DependencyProperty.Register("ThetaOffset", typeof(int), typeof(CircleLabel), new PropertyMetadata(0, OnThetaOffsetChanged));

        protected static void OnItemsSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var sender = d as CircleLabel;
            if (sender != null)
                sender.OnItemsSourceChanged((IEnumerable)e.OldValue, (IEnumerable)e.NewValue);
            //Type type = sender.ItemsSource.GetType();
            //sender.IsItemsSourceValidList = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ObservableCollection<>);

            //if (sender.IsItemsSourceValidList)
            //{
            //    var countPI = type.GetProperty("Count");
            //    sender.ItemsSourceCount = (int)countPI.GetValue(sender.ItemsSource, null);
            //}
            ((CircleLabel)d).InvalidateVisual();
        }

        private static void OnLabelsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((CircleLabel)d).InvalidateVisual();
        }

        private static void OnBackgroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        { ((CircleLabel)d).InvalidateVisual(); }

        private static void OnThetaOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        { ((CircleLabel)d).InvalidateVisual(); }

        protected void OnLabelStringPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as CircleLabel;
            if (control != null)
            {
                int index = Array.IndexOf(AllLabelsProperty, e.Property);
                control.OnLabelStringChanged(e.OldValue == null ? null : e.OldValue.ToString(), e.NewValue.ToString(), index);
                ((CircleLabel)d).InvalidateVisual();
            }
        }

        protected void OnLabelBackgroundPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as CircleLabel;
            if (control != null)
            {
                int index = Array.IndexOf(AllBackgroundProperty, e.Property);
                control.OnLabelBackgroundChanged(e.OldValue == null ? null : (Brush)e.OldValue, (Brush)e.NewValue, index);
                ((CircleLabel)d).InvalidateVisual();
            }
        }

        protected void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
        {
            var LabelsbindingExpression = this.GetBindingExpression(LabelsProperty);
            var LabelsparentBinding = LabelsbindingExpression.ParentBinding;
            var LabelsbindingPath = LabelsparentBinding.Path.Path;

            var BackgroundbindingExpression = this.GetBindingExpression(BackgroundProperty);
            var BackgroundparentBinding = BackgroundbindingExpression.ParentBinding;
            var BackgroundbindingPath = BackgroundparentBinding.Path.Path;

            Type type = newValue.GetType();
            bool isValid = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ObservableCollection<>);

            if (isValid)
            {
                var newValuewithType = Convert.ChangeType(newValue, type);
                var countPI = type.GetProperty("Count");

                var count = ((int)countPI.GetValue(newValuewithType, null));
                m_Labels = new string[count];
                m_Background = new Brush[count];

                if (AllLabelsProperty != null)
                {
                    if (AllLabelsProperty.Length >= count)
                    {
                        DependencyProperty[] temp = new DependencyProperty[count];
                        Array.Copy(AllLabelsProperty, temp, count);
                        AllLabelsProperty = temp;
                    }
                    else if (AllLabelsProperty.Length < count)
                    {
                        DependencyProperty[] temp = new DependencyProperty[count];
                        Array.Copy(AllLabelsProperty, temp, AllLabelsProperty.Length);
                        AllLabelsProperty = temp;
                    }
                }
                else
                {
                    AllLabelsProperty = new DependencyProperty[count];
                    AllBackgroundProperty = new DependencyProperty[count];
                }

                for (int i = 0; i < count; i++)
                {
                    var itemPI = type.GetProperty("Item");
                    var itemtype = itemPI.PropertyType;
                    var item = Convert.ChangeType(itemPI.GetValue(newValuewithType, new object[] { i }), itemtype);

                    var LabelStringPI = itemtype.GetProperty(LabelsbindingPath);
                    m_Labels[i] = LabelStringPI.GetValue(item, null).ToString();

                    if (AllLabelsProperty[i] == null)
                        AllLabelsProperty[i] = DependencyProperty.Register(this.GetType().Name + "StationLabelString" + i, typeof(string), typeof(CircleLabel), new PropertyMetadata(null, OnLabelStringPropertyChanged));
                    Binding newBinding = new Binding("StationLabelString" + i);
                    newBinding.Mode = BindingMode.TwoWay;
                    newBinding.Source = item;
                    newBinding.Path = new PropertyPath(LabelStringPI.Name);
                    this.SetBinding(AllLabelsProperty[i], newBinding);

                    var BackGroundPI = itemtype.GetProperty(BackgroundbindingPath);
                    m_Background[i] = (Brush)BackGroundPI.GetValue(item, null);

                    if (AllBackgroundProperty[i] == null)
                        AllBackgroundProperty[i] = DependencyProperty.Register(this.GetType().Name + "StationLabelBackground" + i, typeof(Brush), typeof(CircleLabel), new PropertyMetadata(null, OnLabelBackgroundPropertyChanged));
                    Binding newBackgroundBinding = new Binding("StationLabelBackground" + i);
                    newBackgroundBinding.Mode = BindingMode.TwoWay;
                    newBackgroundBinding.Source = item;
                    newBackgroundBinding.Path = new PropertyPath(BackGroundPI.Name);
                    this.SetBinding(AllBackgroundProperty[i], newBackgroundBinding);
                }
            }
        }

        private void OnLabelStringChanged(string oldValue, string newValue, int index)
        {
            m_Labels[index] = newValue;
        }

        private void OnLabelBackgroundChanged(Brush oldValue, Brush newValue, int index)
        {
            m_Background[index] = newValue;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            if (m_Labels == null || m_Labels.Length == 0)
                return;
            var CenterX = this.ActualWidth / 2;
            var CenterY = this.ActualHeight / 2;
            var rad = Math.Min(this.ActualWidth / 2, this.ActualHeight / 2);
            rad -= 20; //Offset 5 to avoid Blocking of Image
            FormattedText egText = new FormattedText(
                    "M",
                    CultureInfo.GetCultureInfo("en-us"),
                    FlowDirection.RightToLeft,
                    new Typeface("Verdana"),
                    14,
                    Brushes.Black);

            m_dfontWidthInPx = egText.Width;
            m_dfontHeightInPx = egText.Height;

            //for (int i = 0; i < Labels.Count; i++)
            for (int i = 0; i < m_Labels.Length; i++)
            {
                var angle = 360 / (m_Labels.Length) * i; //start from top
                var xshift = Math.Cos((-1 * angle + ThetaOffset) * Math.PI / 180.0);
                var yshift = Math.Sin((-1 * angle + ThetaOffset) * Math.PI / 180.0);
                var x = CenterX + rad * xshift;
                var y = CenterY + rad * yshift;
                FormattedText text = new FormattedText(
                    m_Labels[i],
                    CultureInfo.GetCultureInfo("en-us"),
                    FlowDirection.LeftToRight,
                    new Typeface("Verdana"),
                    14,
                    Brushes.Black);
                text.TextAlignment = TextAlignment.Center;
                //x += (xshift) * text.Width / 2;
                x += (xshift) * m_dfontWidthInPx;
                y -= (1 - yshift) * text.Height / 2;
                var xRect = x - m_dfontWidthInPx;
                var yRect = y;
                if (m_Background == null || m_Background[i] == null)
                    drawingContext.DrawRectangle(Brushes.White, new Pen(Brushes.Black, 2), new Rect(xRect, yRect, m_dfontWidthInPx * 2, text.Height));
                else
                    drawingContext.DrawRectangle(m_Background[i], new Pen(Brushes.Black, 2), new Rect(xRect, yRect, m_dfontWidthInPx * 2, text.Height));
                drawingContext.DrawText(text, new Point(x, y));
            }
        }
    }

    public class CircleLabelPNP : CircleLabel
    {
        public CircleLabelPNP()
        {
            //ItemsSourceProperty.OverrideMetadata(this.GetType(), new PropertyMetadata(null, OnItemsSourcePropertyChanged));
        }
    }
}