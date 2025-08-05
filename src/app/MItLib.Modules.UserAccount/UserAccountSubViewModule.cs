using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using MitLib.Modules.UserAccount;
using System.ComponentModel.Composition;

namespace MItLib.Modules.UserAccount
{
    //[Priority(20)]
    //[ModuleExport(typeof(UserAccountSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(UserAccountSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class UserAccountSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public UserAccountSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(UserRegionNames), typeof(ModuleViewNames.UserAccount), _regionManager, _serviceLocator);
        }
    }
}