using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;

namespace MitLib.Modules.Reports
{
    [CustomModuleExport(typeof(ReportsSubRegionModule), ModuleNameEnum.SubViewModuleNames)]
    public class ReportsSubRegionModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsSubViewModule"/> class.
        /// </summary>
        /// <param name="">
        /// The xml service.
        /// </param>
        [ImportingConstructor]
        public ReportsSubRegionModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #endregion Constructors and Destructors

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(ReportsSubRegionNames), typeof(ModuleViewNames.ReportsSubRegion), _regionManager, _serviceLocator);
        }
    }
}