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
using MitLib.Infrastructure.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Composition;
using MitLib.Infrastructure.Behavior;
using MitLib.Infrastructure;
using MitLib.Modules.Recipes.ViewModels;

namespace MitLib.Modules.Recipes.Views
{
    /// <summary>
    /// Interaction logic for RecipeDetailsView.xaml
    /// </summary>
    [Export("JobsRecipeDetailsView")]
    [ViewExport(RegionName = RegionNames.JobsRecipeDetailsRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class RecipeDetailsView : UserControl
    {
        public RecipeDetailsView()
        {
            InitializeComponent();
        }

        [Import(typeof(RecipeDetailsViewModel))]
        private RecipeDetailsViewModel dataContext
        {
            set
            {
                try
                {
                    Validator.ValidateObject(value, new ValidationContext(value, null, null));
                    this.DataContext = value;
                    InitializeBinding();
                }
                catch (ValidationException)
                {
                    return;
                }
            }
        }

        private void InitializeBinding()
        {
            foreach (var PI in this.DataContext.GetType().GetProperties())
            {
                Label titleLabel = new Label();
                titleLabel.Content = PI.Name + ":";

                Label contentLabel = new Label();
                Binding newBinding = new Binding(PI.Name);
                newBinding.Mode = BindingMode.TwoWay;
                newBinding.Source = this.DataContext;
                newBinding.Path = new PropertyPath(PI.GetValue(this.DataContext, null).ToString());
                BindingOperations.SetBinding(titleLabel, Label.ContentProperty, newBinding);

                LabelStackPanel.Children.Add(titleLabel);
                LabelStackPanel.Children.Add(contentLabel);
            }
        }

        //public RecipeManagementDto DataSource
        //{
        //    get { return (RecipeManagementDto)GetValue(DataSourceDependencyProperty); }
        //    set { SetValue(DataSourceDependencyProperty, value); }
        //}

        //public static readonly DependencyProperty DataSourceDependencyProperty =
        //    DependencyProperty.Register("DataSource", typeof(RecipeManagementDto), typeof(RecipeDetailsView), new PropertyMetadata(null, OnDataSourcePropertyChanged));

        //private static void OnDataSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    var sender = d as RecipeDetailsView;
        //    if (sender != null)
        //        sender.OnDataSourceChanged((RecipeManagementDto)e.OldValue, (RecipeManagementDto)e.NewValue);

        //}

        //private void OnDataSourceChanged(RecipeManagementDto oldValue, RecipeManagementDto newValue)
        //{
        //    var properties = typeof(RecipeManagementDto).GetProperties().Where(p => p.IsDefined(typeof(DisplayAttribute), false)).Select(
        //        p => new {
        //            PropertyName = p.Name, p.GetCustomAttributes(typeof(DisplayAttribute),false).Cast<DisplayAttribute>().Single().Name
        //        });
        //    foreach (var PI in properties)
        //    {
        //        Label titleLabel = new Label();
        //        titleLabel.Content = PI.PropertyName + ":";
        //        LabelStackPanel.Children.Add(titleLabel);

        //        Label contentLabel = new Label();
                
        //    }
        //}
    }
}
