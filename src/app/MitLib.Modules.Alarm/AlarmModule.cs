// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmModule.cs" company="">
//
// </copyright>
// <summary>
//   The alarm module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Alarm
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.Alarm.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     The alarm module.
    /// </summary>
    //[Priority(10)]
    //[Module(ModuleName = "AlarmModule")]
    //[ModuleExport(typeof(AlarmModule), DependsOnModuleNames=ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(AlarmModule), ModuleNameEnum.InfraModuleNames)]
    public class AlarmModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        #region Public Methods and Operators

        [ImportingConstructor]
        public AlarmModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<AlarmView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<AlarmNavigationItemView>());

            this.Log().Debug("Alarm Module Initialized");
        }

        #endregion Public Methods and Operators
    }
}