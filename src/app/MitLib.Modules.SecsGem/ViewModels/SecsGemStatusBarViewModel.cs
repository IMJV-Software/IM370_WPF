using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Behavior;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Modules.SecsGem.Data;
using MitLib.Modules.SecsGem.Events;
using MitLib.Modules.SecsGem.Interfaces;
using MitLib.UserInterface.CustomGroupedComponents.SecsGem.UIObjectDataClasses;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace MitLib.Modules.SecsGem.ViewModels
{
    [Export]
    public class SecsGemStatusBarViewModel : ViewModelBase
    {
        private static bool bFirstTime = true;
        private IEventAggregator m_eventAggregator;
        private ISecsGemService m_secsGemService;
        private readonly EnumMapper<SGControlStateEnum> controlStateMapper = new EnumMapper<SGControlStateEnum>();
        private readonly EnumMapper<SGSpoolStateEnum> spoolStateMapper = new EnumMapper<SGSpoolStateEnum>();
        private readonly EnumMapper<SGLinkStateEnum> linkStateMapper = new EnumMapper<SGLinkStateEnum>();
        private readonly EnumMapper<SGE10StateEnum> e10StateMapper = new EnumMapper<SGE10StateEnum>();
        private readonly EnumMapper<SGHandlerLinkStateEnum> handlerStateMapper = new EnumMapper<SGHandlerLinkStateEnum>();
        private readonly EnumMapper<SGMainModeEnum> mainModeStateMapper = new EnumMapper<SGMainModeEnum>();

        [ImportingConstructor]
        public SecsGemStatusBarViewModel(IEventAggregator eventAggregator, ISecsGemService secsGemService)
        {
            m_eventAggregator = eventAggregator;
            m_secsGemService = secsGemService;
            m_eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemControlStateEvent>().Subscribe(OnControlStateChange, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemLinkStateEvent>().Subscribe(this.OnLinkStateChange, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemSpoolStateEvent>().Subscribe(this.OnSpoolStateChange, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemE10StateEvent>().Subscribe(this.OnE10StateChange, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemConnectedEvent>().Subscribe(this.OnHandlerLinkState, ThreadOption.UIThread);
            m_eventAggregator.GetEvent<SecsGemModeChangedEvent>().Subscribe(this.OnMainModeChange, ThreadOption.UIThread);
        }

        public MainStatusBarData MainStatusBarData
        {
            get { return (GetValue(() => MainStatusBarData)); }
            set { SetValue(() => MainStatusBarData, value); }
        }

        private void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist) // Put in Initialization Done
        {
            InitializeData();
        }

        private void InitializeData()
        {
            if (!bFirstTime)
            {
                return;
            }
            bFirstTime = false;

            MainStatusBarData = new MainStatusBarData();
            string controlStatus = controlStateMapper.StringValue(m_secsGemService.ControlState);
            MainStatusBarData.ControlLedCheckBoxData.ToolTipContent = controlStatus;
            MainStatusBarData.ControlLedCheckBoxData.DisplayName = "Control: " + controlStatus;
            MainStatusBarData.ControlLedCheckBoxData.LedColor = controlStateMapper.BrushValue(m_secsGemService.ControlState);

            string linkStatus = linkStateMapper.StringValue(m_secsGemService.LinkState);
            MainStatusBarData.LinkLedCheckBoxData.ToolTipContent = linkStatus;
            MainStatusBarData.LinkLedCheckBoxData.DisplayName = "Link: " + linkStatus;
            MainStatusBarData.LinkLedCheckBoxData.LedColor = linkStateMapper.BrushValue(m_secsGemService.LinkState);

            string spoolStatus = spoolStateMapper.StringValue(m_secsGemService.SpoolState);
            MainStatusBarData.SpoolLedCheckBoxData.ToolTipContent = spoolStatus;
            MainStatusBarData.SpoolLedCheckBoxData.DisplayName = "Spool: " + spoolStatus;
            MainStatusBarData.SpoolLedCheckBoxData.LedColor = spoolStateMapper.BrushValue(m_secsGemService.SpoolState);

            string e10Status = e10StateMapper.StringValue(m_secsGemService.E10State);
            MainStatusBarData.E10LedCheckBoxData.ToolTipContent = e10Status;
            MainStatusBarData.E10LedCheckBoxData.DisplayName = "E10: " + e10Status;
            MainStatusBarData.E10LedCheckBoxData.LedColor = e10StateMapper.BrushValue(m_secsGemService.E10State);

            string handlerStatus = handlerStateMapper.StringValue(m_secsGemService.HanderLinkState);
            MainStatusBarData.HandlerLedCheckBoxData.ToolTipContent = handlerStatus;
            MainStatusBarData.HandlerLedCheckBoxData.DisplayName = "Handler: " + handlerStatus;
            MainStatusBarData.HandlerLedCheckBoxData.LedColor = handlerStateMapper.BrushValue(m_secsGemService.HanderLinkState);

            MainStatusBarData.Mode = mainModeStateMapper.StringValue(SGMainModeEnum.NOMATERIAL);
        }

        public void OnControlStateChange(SGControlStateEnum enumControl)
        {
            string controlStatus = controlStateMapper.StringValue(m_secsGemService.ControlState);
            MainStatusBarData.ControlLedCheckBoxData.ToolTipContent = controlStatus;
            MainStatusBarData.ControlLedCheckBoxData.DisplayName = "Control: " + controlStatus;
            MainStatusBarData.ControlLedCheckBoxData.LedColor = controlStateMapper.BrushValue(m_secsGemService.ControlState);
        }

        public void OnLinkStateChange(SGLinkStateEnum enumLink)
        {
            string linkStatus = linkStateMapper.StringValue(m_secsGemService.LinkState);
            MainStatusBarData.LinkLedCheckBoxData.ToolTipContent = linkStatus;
            MainStatusBarData.LinkLedCheckBoxData.DisplayName = "Link: " + linkStatus;
            MainStatusBarData.LinkLedCheckBoxData.LedColor = linkStateMapper.BrushValue(m_secsGemService.LinkState);
        }

        public void OnSpoolStateChange(SGSpoolStateEnum enumSpool)
        {
            string spoolStatus = spoolStateMapper.StringValue(m_secsGemService.SpoolState);
            MainStatusBarData.SpoolLedCheckBoxData.ToolTipContent = spoolStatus;
            MainStatusBarData.SpoolLedCheckBoxData.DisplayName = "Spool: " + spoolStatus;
            MainStatusBarData.SpoolLedCheckBoxData.LedColor = spoolStateMapper.BrushValue(m_secsGemService.SpoolState);
        }

        public void OnE10StateChange(SGE10StateEnum enumE10)
        {
            string e10Status = e10StateMapper.StringValue(m_secsGemService.E10State);
            MainStatusBarData.E10LedCheckBoxData.ToolTipContent = e10Status;
            MainStatusBarData.E10LedCheckBoxData.DisplayName = "E10: " + e10Status;
            MainStatusBarData.E10LedCheckBoxData.LedColor = e10StateMapper.BrushValue(m_secsGemService.E10State);
        }

        public void OnHandlerLinkState(SGHandlerLinkStateEnum enumHandlerLink)
        {
            string handlerStatus = handlerStateMapper.StringValue(m_secsGemService.HanderLinkState);
            MainStatusBarData.HandlerLedCheckBoxData.ToolTipContent = handlerStatus;
            MainStatusBarData.HandlerLedCheckBoxData.DisplayName = "Handler: " + handlerStatus;
            MainStatusBarData.HandlerLedCheckBoxData.LedColor = handlerStateMapper.BrushValue(m_secsGemService.HanderLinkState);
        }

        public void OnMainModeChange(SGMainModeEnum enumMainMode)
        {
            MainStatusBarData.Mode = mainModeStateMapper.StringValue(enumMainMode);
        }
    }
}