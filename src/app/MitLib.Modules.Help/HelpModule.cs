// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HelpModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Help module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Help
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Logging;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Modules.Help.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Help Module
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(HelpModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(HelpModule), ModuleNameEnum.InfraModuleNames)]
    public class HelpModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public HelpModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        #region Public Methods and Operators

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<HelpMainView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<HelpNavigationItemView>());

            ViewInitialization.Initialize(typeof(HelpRegionNames), typeof(ModuleViewNames.Help), _regionManager, _serviceLocator);

            this.Log().Debug("Initialized");
        }

        #endregion Public Methods and Operators
    }
}