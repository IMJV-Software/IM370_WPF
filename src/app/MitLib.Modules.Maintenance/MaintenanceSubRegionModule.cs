using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Maintenance
{
    [CustomModuleExport(typeof(MaintenanceSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class MaintenanceSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public MaintenanceSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(MaintenanceSubRegionNames), typeof(ModuleViewNames.MaintenanceSubRegion), _regionManager, _serviceLocator);
        }
    }
}