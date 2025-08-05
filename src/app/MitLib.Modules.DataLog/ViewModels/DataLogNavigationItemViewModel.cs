// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataNavigationItemViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   TODO: Update summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;

namespace MitLib.Modules.DataLog.ViewModels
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
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.Models;

    /// <summary>
    /// The DataLogNavigationItemViewModel
    /// </summary>
    [Export]
    public class DataLogNavigationItemViewModel : ViewModelBase
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public DataLogNavigationItemViewModel(IRegionManager regionManager, IEventAggregator _eventAggregator,
            IMachineDataService<ClusterWaferDto> _clusterwaferervice, 
            IMachineDataService<SecurityLevelDto> _securityservice,
            IPackageHandler _packageHandler)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            this.regionManager = regionManager;
            this.eventAggregator = _eventAggregator;
            packageHandler = _packageHandler;
            this.clusterwaferervice = _clusterwaferervice;

            AssignEvents();

            IsEnabled = true;
            IsAccessRight = true;
        }

        #endregion Constructors and Destructors

        #region Fields

        /// <summary>
        /// clusterwaferervice
        /// </summary>
        private readonly IMachineDataService<ClusterWaferDto> clusterwaferervice;
        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        /// The region manager.
        /// </summary>
        private readonly IRegionManager regionManager;

        private readonly IPackageHandler packageHandler;

        //private IniFile inifile = new IniFile(IniConstData.RUNTIME_INI);

        ///// <summary>
        ///// Running package name
        ///// </summary>
        //private string PackageLoadedName = ""; //Jannex

        #endregion Fields

        #region Public Properties

        /// <summary>
        /// Enable button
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
        /// Security Data List
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        /// <summary>
        /// Gets the show alarm view command.
        /// </summary>
        public ICommand ShowDataLogViewCommand
        {
            get { return GetValue(() => ShowDataLogViewCommand); }
            set { SetValue(() => ShowDataLogViewCommand, value); }
        }

        /// <summary>
        /// Is Nav Button Check
        /// </summary>
        public bool IsChecked
        {
            get { return GetValue(() => IsChecked); }
            set { SetValue(() => IsChecked, value); }
        }

        #endregion Public Properties

        #region Private Methods

        //Commands
        /// <summary>
        /// The show data log view.
        /// </summary>
        private void OnShowDataLogViewCommand()
        {
            if (!IsAccessRight)
            {
                MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                messagebox.ShowDialog();
                return;
            }
            this.eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Publish(GetLoadedPackageData());
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("DatalogView", UriKind.Relative));
        }

        /// <summary>
        /// User Log event
        /// </summary>
        /// <param name="sublist"></param>
        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            SecurityList = Datalist.Item3;
            int i = SecurityList.FindIndex(x => x.PageName == SecurityLevelPage.Datalog_Page);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SecurityList[i].SecurityLevel)
            {
                IsAccessRight = false;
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

        /// <summary>
        /// On navigated event
        /// </summary>
        /// <param name="subViewUri"></param>
        private void OnNavigated(string subViewUri)
        {
            IsChecked = true;
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("DatalogView", UriKind.Relative));
            this.regionManager.RequestNavigate(RegionNames.DatalogMainRegion, new Uri(subViewUri, UriKind.Relative));
        }

        /// <summary>
        /// Package loaded event
        /// </summary>
        /// <param name="packageData"></param>
        private void OnPackageLoaded(object packageData)
        {
            this.eventAggregator.GetEvent<DataLogLoadedPackageDisplayEvent>().Publish(GetLoadedPackageData());
        }
        /// <summary>
        /// GetPackageData
        /// </summary>
        /// <returns></returns>
        private object GetLoadedPackageData()
        {
            PackageData loadPackageData = packageHandler.GetPackageData() as PackageData; 
            // add in cluster data
            if (RunTimeData.IsClusterWaferEnable())
            {
                var clusterlist = this.clusterwaferervice.FindSome("Package Name", loadPackageData.Name);
                loadPackageData.Clusterdata = null;
                if ((clusterlist.Count > 0) && (clusterlist[0].NumOfGroup > 0) && RunTimeData.IsClusterWaferEnable())
                {
                    loadPackageData.Clusterdata = clusterlist[0];
                }
            }

            return (object)loadPackageData;
        }
        //Others
        /// <summary>
        /// Assign Events
        /// </summary>
        private void AssignEvents()
        {
            this.ShowDataLogViewCommand = new DelegateCommand(this.OnShowDataLogViewCommand);
            this.eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Subscribe(OnNavigated, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<PackageLoadedEvent>().Subscribe(OnPackageLoaded, ThreadOption.UIThread);
        }

        #endregion Private Methods
    }
}
