// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemStateViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem state view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Events;
    using MitLib.Modules.SecsGem.Interfaces;
    using System.ComponentModel.Composition;

    /// <summary>
    ///     The secs gem state view model.
    /// </summary>
    [Export]
    public class SecsGemStateViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        ///     The m_ secsgem service.
        /// </summary>
        private readonly ISecsGemService m_SecsgemService;

        /// <summary>
        ///     The control state mapper.
        /// </summary>
        private EnumMapper<SGControlStateEnum> ControlStateMapper = new EnumMapper<SGControlStateEnum>();

        /// <summary>
        ///     The e 10 state mapper.
        /// </summary>
        private EnumMapper<SGE10StateEnum> E10StateMapper = new EnumMapper<SGE10StateEnum>();

        /// <summary>
        ///     The handler link state mapper.
        /// </summary>
        private EnumMapper<SGHandlerLinkStateEnum> HandlerLinkStateMapper = new EnumMapper<SGHandlerLinkStateEnum>();

        /// <summary>
        ///     The link state mapper.
        /// </summary>
        private EnumMapper<SGLinkStateEnum> LinkStateMapper = new EnumMapper<SGLinkStateEnum>();

        /// <summary>
        ///     The spool state mapper.
        /// </summary>
        private EnumMapper<SGSpoolStateEnum> SpoolStateMapper = new EnumMapper<SGSpoolStateEnum>();

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemStateViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        /// <param name="machineService">
        /// The machine service.
        /// </param>
        [ImportingConstructor]
        public SecsGemStateViewModel(IEventAggregator _eventAggregator, ISecsGemService machineService)
        {
            this.m_SecsgemService = machineService;
            this.eventAggregator = _eventAggregator;

            this.eventAggregator.GetEvent<SecsGemControlStateEvent>().Subscribe(this.OnControlStateChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemSpoolStateEvent>().Subscribe(this.OnSpoolStateChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemE10StateEvent>().Subscribe(this.OnE10StateChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemModeChangedEvent>().Subscribe(this.OnMainModeChange, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<SecsGemStatePageVisibleEvent>().Subscribe(this.OnPageVisible, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(this.OnIntializationDone, ThreadOption.UIThread);
            IsPageExpanded = true;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Get and set Is Page Expended
        /// </summary>
        public bool IsPageExpanded
        {
            get
            {
                return this.GetValue(() => this.IsPageExpanded);
            }

            set
            {
                this.SetValue(() => this.IsPageExpanded, value);
            }
        }

        /// <summary>
        /// Get and set control state
        /// </summary>
        public SGControlStateEnum ControlState
        {
            get
            {
                return this.GetValue(() => this.ControlState);
            }

            set
            {
                this.SetValue(() => this.ControlState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the control state color.
        /// </summary>
        public string ControlStateColor
        {
            get
            {
                return this.GetValue(() => this.ControlStateColor);
            }

            set
            {
                this.SetValue(() => this.ControlStateColor, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e 10 state.
        /// </summary>
        public SGE10StateEnum E10State
        {
            get
            {
                return this.GetValue(() => this.E10State);
            }

            set
            {
                this.SetValue(() => this.E10State, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e 10 state color.
        /// </summary>
        public string E10StateColor
        {
            get
            {
                return this.GetValue(() => this.E10StateColor);
            }

            set
            {
                this.SetValue(() => this.E10StateColor, value);
            }
        }

        /// <summary>
        ///     Gets or sets the handler link state.
        /// </summary>
        public SGHandlerLinkStateEnum HandlerLinkState
        {
            get
            {
                return this.GetValue(() => this.HandlerLinkState);
            }

            set
            {
                this.SetValue(() => this.HandlerLinkState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the handler link state color.
        /// </summary>
        public string HandlerLinkStateColor
        {
            get
            {
                return this.GetValue(() => this.HandlerLinkStateColor);
            }

            set
            {
                this.SetValue(() => this.HandlerLinkStateColor, value);
            }
        }

        /// <summary>
        ///     Gets or sets the link state.
        /// </summary>
        public SGLinkStateEnum LinkState
        {
            get
            {
                return this.GetValue(() => this.LinkState);
            }

            set
            {
                this.SetValue(() => this.LinkState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the link state color.
        /// </summary>
        public string LinkStateColor
        {
            get
            {
                return this.GetValue(() => this.LinkStateColor);
            }

            set
            {
                this.SetValue(() => this.LinkStateColor, value);
            }
        }

        /// <summary>
        ///     Gets or sets the main mode state.
        /// </summary>
        public SGMainModeEnum MainModeState
        {
            get
            {
                return this.GetValue(() => this.MainModeState);
            }

            set
            {
                this.SetValue(() => this.MainModeState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the main mode state color.
        /// </summary>
        public string MainModeStateColor
        {
            get
            {
                return this.GetValue(() => this.MainModeStateColor);
            }

            set
            {
                this.SetValue(() => this.MainModeStateColor, value);
            }
        }

        /// <summary>
        ///     Gets or sets the spool state.
        /// </summary>
        public SGSpoolStateEnum SpoolState
        {
            get
            {
                return this.GetValue(() => this.SpoolState);
            }

            set
            {
                this.SetValue(() => this.SpoolState, value);
            }
        }

        /// <summary>
        ///     Gets or sets the spool state color.
        /// </summary>
        public string SpoolStateColor
        {
            get
            {
                return this.GetValue(() => this.SpoolStateColor);
            }

            set
            {
                this.SetValue(() => this.SpoolStateColor, value);
            }
        }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// control state change
        /// </summary>
        /// <param name="enumControl">
        /// </param>
        public void OnControlStateChange(SGControlStateEnum enumControl)
        {
            this.ControlState = enumControl;

            if ((enumControl == SGControlStateEnum.SG_OnlineLocal) || (enumControl == SGControlStateEnum.SG_OnlineRemote))
            {
                this.ControlStateColor = "Green";
            }
            else
            {
                this.ControlStateColor = "Red";
            }
        }

        /// <summary>
        /// E10 state change
        /// </summary>
        /// <param name="enumE10">
        /// </param>
        public void OnE10StateChange(SGE10StateEnum enumE10)
        {
            this.E10State = enumE10;
            switch (enumE10)
            {
                case SGE10StateEnum.SG_Standby:
                    {
                        this.E10StateColor = "Blue";
                        break;
                    }

                case SGE10StateEnum.SG_Productive:
                    {
                        this.E10StateColor = "Green";
                        break;
                    }

                case SGE10StateEnum.SG_Engineering:
                    {
                        this.E10StateColor = "Red";
                        break;
                    }

                case SGE10StateEnum.SG_NonScheduledTime:
                    {
                        this.E10StateColor = "Cyan";
                        break;
                    }

                case SGE10StateEnum.SG_ScheduledDownTime:
                    {
                        this.E10StateColor = "Blue";
                        break;
                    }

                case SGE10StateEnum.SG_UnscheduledDown:
                    {
                        this.E10StateColor = "Orange";
                        break;
                    }
            }
        }

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumHandlerLink">
        /// The enum Handler Link.
        /// </param>
        public void OnHandlerLinkState(SGHandlerLinkStateEnum enumHandlerLink)
        {
            this.HandlerLinkState = enumHandlerLink;
            if (enumHandlerLink == SGHandlerLinkStateEnum.SG_Connected)
            {
                this.HandlerLinkStateColor = "Green";
                if (this.MainModeState == SGMainModeEnum.NOMATERIAL)
                {
                    this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(true);
                }
            }
            else
            {
                this.HandlerLinkStateColor = "Red";
                OnMainModeChange(SGMainModeEnum.NOMATERIAL);
                this.eventAggregator.GetEvent<MachineSecsgemMainPageDisplayEvent>().Publish(false);
            }
        }

        /// <summary>
        /// Link state change
        /// </summary>
        /// <param name="enumLink">
        /// </param>
        public void OnLinkStateChange(SGLinkStateEnum enumLink)
        {
            this.LinkState = enumLink;
            if (enumLink == SGLinkStateEnum.SG_Communicating)
            {
                this.LinkStateColor = "Green";
            }
            else
            {
                this.LinkStateColor = "Red";
            }
        }

        /// <summary>
        /// The on main mode change.
        /// </summary>
        /// <param name="enumMainMode">
        /// The enum main mode.
        /// </param>
        public void OnMainModeChange(SGMainModeEnum enumMainMode)
        {
            this.MainModeState = enumMainMode;
            if (enumMainMode == SGMainModeEnum.PRODUCTION)
            {
                this.MainModeStateColor = "Green";
            }
            else if (enumMainMode == SGMainModeEnum.ENGINEERING)
            {
                this.MainModeStateColor = "Red";
            }
            else if (enumMainMode == SGMainModeEnum.SCHEDULED)
            {
                this.MainModeStateColor = "Blue";
            }
            else if (enumMainMode == SGMainModeEnum.NONSCHEDULED)
            {
                this.MainModeStateColor = "Cyan";
            }
            else if (enumMainMode == SGMainModeEnum.NOMATERIAL)
            {
                this.MainModeStateColor = "Magenta";
            }
        }

        /// <summary>
        /// The on spool state change.
        /// </summary>
        /// <param name="enumSpool">
        /// The enum spool.
        /// </param>
        public void OnSpoolStateChange(SGSpoolStateEnum enumSpool)
        {
            this.SpoolState = enumSpool;
            if (enumSpool == SGSpoolStateEnum.SG_SpoolInactive)
            {
                this.SpoolStateColor = "Green";
            }
            else
            {
                this.SpoolStateColor = "Red";
            }
        }

        /// <summary>
        /// OnPageVisible
        /// </summary>
        /// <param name="bvisible"></param>
        public void OnPageVisible(bool bvisible)
        {
            IsPageExpanded = bvisible;
        }

        public void OnIntializationDone(bool input)
        {
            this.OnControlStateChange(this.m_SecsgemService.ControlState);
            this.OnLinkStateChange(this.m_SecsgemService.LinkState);
            this.OnSpoolStateChange(this.m_SecsgemService.SpoolState);
            this.OnE10StateChange(this.m_SecsgemService.E10State);
            this.OnHandlerLinkState(this.m_SecsgemService.HanderLinkState);
            this.OnMainModeChange(SGMainModeEnum.NOMATERIAL);
        }

        #endregion Public Methods and Operators
    }
}