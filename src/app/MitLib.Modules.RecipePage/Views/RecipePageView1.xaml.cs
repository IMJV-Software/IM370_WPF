// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipePageView1.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for RecipePageView1.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;

namespace MitLib.Modules.RecipePage.Views
{
    /// <summary>
    /// Interaction logic for RecipePageView1.xaml
    /// </summary>
    [Export]
    public partial class RecipePageView1 : Window
    {
        public RecipePageView1()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty OKButtonNameProperty = DependencyProperty.Register("OKButtonName", typeof(string), typeof(RecipePageView1), new UIPropertyMetadata("Next"));
        public static readonly DependencyProperty LabelNameProperty = DependencyProperty.Register("LabelName", typeof(string), typeof(RecipePageView1), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty IsRecipeNameEnableProperty = DependencyProperty.Register("IsRecipeNameEnable", typeof(bool), typeof(RecipePageView1), new UIPropertyMetadata(true));
        public static readonly DependencyProperty RecipeNameProperty = DependencyProperty.Register("RecipeName", typeof(string), typeof(RecipePageView1), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty ComboBoxSelectedItemProperty = DependencyProperty.Register("ComboBoxSelectedItem", typeof(string), typeof(RecipePageView1), new UIPropertyMetadata(String.Empty));

        public static readonly DependencyProperty ComboBoxItemsProperty = DependencyProperty.Register("ComboBoxItems", typeof(List<string>), typeof(RecipePageView1), new FrameworkPropertyMetadata(OnComboBoxItemsChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static readonly DependencyProperty ComboBoxIndexProperty = DependencyProperty.Register("ComboBoxIndex", typeof(int), typeof(RecipePageView1), new FrameworkPropertyMetadata(OnComboBoxIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static void OnComboBoxItemsChanged(
           DependencyObject sender,
           DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
            //   Debugger.Break();
        }

        public static void OnComboBoxIndexChanged(
           DependencyObject sender,
           DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
            //   Debugger.Break();
        }

        public string OKButtonName
        {
            get { return (string)GetValue(OKButtonNameProperty); }
            set { SetValue(OKButtonNameProperty, value); }
        }

        public string LabelName
        {
            get { return (string)GetValue(LabelNameProperty); }
            set { SetValue(LabelNameProperty, value); }
        }

        public bool IsRecipeNameEnable
        {
            get { return (bool)GetValue(IsRecipeNameEnableProperty); }
            set { SetValue(IsRecipeNameEnableProperty, value); }
        }

        public string RecipeName
        {
            get { return (string)GetValue(RecipeNameProperty); }
            set { SetValue(RecipeNameProperty, value); }
        }

        public List<string> ComboBoxItems
        {
            get { return (List<string>)GetValue(ComboBoxItemsProperty); }
            set { SetValue(ComboBoxItemsProperty, value); }
        }

        public string ComboBoxSelectedItem
        {
            get { return (string)GetValue(ComboBoxSelectedItemProperty); }
            set { SetValue(ComboBoxSelectedItemProperty, value); }
        }

        public int ComboBoxIndex
        {
            get { return (int)GetValue(ComboBoxIndexProperty); }
            set { SetValue(ComboBoxIndexProperty, value); }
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

        /// <summary>
        /// Event to control special characters \/:*?"<>|
        /// \s = space
        /// space entry have to be filter using PreviewKeyDown()
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RecipeTxt_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex filterRegex = new Regex(@"([/*:??<>""|\\])");

            if (filterRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                return;
            }
        }

        /// <summary>
        /// to filter space entry
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RecipeTxt_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
                return;
            }
        }
    }
}