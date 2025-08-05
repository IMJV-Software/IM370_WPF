using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.SecsGem
{
    [CustomModuleExport(typeof(SecsGemSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class SecsGemSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SecsGemSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(SecsGemSubRegionNames), typeof(ModuleViewNames.SecsGemSubRegion), _regionManager, _serviceLocator);
        }
    }
}