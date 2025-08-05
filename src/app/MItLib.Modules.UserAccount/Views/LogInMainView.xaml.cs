// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpNavigationItemView.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for LogInMainView.xaml
// </summary>
// -------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.UserAccount.Views
{
    using MitLib.Modules.UserAccount.ViewModels;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Interaction logic for LogInMainView.xaml
    /// </summary>
    //[Export("LogInMainView")]
    //[ViewExport(RegionName = RegionNames.HeaderLogInRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export]
    public partial class LogInMainView
    {
        #region Constructors and Destructors

        /// <summary>
        /// #region Constructors and Destructors
        /// <summary>
        /// Initializes a new instance of the <see cref="LogInMainView" /> class.
        /// </summary>
        /// </summary>
        public LogInMainView()
        {
            InitializeComponent();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        public LogInMainViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion Public Properties
    }
}