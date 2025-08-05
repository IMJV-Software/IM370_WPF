// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerProcessInfoView.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ReelAutoChangerProcessInfoView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.ReelAutoChanger.Views
{
    using System.Windows.Controls;
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using MitLib.Modules.ReelAutoChanger.ViewModels;

    /// <summary>
    /// Interaction logic for ReelAutoChangerProcessInfoView.xaml
    /// </summary>
    [ViewSortHint("06")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ReelAutoChangerProcessInfoView : UserControl
    {
        public ReelAutoChangerProcessInfoView()
        {
            InitializeComponent();
        }

        #region Public Properties

        [Import]
        public ReelAutoChangerProcessInfoPageModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}

