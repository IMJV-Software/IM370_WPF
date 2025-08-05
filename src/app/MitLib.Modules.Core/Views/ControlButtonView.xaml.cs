// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ControlButtonView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for ControlButtonView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.Views
{
    using MitLib.Modules.Core.ViewModels;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     Interaction logic for ControlButtonView.xaml
    /// </summary>
    //[Export("ControlButtonView")]
    //[ViewExport(RegionName = RegionNames.ControlButtonRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class ControlButtonView
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlButtonView"/> class.
        /// </summary>
        public ControlButtonView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        private ControlButtonViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Properties
    }
}