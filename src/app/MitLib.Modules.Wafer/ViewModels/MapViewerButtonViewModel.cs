// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MapViewerButtonViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   MapViewerButtonViewModel
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    /// <summary>
    /// The MapViewerButtonViewModel
    /// </summary>
    [Export]
    public class MapViewerButtonViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MapViewerButtonViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public MapViewerButtonViewModel(IRegionManager regionManager, ILanguageSevice _languageservice)
        {
            // for Secsurity Level
            this.regionManager = regionManager;
            this.languageservice = _languageservice;

            this.cmdMapViewer = new DelegateCommand(this.OnMapViewer);

            UpdateLanguageMenu();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the cmdMapViewer command.
        /// </summary>
        public ICommand cmdMapViewer { get; set; }

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// Map Viewer
        /// </summary>
        public void OnMapViewer()
        {
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("WaferMapView", UriKind.Relative));
        }

        #endregion Methods

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGMapViewer
        /// </summary>
        public string LGMapViewer
        {
            get { return GetValue(() => LGMapViewer); }
            set { SetValue(() => LGMapViewer, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGMapViewer = languageservice.GetCommonLanguageName("Map Viewer");
        }
        #endregion
    }
}