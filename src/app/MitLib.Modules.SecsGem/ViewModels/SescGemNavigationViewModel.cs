// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SescGemNavigationViewModel.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for SescGemNavigationViewModel.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Utility.IniFiles;
    using System;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    [Export]
    public class SescGemNavigationViewModel : ViewModelBase
    {
        #region Fields

        private bool bSecsgemDisable = true;

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        private readonly IRegionManager regionManager;
        private readonly ICommand showSescGemViewCommand;

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService secsGemService;

        #endregion Fields

        #region Public Properties

        /// <summary>
        ///
        /// </summary>
        public ICommand ShowSescGemViewCommand
        {
            get
            {
                return this.showSescGemViewCommand;
            }
        }

        /// <summary>
        /// Get and Set isenabled
        /// </summary>
        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        #endregion Public Properties

        #region Constructors and Destrcutors

        /// <summary>
        /// SescGem Navigation View Model
        /// </summary>
        /// <param name="eventAggregator"></param>
        /// <param name="regionManager"></param>
        [ImportingConstructor]
        public SescGemNavigationViewModel(IEventAggregator _eventAggregator, IRegionManager regionManager, ISecsGemService secsGemService)
        {
            this.secsGemService = secsGemService;
            this.eventAggregator = _eventAggregator;
            this.regionManager = regionManager;
            this.showSescGemViewCommand = new DelegateCommand(ShowSecsGemView);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Subscribe(OnSecsgemMainPage, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemEnableCommStatusEvent>().Subscribe(OnSecsGemEnableCommStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerSecsgemConnected, ThreadOption.UIThread);
            eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);

            isenabled = false;
        }

        private void OnInitializationDone(bool obj)
        {
            IniFile confinifile = new IniFile(IniConstData.CONFIG_INI);
            bool bSecsGemAutoConnect = confinifile.GetBool("SECSGEM", "AutoConnect", "0", true);
            if (bSecsGemAutoConnect)
            {
                OnSecsgemMainPage(true);
            }
        }

        #endregion Constructors and Destrcutors

        #region public  Methods

        public void ShowSecsGemView()
        {
            this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(true);
        }

        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if (bSecsgemDisable)
            {
                isenabled = false;
                return;
            }
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                isenabled = false;
            }
            else
            {
                isenabled = true;
            }
        }

        /// <summary>
        /// OnSecsgemMainPage
        /// </summary>
        /// <param name="str"></param>
        public void OnSecsgemMainPage(bool bshow)
        {
            if (bshow && isenabled)
            {
                this.secsGemService.SendMainMode(SGMainModeEnum.NOMATERIAL);
                this.regionManager.RequestNavigate(RegionNames.WorkspaceRegion, new Uri("SecsGemMainModeView", UriKind.Relative));
            }
        }

        /// <summary>
        /// Secsgrem Enable communication status
        /// </summary>
        /// <param name="isconnect"></param>
        private void OnSecsGemEnableCommStatus(Tuple<bool, bool> secsgedata)
        {
            bSecsgemDisable = secsgedata.Item2;
            isenabled = !bSecsgemDisable;
        }

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumHandlerLink">
        /// The enum Handler Link.
        /// </param>
        public void OnHandlerSecsgemConnected(SGHandlerLinkStateEnum enumHandlerLink)
        {
            if (enumHandlerLink == SGHandlerLinkStateEnum.SG_Connected)
            {
                OnSecsgemMainPage(true);
            }
        }

        #endregion public  Methods
    }
}