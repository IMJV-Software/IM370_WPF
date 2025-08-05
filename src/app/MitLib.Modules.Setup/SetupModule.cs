// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupModule.cs" company="">
//
// </copyright>
// <summary>
//   The setup module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Modules.Setup.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     The setup module.
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(SetupModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(SetupModule), ModuleNameEnum.InfraModuleNames)]
    public class SetupModule : IModule
    {
        #region Public Methods and Operators

        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public SetupModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<SetupView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<SetupNavigationItemView>());
        }

        #endregion Public Methods and Operators
    }
}