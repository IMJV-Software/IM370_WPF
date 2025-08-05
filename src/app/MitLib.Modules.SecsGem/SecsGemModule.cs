// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemModule.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The secs gem module.
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(SecsGemModule), DependsOnModuleNames = ModuleNames.InfraModuleNames)]
    [CustomModuleExport(typeof(SecsGemModule), ModuleNameEnum.InfraModuleNames)]
    public class SecsGemModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemModule"/> class.
        /// </summary>
        /// <param name="secsgemService">
        /// The secsgem service.
        /// </param>
        [ImportingConstructor]
        public SecsGemModule(ISecsGemService secsgemService, ISecsGemHandlerService secsgemhandlerService, IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;

            //IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);
            //bool bSecsgemAutoConnect = configinifile.GetBool("SECSGEM", "AutoConnect", "0");
            //if (!bSecsgemAutoConnect)
            //{
            //    return;
            //}
            //secsgemService.Start();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<SecsGemMainModeView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<SecsGemNavigationItemView>());
            //_regionManager.RegisterViewWithRegion(RegionNames.SecsGemRegion, () => _serviceLocator.GetInstance<SecsGemStateView>());
        }

        #endregion Public Methods and Operators
    }
}