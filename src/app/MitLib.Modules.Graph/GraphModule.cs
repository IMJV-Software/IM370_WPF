namespace MitLib.Modules.Graph
{

    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Practices.Prism.Regions;
    using System.ComponentModel.Composition;
    using MitLib.Infrastructure;

    [ModuleExport(typeof(GraphModule))]
    public class GraphModule:IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public GraphModule(IServiceLocator serviceLocator, IRegionManager regionManager)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
        }
    }
}
