using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;

namespace MitLib.Modules.RecipePage.Views
{
    [Export]
    public partial class RecipePageView3 : Window
    {
        public static readonly DependencyProperty IsCancelProperty = DependencyProperty.Register("IsCancel", typeof(bool), typeof(RecipePageView3), new UIPropertyMetadata(false));
        public static readonly DependencyProperty InputMaterialHandlingProperty = DependencyProperty.Register("InputMaterialHandling", typeof(string), typeof(RecipePageView3), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty ReportHandlingProperty = DependencyProperty.Register("ReportHandling", typeof(string), typeof(RecipePageView3), new UIPropertyMetadata(String.Empty));

        public static readonly DependencyProperty InputMaterialHandlingListProperty = DependencyProperty.Register("InputMaterialHandlingList", typeof(List<string>), typeof(RecipePageView3), new FrameworkPropertyMetadata(OnInputMaterialHandlingListChanged)
        {
            BindsTwoWayByDefault = true
        });
        
        public static readonly DependencyProperty InputMaterialHandlingListIndexProperty = DependencyProperty.Register("InputMaterialHandlingListIndex", typeof(int), typeof(RecipePageView3), new FrameworkPropertyMetadata(OnInputMaterialHandlingListIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty ReportHandlingListProperty = DependencyProperty.Register("ReportHandlingList", typeof(List<string>), typeof(RecipePageView3), new FrameworkPropertyMetadata(OnReportHandlingListChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty ReportHandlingListIndexProperty = DependencyProperty.Register("ReportHandlingListIndex", typeof(int), typeof(RecipePageView3), new FrameworkPropertyMetadata(OnReportHandlingListIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public List<string> InputMaterialHandlingList
        {
            get { return (List<string>)GetValue(InputMaterialHandlingListProperty); }
            set { SetValue(InputMaterialHandlingListProperty, value); }
        }

        public int InputMaterialHandlingListIndex
        {
            get { return (int)GetValue(InputMaterialHandlingListIndexProperty); }
            set { SetValue(InputMaterialHandlingListIndexProperty, value); }
        }

        public string InputMaterialHandling
        {
            get { return (string)GetValue(InputMaterialHandlingProperty); }
            set { SetValue(InputMaterialHandlingProperty, value); }
        }

        public List<string> ReportHandlingList
        {
            get { return (List<string>)GetValue(ReportHandlingListProperty); }
            set { SetValue(ReportHandlingListProperty, value); }
        }

        public int ReportHandlingListIndex
        {
            get { return (int)GetValue(ReportHandlingListIndexProperty); }
            set { SetValue(ReportHandlingListIndexProperty, value); }
        }

        public string ReportHandling
        {
            get { return (string)GetValue(ReportHandlingProperty); }
            set { SetValue(ReportHandlingProperty, value); }
        }

        public RecipePageView3()
        {
            InitializeComponent();
        }

        public static void OnInputMaterialHandlingListChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnInputMaterialHandlingListIndexChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnReportHandlingListChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnReportHandlingListIndexChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public bool IsCancel
        {
            get { return (bool)GetValue(IsCancelProperty); }
            set { SetValue(IsCancelProperty, value); }
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            IsCancel = false;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            IsCancel = true;
            this.Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            IsCancel = false;
            this.Close();
        } 
    }
}