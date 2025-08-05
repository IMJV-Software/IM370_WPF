// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipesModule.cs" company="">
//
// </copyright>
// <summary>
//   The Recipes module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes
{
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.Practices.ServiceLocation;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Initialization;
    using MitLib.Modules.Recipes.Views;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     The Recipes module.
    /// </summary>
    //[Priority(10)]
    //[ModuleExport(typeof(RecipesModule), InitializationMode = InitializationMode.OnDemand)]
    [CustomModuleExport(typeof(RecipesModule), ModuleNameEnum.InfraModuleNames)]
    public class RecipesModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;

        [ImportingConstructor]
        public RecipesModule(IRegionManager regionManager, IServiceLocator serviceLocator)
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
            _regionManager.RegisterViewWithRegion(RegionNames.WorkspaceRegion, () => _serviceLocator.GetInstance<RecipesView>());
            _regionManager.RegisterViewWithRegion(RegionNames.NavigatorRegion, () => _serviceLocator.GetInstance<RecipesNavigationItemView>());
        }

        #endregion Public Methods and Operators
    }
}