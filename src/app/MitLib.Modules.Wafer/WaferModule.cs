// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Wafer module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Modules.Wafer.Views;
    using System;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Wafer Module
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(WaferModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(WaferModule), ModuleNameEnum.InfraModuleNames)]
    public class WaferModule : IModule
    {
        private IEventAggregator eventAggregator { get; set; }
        private readonly IRegionManager regionManager;
        private readonly IServiceLocator serviceLocator;

        [ImportingConstructor]
        public WaferModule(IEventAggregator _eventAggregator, IRegionManager _regionManager, IServiceLocator _serviceLocator)
        {
            this.regionManager = _regionManager;
            this.eventAggregator = _eventAggregator;
            this.serviceLocator = _serviceLocator;
            this.eventAggregator.GetEvent<MachineWaferMapLoadedEvent>().Subscribe(this.OnShowWaferMapPage, ThreadOption.UIThread);
        }

        public void OnShowWaferMapPage(Tuple<LoadFileInfo, int, bool> loadInfo)
        {
            this.regionManager.RequestNavigate(RegionNames.DatalogMainRegion, new Uri("DatalogWaferMapView", UriKind.Relative));
        }

        public void Initialize()
        {
            regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => serviceLocator.GetInstance<WaferMapView>());
            regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => serviceLocator.GetInstance<ULTMapBatchConversionView>());
        }
    }
}