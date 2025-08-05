using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Core
{
    //[Priority(20)]
    //[Module(ModuleName = "CoreSubViewModule")]
    //[ModuleExport(typeof(CoreSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(CoreSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class CoreSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public CoreSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(CoreRegionNames), typeof(ModuleViewNames.Core), _regionManager, _serviceLocator);
        }
    }
}