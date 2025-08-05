using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Wafer
{
    //[Priority(20)]
    //[ModuleExport(typeof(WaferSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(WaferSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class WaferSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public WaferSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(WaferRegionNames), typeof(ModuleViewNames.Wafer), _regionManager, _serviceLocator);
        }
    }
}