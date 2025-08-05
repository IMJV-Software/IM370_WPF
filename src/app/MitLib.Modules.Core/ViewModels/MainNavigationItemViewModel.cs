namespace MitLib.Modules.Core.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using System;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;

    [Export]
    public class MainNavigationItemViewModel : ViewModelBase
    {
        private readonly IRegionManager regionManager;
        private readonly ICommand showMainViewCommand;
        private readonly IEventAggregator m_eventAggregator;

        private IniFile runtimeIni = new IniFile(IniConstData.RUNTIME_INI);


        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public MainNavigationItemViewModel(IEventAggregator eventAggregator, IRegionManager regionManager)
        {
            this.regionManager = regionManager;
            m_eventAggregator = eventAggregator;
            this.showMainViewCommand = new DelegateCommand(this.ShowMainView);
            m_eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<OperatorProcessEvent>().Subscribe(OnDisableButton, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SetupTaskOperationEvent>().Subscribe(OnSetupTaskOperation, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<MachineStartRunEvent>().Subscribe(OnMachineRun, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<HomeNavigatedEvent>().Subscribe(OnNavigated, ThreadOption.UIThread);
            isenabled = true;
            isSetupTaskInProgress = false;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Enable button
        /// </summary>
        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        public bool ischecked
        {
            get { return GetValue(() => ischecked); }
            set { SetValue(() => ischecked, value); }
        }

        public bool isSetupTaskInProgress
        {
            get { return GetValue(() => isSetupTaskInProgress); }
            set { SetValue(() => isSetupTaskInProgress, value); }
        }

        /// <summary>
        /// Gets the show alarm view command.
        /// </summary>
        public ICommand ShowMainViewCommand
        {
            get
            {
                return this.showMainViewCommand;
            }
        }

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// The show Main view.
        /// </summary>
        private void ShowMainView()
        {
            this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
        }

        private void OnMachineRun(string str)
        {
            // Yik : conflict with Operator SubProcess flow as this keep switch to MainView instead of Datalog view
            // change back to datalog view as the Tip Checking process is on this page
            //this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("MainView", UriKind.Relative));
            //this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("DatalogView", UriKind.Relative));

            if (isSetupTaskInProgress)
            {
                // Setup Task Operation does not need to switch view
                // Whole navigation menu will be locked
            }
            else
            {
                if (isenabled)
                {
                    // only navigate if button enable
                    // eg. OperatorSubProcess mode

                    string strReportHandling = runtimeIni.GetString(IniConstData.RECIPE_INFO_SECTION_NAME, "Report Handler", "");
                    if (strReportHandling == "By Handler")
                        m_eventAggregator.GetEvent<NavigateToDatalogViewEvent>().Publish("DataLogWaferMapView");
                    else
                        ShowMainView();
                }
            }
        }

        /// <summary>
        /// NoMaterial Mode
        /// </summary>
        /// <param name="str"></param>
        public void OnDisableButton(bool bshow)
        {
            isenabled = !bshow;
            isSetupTaskInProgress = false;
        }

        public void OnNavigated(bool input)
        {
            ischecked = true;
        }

        public void OnSetupTaskOperation(bool bInProgress)
        {
            isenabled = !bInProgress;
            isSetupTaskInProgress = bInProgress;
        }

        #endregion Methods
    }
}