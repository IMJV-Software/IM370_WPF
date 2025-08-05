using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace MitLib.Modules.PackagePage.Views
{
    /// <summary>
    /// Interaction logic for PackagePageView.xaml
    /// </summary>
    [Export]
    public partial class CopyPackagePageView : Window
    {
        public CopyPackagePageView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty PackageNameProperty = DependencyProperty.Register("PackageName", typeof(string), typeof(CopyPackagePageView), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty CopyPackageNameProperty = DependencyProperty.Register("CopyPackageName", typeof(string), typeof(CopyPackagePageView), new UIPropertyMetadata(String.Empty));

        public static readonly DependencyProperty PackageListProperty = DependencyProperty.Register("PackageList", typeof(List<string>), typeof(CopyPackagePageView), new FrameworkPropertyMetadata(OnPackageListChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static void OnPackageListChanged(
           DependencyObject sender,
           DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
            //   Debugger.Break();
        }

        public string PackageName
        {
            get { return (string)GetValue(PackageNameProperty); }
            set { SetValue(PackageNameProperty, value); }
        }

        public string CopyPackageName
        {
            get { return (string)GetValue(CopyPackageNameProperty); }
            set { SetValue(CopyPackageNameProperty, value); }
        }

        public List<string> PackageList
        {
            get { return (List<string>)GetValue(PackageListProperty); }
            set { SetValue(PackageListProperty, value); }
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
        /// to filter space
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
                return;
            }
        }

        /// <summary>
        /// Event to control special characters \/:*?"<>|
        /// \s = space
        /// space entry have to be filter using PreviewKeyDown()
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex filterRegex = new Regex(@"([/*:??<>""|\\])");

            if (filterRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                return;
            }

        }
    }
}