using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MitLib.Infrastructure.Logging;

namespace MitLib.Infrastructure.Views
{
    /// <summary>
    /// Interaction logic for PromptLanguageSelectionWindow.xaml
    /// </summary>
    public partial class PromptLanguageSelectionWindow : Window
    {
        public PromptLanguageSelectionWindow()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty LanguageNameProperty = DependencyProperty.Register("LanguageName", typeof(string), typeof(PromptLanguageSelectionWindow), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty LanguageListProperty = DependencyProperty.Register("LanguageList", typeof(List<string>), typeof(PromptLanguageSelectionWindow), new FrameworkPropertyMetadata(OnLanguageListChanged)
        {
            BindsTwoWayByDefault = true
        });
        public static readonly DependencyProperty LanguageListIndexProperty = DependencyProperty.Register("LanguageListIndex", typeof(int), typeof(PromptLanguageSelectionWindow), new FrameworkPropertyMetadata(OnLanguageListIndexChanged)
        {
            BindsTwoWayByDefault = true
        });

        public static void OnLanguageListChanged(
           DependencyObject sender,
           DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public static void OnLanguageListIndexChanged(
           DependencyObject sender,
           DependencyPropertyChangedEventArgs e)
        {
            // Breakpoint here to see if the new value is being set
            var newValue = e.NewValue;
        }

        public List<string> LanguageList
        {
            get { return (List<string>)GetValue(LanguageListProperty); }
            set { SetValue(LanguageListProperty, value); }
        }

        public string LanguageName
        {
            get { return (string)GetValue(LanguageNameProperty); }
            set { SetValue(LanguageNameProperty, value); }
        }

        public int LanguageListIndex
        {
            get { return (int)GetValue(LanguageListIndexProperty); }
            set { SetValue(LanguageListIndexProperty, value); }
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("PromptLanguageSelectionWindow:{0}: Cancel", LanguageName);
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            this.Log().InfoFormat("PromptLanguageSelectionWindow:{0}: OK", LanguageName);
            DialogResult = true;
            this.Close();
        }
    }
}
