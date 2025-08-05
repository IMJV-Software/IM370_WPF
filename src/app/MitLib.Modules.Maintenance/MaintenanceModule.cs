// </copyright>
// <summary>
//   The Maintenance module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.Maintenance.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    ///   Maintenance Module
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(MaintenanceModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(MaintenanceModule), ModuleNameEnum.InfraModuleNames)]
    public class MaintenanceModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public MaintenanceModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #region Public Methods and Operators

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<MaintenanceView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<MaintenanceNavigationItemView>());

            this.Log().Debug("Initialized");
        }

        #endregion Public Methods and Operators
    }
}