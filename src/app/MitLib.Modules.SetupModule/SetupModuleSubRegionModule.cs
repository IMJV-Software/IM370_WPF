using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.SetupModule
{
    [CustomModuleExport(typeof(SetupModuleSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class SetupModuleSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SetupModuleSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(SetupModuleSubRegionNames), typeof(ModuleViewNames.SetupModuleSubRegion), _regionManager, _serviceLocator);
        }
    }
}