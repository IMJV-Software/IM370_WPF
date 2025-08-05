using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.DataLog
{
    [CustomModuleExport(typeof(DatalogSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class DatalogSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public DatalogSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(DatalogSubRegionNames), typeof(ModuleViewNames.DatalogSubRegion), _regionManager, _serviceLocator);
        }
    }
}