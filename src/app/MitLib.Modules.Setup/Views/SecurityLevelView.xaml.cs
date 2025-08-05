// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecurityLevel.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for SecurityLevel.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.Views
{
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Modules.Setup.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Interaction logic for SecurityLevel.xaml
    /// </summary>
    //[Export("SecurityLevel")]
    //////[ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("03")]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SecurityLevelView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecurityLevelView" /> class.
        /// </summary>
        public SecurityLevelView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
                Justification = "Needs to be a property to be composed by MEF")]
        public SecurityLevelViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}