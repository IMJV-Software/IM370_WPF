// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemControlButtonViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem SecsGemControlButtonViewModel.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using MitLib.Modules.SecsGem.Services;
    using System.ComponentModel.Composition;
    using System.Windows.Input;

    /// <summary>
    ///     The secs gem control button view model.
    /// </summary>
    [Export]
    public class SecsGemControlButtonViewModel : ViewModelBase
    {
        #region Fields

        private bool bStartSecsgem = false;

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService m_SecsgemService;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemControlButtonViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="machineService">
        /// The machine service.
        /// </param>
        [ImportingConstructor]
        public SecsGemControlButtonViewModel(IEventAggregator eventAggregator, ISecsGemService machineService)
        {
            this.m_SecsgemService = machineService;
            this.StartClosedSecsGemCommand = new DelegateCommand(this.StartClosedSecsGem);
            this.GoLocalRemoteSecsGemCommand = new DelegateCommand(this.GoLocalRemoteSecsGem);
            this.DisableEnableCommand = new DelegateCommand(this.DisableEnableSecsGem);
            this.OnLineOffLineCommand = new DelegateCommand(this.OnLineOffLineSecsGem);

            this.OnControlStateChange(this.m_SecsgemService.ControlState);
            this.OnLinkStateChange(this.m_SecsgemService.LinkState);
            this.OnHandlerSecsgemConnected(SGHandlerLinkStateEnum.SG_NotConnected);

            eventAggregator.GetEvent<SecsGemControlStateEvent>().Subscribe(this.OnControlStateChange, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);
            eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerSecsgemConnected, ThreadOption.UIThread);
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the disable enable button text.
        /// </summary>
        public string DisableEnableButtonText
        {
            get
            {
                return this.GetValue(() => this.DisableEnableButtonText);
            }

            set
            {
                this.SetValue(() => this.DisableEnableButtonText, value);
            }
        }

        /// <summary>
        ///     Gets or sets the disable enable command.
        /// </summary>
        public ICommand DisableEnableCommand { get; set; }

        /// <summary>
        ///     Gets or sets the go local remote button text.
        /// </summary>
        public string GoLocalRemoteButtonText
        {
            get
            {
                return this.GetValue(() => this.GoLocalRemoteButtonText);
            }

            set
            {
                this.SetValue(() => this.GoLocalRemoteButtonText, value);
            }
        }

        /// <summary>
        ///     Gets or sets the go local remote secs gem command.
        /// </summary>
        public ICommand GoLocalRemoteSecsGemCommand { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is connected.
        /// </summary>
        public bool IsConnected
        {
            get
            {
                return this.GetValue(() => this.IsConnected);
            }

            set
            {
                this.SetValue(() => this.IsConnected, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is process done.
        /// </summary>
        public bool IsProcessDone
        {
            get
            {
                return this.GetValue(() => this.IsProcessDone);
            }

            set
            {
                this.SetValue(() => this.IsProcessDone, value);
            }
        }

        /// <summary>
        ///     Gets or sets the on line off line button text.
        /// </summary>
        public string OnLineOffLineButtonText
        {
            get
            {
                return this.GetValue(() => this.OnLineOffLineButtonText);
            }

            set
            {
                this.SetValue(() => this.OnLineOffLineButtonText, value);
            }
        }

        /// <summary>
        ///     Gets or sets the on line off line command.
        /// </summary>
        public ICommand OnLineOffLineCommand { get; set; }

        /// <summary>
        ///     Gets or sets the start closed button text.
        /// </summary>
        public string StartClosedButtonText
        {
            get
            {
                return this.GetValue(() => this.StartClosedButtonText);
            }

            set
            {
                this.SetValue(() => this.StartClosedButtonText, value);
            }
        }

        /// <summary>
        ///     Gets or sets the start closed secs gem command.
        /// </summary>
        public ICommand StartClosedSecsGemCommand { get; set; }

        /// <summary>
        ///     Gets or sets the _ control state.
        /// </summary>
        public SGControlStateEnum _ControlState { get; set; }

        /// <summary>
        ///     Gets or sets the _ link state.
        /// </summary>
        public SGLinkStateEnum _LinkState { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        ///     The disable enable secs gem.
        /// </summary>
        public void DisableEnableSecsGem()
        {
            if (this._LinkState == SGLinkStateEnum.SG_Disabled)
            {
                this.m_SecsgemService.SendEnableLink();
            }
            else
            {
                this.m_SecsgemService.SendDisableLink();
            }
        }

        /// <summary>
        ///     The go local remote secs gem.
        /// </summary>
        public void GoLocalRemoteSecsGem()
        {
            if (this._ControlState == SGControlStateEnum.SG_OnlineLocal)
            {
                this.m_SecsgemService.SendGoRemote();
            }
            else
            {
                this.m_SecsgemService.SendGoLocal();
            }
        }

        /// <summary>
        /// control state change
        /// </summary>
        /// <param name="enumControl">
        /// </param>
        public void OnControlStateChange(SGControlStateEnum enumControl)
        {
            this._ControlState = enumControl;
            if (enumControl == SGControlStateEnum.SG_OnlineLocal)
            {
                this.GoLocalRemoteButtonText = "Go Remote";
            }
            else
            {
                this.GoLocalRemoteButtonText = "Go Local";
            }

            if ((enumControl == SGControlStateEnum.SG_OnlineLocal) || (enumControl == SGControlStateEnum.SG_OnlineRemote))
            {
                this.OnLineOffLineButtonText = "Go Offline";
            }
            else
            {
                this.OnLineOffLineButtonText = "Go Online";
            }

            if (enumControl == SGControlStateEnum.SG_SecsGemOffline)
            {
                this.IsProcessDone = true;
            }
        }

        /// <summary>
        /// Secsgem and handler connection status
        /// </summary>
        /// <param name="handlerconnect"></param>
        public void OnHandlerSecsgemConnected(SGHandlerLinkStateEnum handlerconnect)
        {
            if (handlerconnect == SGHandlerLinkStateEnum.SG_Connected)
            {
                // secsgem application is running and connected, so can closed the secsgem applicatiion manually.
                this.StartClosedButtonText = "Closed";
                this.IsConnected = true;
                this.IsProcessDone = true;
                bStartSecsgem = false;
            }
            else
            {
                // secsgem application is not connectd, so can start and connect secsgem application manually.
                this.IsConnected = false;
                this.StartClosedButtonText = "Start";
                this.IsProcessDone = true;
                if (bStartSecsgem)
                {
                    bStartSecsgem = false;
                    MessageBoxView messagebox = new MessageBoxView("Fail to satrt TiSecsgem Application!");
                    messagebox.ShowDialog();
                }
            }
        }

        /// <summary>
        ///     The on line off line secs gem.
        /// </summary>
        public void OnLineOffLineSecsGem()
        {
            if ((this._ControlState == SGControlStateEnum.SG_OnlineLocal) || (this._ControlState == SGControlStateEnum.SG_OnlineRemote)
                || (this._ControlState == SGControlStateEnum.SG_HostOffline))
            {
                this.m_SecsgemService.SendGoOffline();
            }
            else
            {
                this.m_SecsgemService.SendGoOnline();
            }
        }

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumLink">
        /// </param>
        public void OnLinkStateChange(SGLinkStateEnum enumLink)
        {
            this._LinkState = enumLink;
            if (enumLink == SGLinkStateEnum.SG_Communicating)
            {
                this.DisableEnableButtonText = "Disable Link";
            }
            else
            {
                this.DisableEnableButtonText = "Enable Link";
            }
        }

        /// <summary>
        ///     button function
        /// </summary>
        public void StartClosedSecsGem()
        {
            bool bReturn = false;
            if (this.m_SecsgemService.IsConnected())
            {
                this.IsConnected = false;
                bReturn = this.m_SecsgemService.SendClosedSecsGemApplication();
                bStartSecsgem = false;
            }
            else
            {
                bReturn = this.m_SecsgemService.Start();
                bStartSecsgem = true;
            }

            if (bReturn)
            {
                this.IsProcessDone = false;
            }
        }

        #endregion Public Methods and Operators
    }
}