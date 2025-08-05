// --------------------------------------------------------------------------------------------------------------------
// <copyright file="JobsModule.cs" company="">
//
// </copyright>
// <summary>
//   The Jobs module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Jobs
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Modules.Jobs.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Jobs Module
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(JobsModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(JobsModule), ModuleNameEnum.InfraModuleNames)]
    public class JobsModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public JobsModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<JobsView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<JobsNavigationItemView>());

            ViewInitialization.Initialize(typeof(JobsRegionNames), typeof(ModuleViewNames.Jobs), _regionManager, _serviceLocator);
        }

        #endregion Public Methods and Operators
    }
}