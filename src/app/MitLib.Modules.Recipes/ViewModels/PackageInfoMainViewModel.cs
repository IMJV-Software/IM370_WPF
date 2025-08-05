// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PackageInfoMainViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Package Info Main view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Recipes.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using System;
    using System.ComponentModel.Composition;

    [Export]
    public class PackageInfoMainViewModel : ViewModelBase
    {
        #region Fields

        private readonly IEventAggregator eventAggregator;

        private readonly IRegionManager regionManager;

        #endregion Fields

        /// <summary>
        ///     Gets the header info.
        /// </summary>

        #region Constructors and Destructors

        [ImportingConstructor]
        public PackageInfoMainViewModel(IEventAggregator _eventAggregator, IRegionManager _regionManager)
        {
            eventAggregator = _eventAggregator;
            regionManager = _regionManager;

            eventAggregator.GetEvent<NavigatedAwayFromRecipesEvent>().Subscribe(OnNavigatedAwayFromRecipes, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

        #region public methods and function

        private void OnNavigatedAwayFromRecipes(bool input)
        {
            this.regionManager.RequestNavigate(RecipesRegionNames.PackageMainViewRegion, new Uri("PackageMgmtView", UriKind.Relative));
        }

        #endregion public methods and function
    }
}