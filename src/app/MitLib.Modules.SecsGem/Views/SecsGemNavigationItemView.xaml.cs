// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SecsGemNavigationItemView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.SecsGem.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Interaction logic for SecsGemMainModeControlItemView.xaml
    /// </summary>
    //[Export("SecsGemNavigationItemView")]
    ////[ViewExport(RegionName = RegionNames.NavigatorRegion)]
    [ViewSortHint("08")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecsGemNavigationItemView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemNavigationItemView" /> class.
        /// </summary>
        public SecsGemNavigationItemView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public SescGemNavigationViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}