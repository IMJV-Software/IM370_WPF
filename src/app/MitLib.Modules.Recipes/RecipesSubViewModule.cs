using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Recipes
{
    //[Priority(20)]
    //[ModuleExport(typeof(RecipesSubViewModule), InitializationMode = InitializationMode.OnDemand)]
    [CustomModuleExport(typeof(RecipesSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class RecipesSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public RecipesSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(RecipesRegionNames), typeof(ModuleViewNames.Recipes), _regionManager, _serviceLocator);
        }
    }
}