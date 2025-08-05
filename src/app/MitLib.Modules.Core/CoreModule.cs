// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CoreModule.cs" company="">
//
// </copyright>
// <summary>
//   The header module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Modules.Core.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The header module.
    /// </summary>
    //[Priority(10)]
    //[Module(ModuleName = "HeaderModule")]
    //[ModuleExport(typeof(HeaderModule), DependsOnModuleNames=ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(CoreModule), ModuleNameEnum.InfraModuleNames)]
    public class CoreModule : IModule
    {
        #region Private Field

        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        #endregion Private Field

        #region Constructors and Destructors

        /// <summary>
        /// The package[e Page service
        /// </summary>
        /// <param name="eventAggregator"></param>
        /// <param name="?"></param>
        [ImportingConstructor]
        public CoreModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<MainView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<MainNavigationItemView>());
            _regionManager.RegisterViewWithRegion(RegionNames.ExitButtonRegion, () => _serviceLocator.GetInstance<ExitNavigationItemView>());
            _regionManager.RegisterViewWithRegion(RegionNames.HeaderRegion, () => _serviceLocator.GetInstance<HeaderView>());
            _regionManager.RegisterViewWithRegion(RegionNames.ControlButtonRegion, () => _serviceLocator.GetInstance<ControlButtonView>());
            _regionManager.RegisterViewWithRegion(RegionNames.StatusBarRegion, () => _serviceLocator.GetInstance<MainStatusBarView>());
        }

        #endregion Public Methods and Operators
    }
}