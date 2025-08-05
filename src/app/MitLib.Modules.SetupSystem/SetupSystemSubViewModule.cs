using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.SetupSystem
{
    //[Priority(20)]
    //[ModuleExport(typeof(SetupSystemSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(SetupSystemSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class SetupSystemSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SetupSystemSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(SetupSystemRegionNames), typeof(ModuleViewNames.SetupSystem), _regionManager, _serviceLocator);
        }
    }
}