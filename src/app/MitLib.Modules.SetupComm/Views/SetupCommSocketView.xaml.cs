// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupSocketView.xaml.cs" company="MIT">
//   
// </copyright>
// <summary>
//   Interaction logic for SetupSocketView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.SetupComm.Views
{
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    using Microsoft.Practices.Prism.Regions;

    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.SetupComm.ViewModels;
    /// <summary>
    /// Interaction logic for SetupSocketView.xaml
    /// </summary>
    //[Export("SetupCommSocketView")]
    //[ViewExport(RegionName = SetupCommRegionNames.SetupSocketRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupCommSocketView : UserControl
    {
        public SetupCommSocketView()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private SetupCommSocketViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion
    }
}
