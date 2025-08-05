using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Setup
{
    //[Priority(20)]
    //[ModuleExport(typeof(SetupSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(SetupSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class SetupSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SetupSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(SetupRegionNames), typeof(ModuleViewNames.Setup), _regionManager, _serviceLocator);
        }
    }
}