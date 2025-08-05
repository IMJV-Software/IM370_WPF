using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.UserAccount
{
    [CustomModuleExport(typeof(UserAccountSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class UserAccountSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public UserAccountSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(UserAccountSubRegionNames), typeof(ModuleViewNames.UserAccountSubRegion), _regionManager, _serviceLocator);
        }
    }
}