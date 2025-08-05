// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommPortView.xaml.cs" company="MIT">
//   
// </copyright>
// <summary>
//   Interaction logic for SetupCommPortView.xaml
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
    /// Interaction logic for SetupComPortView.xaml
    /// </summary>
    //[Export("SetupCommPortView")]
    //[ViewExport(RegionName = SetupCommRegionNames.SetupCommPortRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class SetupCommPortView : UserControl
    {
        public SetupCommPortView()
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
        private SetupCommPortViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion
    }
}
