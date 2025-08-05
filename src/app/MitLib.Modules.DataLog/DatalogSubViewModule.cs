using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.DataLog
{
    //[Priority(20)]
    //[Module(ModuleName = "DatalogSubViewModule")]
    //[ModuleExport(typeof(DatalogSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(DatalogSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class DatalogSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public DatalogSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(DatalogRegionNames), typeof(ModuleViewNames.Datalog), _regionManager, _serviceLocator);
        }
    }
}