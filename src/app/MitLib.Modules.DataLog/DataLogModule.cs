namespace MitLib.Modules.DataLog
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.DataLog.Views;
    using System.ComponentModel.Composition;

    [CustomModuleExport(typeof(DataLogModule), ModuleNameEnum.InfraModuleNames)]
    public class DataLogModule : IModule
    {
        #region Public Methods and Operators

        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public DataLogModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<DatalogView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<DataLogNavigationItemView>());

            this.Log().Debug("Datalog Module Initialized");
        }

        #endregion Public Methods and Operators
    }
}