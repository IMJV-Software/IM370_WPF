// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for AlarmView.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------
#define CODE_ANALYSIS

namespace MitLib.Modules.Alarm.Views
{
    using MitLib.Modules.Alarm.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    ///     Interaction logic for AlarmView.xaml
    /// </summary>
    //[Export("AlarmView")]
    //[ViewExport(RegionName = RegionNames.WorkspaceRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class AlarmView
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmView" /> class.
        /// </summary>
        public AlarmView()
        {
            this.InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public AlarmViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}