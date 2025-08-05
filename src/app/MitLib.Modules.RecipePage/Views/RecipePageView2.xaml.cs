using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;

namespace MitLib.Modules.RecipePage.Views
{
    [Export]
    public partial class RecipePageView2 : Window
    {
        public static readonly DependencyProperty OperationModeProperty = DependencyProperty.Register("OperationMode", typeof(string), typeof(RecipePageView2), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty OperationModeIndexProperty = DependencyProperty.Register("OperationModeIndex", typeof(int), typeof(RecipePageView2), new FrameworkPropertyMetadata(OnOperationModeIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty OperationModeListProperty = DependencyProperty.Register("OperationModeList", typeof(List<string>), typeof(RecipePageView2), new FrameworkPropertyMetadata(OnOperationModeListChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty InspectionTypeProperty = DependencyProperty.Register("InspectionType", typeof(string), typeof(RecipePageView2), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty InspectionTypeIndexProperty = DependencyProperty.Register("InspectionTypeIndex", typeof(int), typeof(RecipePageView2), new FrameworkPropertyMetadata(OnInspectionTypeIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty InspectionTypeListProperty = DependencyProperty.Register("InspectionTypeList", typeof(List<string>), typeof(RecipePageView2), new FrameworkPropertyMetadata(OnInspectionTypeListChanged)
        {
            BindsTwoWayByDefault = true
        });

        public List<string> OperationModeList
        {
            get { return (List<string>)GetValue(OperationModeListProperty); }
            set { SetValue(OperationModeListProperty, value); }
        }

        public string OperationMode
        {
            get { return (string)GetValue(OperationModeProperty); }
            set { SetValue(OperationModeProperty, value); }
        }

        public int OperationModeIndex
        {
            get { return (int)GetValue(OperationModeIndexProperty); }
            set { SetValue(OperationModeIndexProperty, value); }
        }

        public List<string> InspectionTypeList
        {
            get { return (List<string>)GetValue(InspectionTypeListProperty); }
            set { SetValue(InspectionTypeListProperty, value); }
        }

        public string InspectionType
        {
            get { return (string)GetValue(InspectionTypeProperty); }
            set { SetValue(InspectionTypeProperty, value); }
        }

        public int InspectionTypeIndex
        {
            get { return (int)GetValue(InspectionTypeIndexProperty); }
            set { SetValue(InspectionTypeIndexProperty, value); }
        }

        public RecipePageView2()
        {
            InitializeComponent();
        }

        public static void OnOperationModeIndexChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnOperationModeListChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnInspectionTypeIndexChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnInspectionTypeListChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }
    }
}