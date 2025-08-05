// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReportModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The report module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure.Initialization;
    using MitLib.InfrastructureModules.DataConstant;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Xml Module
    /// </summary>
    //[Priority(20)]
    //[ModuleExport(typeof(ReportSubViewModule), DependsOnModuleNames = ModuleNames.MainViewModuleNames)]
    [CustomModuleExport(typeof(ReportsSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class ReportsSubViewModule : IModule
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
        public ReportsSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
            ViewInitialization.Initialize(typeof(ReportsRegionNames), typeof(ModuleViewNames.Reports), _regionManager, _serviceLocator);
        }

        #endregion Public Methods and Operators
    }
}