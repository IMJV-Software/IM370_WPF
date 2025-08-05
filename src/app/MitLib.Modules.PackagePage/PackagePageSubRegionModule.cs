using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.PackagePage
{
    [CustomModuleExport(typeof(PackagePageSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class PackagePageSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public PackagePageSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(PackagePageSubRegionNames), typeof(ModuleViewNames.PackagePageSubRegion), _regionManager, _serviceLocator);
        }
    }
}