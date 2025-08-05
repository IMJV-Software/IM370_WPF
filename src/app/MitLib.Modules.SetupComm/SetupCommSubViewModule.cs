using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.SetupComm
{
    //[Priority(20)]
    //[ModuleExport(typeof(SetupCommSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(SetupCommSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class SetupCommSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SetupCommSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            //ViewInitialization.Initialize(typeof(SetupCommRegionNames), typeof(ModuleViewNames.SetupComm), _regionManager, _serviceLocator);
        }
    }
}