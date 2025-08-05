// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupNavigationItemViewModel.cs" company="">
//
// </copyright>
// <summary>
//   This ViewModel is responsible for using the RegionManager to navigate to the Setup Menu.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    /// <summary>
    ///     This ViewModel is responsible for using the RegionManager to navigate to the Setup Menu.
    /// </summary>
    [Export]
    public class SetupNavigationItemViewModel : ViewModelBase
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public SetupNavigationItemViewModel(IEventAggregator eventAggregator, IRegionManager regionManager, IMachineService _machineService, IMachineDataService<SecurityLevelDto> _securityservice/*, IMachineDataService<PackageInfoDto> _pkgService*/
            , IPackageHandler _packageHandler)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.regionManager = regionManager;
            this.machineService = _machineService;
            //m_pkgService = _pkgService; //Jannex
            this.packageHandler = _packageHandler;
            this.m_eventAggregator = eventAggregator;

            this.ShowSetupViewCommand = new DelegateCommand(OnShowSetupViewCommand);
            this.m_eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatusUpdated, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.m_eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            //this.m_eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeLoaded, ThreadOption.UIThread); //Jannex
            //this.m_eventAggregator.GetEvent<PackageParameterUpdateEvent>().Subscribe(OnPackageUpdate, ThreadOption.UIThread, false,IsLoadedPkg); //Jannex
            this.m_eventAggregator.GetEvent<PackageLoadedEvent>().Subscribe(OnPackageLoaded, ThreadOption.UIThread);

            this.IsEnabled = true;
            //IsAccessRight = true; //Jannex
        }

        #endregion Constructors and Destructors

        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        /// <summary>
        /// Send command to Handler
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        /// <summary>
        /// Event Aggregator
        /// </summary>
        private readonly IEventAggregator m_eventAggregator;

        /// <summary>
        /// Package handler
        /// </summary>
        private readonly IPackageHandler packageHandler;

        #endregion Fields

        #region Public Properties

        /// <summary>
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        /// <summary>
        /// Gets the show setup view command.
        /// </summary>
        public ICommand ShowSetupViewCommand { get; set; }

        /// <summary>
        /// Get and set enable
        /// </summary>
        public bool IsEnabled
        {
            get { return GetValue(() => IsEnabled); }
            set { SetValue(() => IsEnabled, value); }
        }

        /// <summary>
        /// User access right
        /// </summary>
        public bool IsAccessRight
        {
            get { return GetValue(() => IsAccessRight); }
            set { SetValue(() => IsAccessRight, value); }
        }

        /// <summary>
        /// Navigation Button Check boolean
        /// </summary>
        public bool IsChecked
        {
            get { return GetValue(() => IsChecked); }
            set { SetValue(() => IsChecked, value); }
        }

        #endregion Public Properties

        #region Methods

        //Commands
        /// <summary>
        /// Show setup button view command
        /// </summary>
        private void OnShowSetupViewCommand()
        {
            if (!IsAccessRight)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("SetupView", UriKind.Relative));
            //m_evengAggregator.GetEvent<SetupLoadedPackageDisplayEvent >().Publish(m_loadedPkg); //Jannex
        }

        //Events
        /// <summary>
        /// Package loaded event
        /// </summary>
        /// <param name="packageData"></param>
        private void OnPackageLoaded(object package)
        {
            m_eventAggregator.GetEvent<SetupLoadedPackageDisplayEvent>().Publish(package);
        }

        /// <summary>
        /// Runmode status updated event
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatusUpdated(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                IsEnabled = false;
            }
            else
            {
                IsEnabled = true;
            }
        }

        /// <summary>
        /// User Login event
        /// </summary>
        /// <param name="sublist"></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SecurityList = Datalist.Item3;
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Setup_Page);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SecurityList[i].SecurityLevel)
            {
                IsAccessRight = false;
                if (IsChecked)
                {
                    regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
                    m_eventAggregator.GetEvent<HomeNavigatedEvent>().Publish(true);
                }
            }
            else
            {
                IsAccessRight = true;
            }
        }

        /// <summary>
        /// NoMaterial Mode event
        /// </summary>
        /// <param name="str"></param>
        public void OnDisableButton(bool bshow)
        {
            IsEnabled = !bshow;
        }

        #endregion Methods
    }
}

#region MyRegion

//private string m_sLoadedPkgName; //Jannex

//private PackageInfoDto m_loadedPkg; //Jannex

//private IMachineDataService<PackageInfoDto> m_pkgService; //Jannex

//private bool IsLoadedPkg(PackageInfoDto pkgDto) //Jannex
//{
//    return pkgDto.PackageName == m_sLoadedPkgName;
//}

///// <summary>
///// To update running package.
///// REMARKS: trigger SetupLoadedPackageDisplayEvent only in ShowSetupView since no package data update inside Setup module.
///// </summary>
///// <param name="updatePkg"></param>
//private void OnPackageUpdate(PackageInfoDto updatePkg) //Jannex
//{
//    try
//    {
//        m_loadedPkg = updatePkg;
//    }
//    catch (Exception e)
//    {
//        this.Log().ErrorFormat("Setup PackageUpdate Exception: " + e);
//        throw;
//    }
//}

//private void OnRecipeLoaded(Tuple<string,string> recipeInfo) //Jannex
//{
//    m_sLoadedPkgName = recipeInfo.Item2;
//    m_loadedPkg = m_pkgService.Find(m_sLoadedPkgName);
//}

#endregion MyRegion