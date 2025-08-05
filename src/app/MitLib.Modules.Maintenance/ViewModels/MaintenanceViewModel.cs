// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Maintenance view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.ViewModels
{
    using Events;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System;
    using System.ComponentModel.Composition;
    using System.Threading;
    using System.Windows.Input;
    using System.Timers;

    [Export]
    public class MaintenanceViewModel : ViewModelBase, IActiveAware, INavigationAware
    {
        private IEventAggregator m_eventAggregator;
        private IMachineService m_machineService;

        private bool m_isActive;
        private string m_strNavigateActivePage;

        #region Constructors and Destructors

        [ImportingConstructor]
        public MaintenanceViewModel(IEventAggregator eventAggregator, IMachineService _machineService)
        {
            m_eventAggregator = eventAggregator;
            m_machineService = _machineService;
            cmdLoadPage = new DelegateCommand(OnLoadPage);
            cmdUnLoadPage = new DelegateCommand(OnUnloadPage);
        }
        #endregion Constructors and Destructors

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdUnLoadPage { get; set; }

        public event EventHandler IsActiveChanged;
        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
            }
        }

        private void OnLoadPage()
        {
            if (m_isActive)
            {
                UpdatePageActiveCtrl(true);
            }
            //
        }

        private void OnUnloadPage()
        {
            UpdatePageActiveCtrl(false);
        }

        /// <summary>
        /// update page active / inactive states control
        /// </summary>
        /// <param name="bActive"></param>
        private void UpdatePageActiveCtrl(bool bActive)
        {
            // SetMaintenanceMode()
            m_machineService.SendString(bActive
                                        ? StringMessageConstData.MC_MAINTENANCEMODE
                                        : StringMessageConstData.MC_MAINTENANCEMODE_RESET);

            // publish MaintenanceView Activation / Deactivation
            m_eventAggregator.GetEvent<MaintenancePageActiveEvent>().Publish(bActive);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="navigationContext"></param>
        /// <returns></returns>
        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            // Add condition to filter OnNavigatedTo() execution
            return (m_strNavigateActivePage == null);
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            Console.WriteLine("OnNavigatedFrom()");

            if (navigationContext.Uri.OriginalString != m_strNavigateActivePage)
            {
                // navigated away from MaintenanceView
                Console.WriteLine("OnNavigatedFrom() : Leave the MaintenanceView Page");
                m_strNavigateActivePage = null;
            }
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            Console.WriteLine("OnNavigatedTo() : Entering the Page");

            //"MaintenanceView""
            // IsNavigationTarget() handle the conditioning
            //if (m_strNavigateActivePage == null)
            {
                m_strNavigateActivePage = navigationContext.Uri.OriginalString;
//                m_bPageNavigated = true;
            }
        }
    }
}