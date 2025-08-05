// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ExportImportService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ExportImportService
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.Services
{
    using Maintenance.Data;
    using Maintenance.Events;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Core.Interfaces;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Timers;

    /// <summary>
    /// Defines the <see cref="OutputMotorStateChangeService" />
    /// </summary>
    [Export(typeof(IOutputMotorStateChangeService))]
    public class OutputMotorStateChangeService : IOutputMotorStateChangeService
    {
        #region Fields & Constant

        #region Private Fields

        private List<MotorStatus> stopmotorstatuslist = new List<MotorStatus>();

        private List<MotorStatus> currentmotorstatuslist = new List<MotorStatus>();

        private List<OutputStatus> stopoutputstatuslist = new List<OutputStatus>();

        private List<OutputStatus> currentoutputstatuslist = new List<OutputStatus>();

        private IniFile guiIni = new IniFile(IniConstData.GUIDLL_INI);

        private RunModeEnum RunMode = RunModeEnum.MCIDLE;

        /// <summary>
        /// Position service
        /// </summary>
        private readonly IMachineDataService<MotorDto> posservice;

        /// <summary>
        /// Sub Position service
        /// </summary>
        private readonly IMachineDataService<MotorSubFieldDto> subposservice;

        private bool m_isMaintenancePageOn = false;

        private List<string> m_enableCheckOPNames = new List<string>();

        private IMachineDataService<IOOutputDto> m_opService;

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        /// <summary>
        /// OutputMotorStateChangeService
        /// </summary>
        /// <param name="_eventAggregator"></param>
        [ImportingConstructor]
        public OutputMotorStateChangeService(IEventAggregator _eventAggregator, IMachineDataService<MotorSubFieldDto> _subposservice, IMachineDataService<MotorDto> _posservice, IMachineDataService<IOOutputDto> _opService)
        {
            subposservice = _subposservice;
            posservice = _posservice;
            m_opService = _opService;
            eventAggregator = _eventAggregator;
            eventAggregator.GetEvent<MMFMotorStatusEvent>().Subscribe(OnMotorStatusUpdate, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFOutputStatusEvent>().Subscribe(OnOutputStatusUpdate, ThreadOption.UIThread);
            eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            eventAggregator.GetEvent<MaintenancePageActiveEvent>().Subscribe(OnMaintenancePageActive, ThreadOption.UIThread);

            m_enableCheckOPNames = GetEnableCheckOutputList();
        }

        #endregion Constructor & Destructor

        #region Private Methods

        private List<string> GetEnableCheckOutputList()
        {
            List<string> opNames = new List<string>();

            IList<IOOutputDto> opList = m_opService.FindAll();
            foreach (IOOutputDto op in opList)
            {
                if (op.EnableCheck == "True")
                    opNames.Add(op.OutputName);
            }
            return opNames;
        }

        /// <summary>
        /// update in put status from MMF
        /// </summary>
        /// <param name="outputlist">The outputlist<see cref="List{OutputStatus}"/></param>
        private void OnOutputStatusUpdate(List<OutputStatus> outputlist)
        {
            if (isUpdateState())
            {
                currentoutputstatuslist = outputlist;
            }
            else
            {
                currentoutputstatuslist.Clear();
            }
        }

        /// <summary>
        /// allowable mc states to capture outputs state
        /// </summary>
        /// <returns></returns>
        private bool isUpdateState()
        {
            // these are the state where user can activate the maintenance Page
            // while in operation
            return (RunMode == RunModeEnum.MCSTOPRUN)
                || (RunMode == RunModeEnum.MCSTOPINI)
                || (RunMode == RunModeEnum.MCINITIALIZED)
                || (RunMode == RunModeEnum.MCINITERROR) 
                || (RunMode == RunModeEnum.MCRUNJAM);

        }
        /// <summary>
        /// The OnMaintenancePageActive
        /// </summary>
        /// <param name="isActive">The isActive<see cref="bool"/></param>
        private void OnMaintenancePageActive(bool isActive)
        {
            m_isMaintenancePageOn = isActive;
            //
            if (isActive)
            {
                // Setup One-Shot timer to capture McStop States
                System.Timers.Timer myTimer = new System.Timers.Timer();
                myTimer.Elapsed += new ElapsedEventHandler(OnCaptureStates);
                myTimer.Interval = 800; // dwell 800ms to allow shm to refresh dio / motor status
                myTimer.AutoReset = false;
                myTimer.Enabled = true;
            }
            //
        }

        /// On Timer
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public void OnCaptureStates(Object source, ElapsedEventArgs e)
        {
            // add capture outputs state handling here
            Console.WriteLine("OnCaptureStates()");

            // Lock-in McStop Outputs & Motors States
            CaptureMcStopList();
        }

        /// <summary>
        /// Get Run mode Status
        /// </summary>
        /// <param name="runmode"></param>
        private void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
        }

        /// <summary>
        /// OnMotorStatusUpdate
        /// </summary>
        /// <param name="motorstatuslist"></param>
        private void OnMotorStatusUpdate(List<MotorStatus> motorstatuslist)
        {
            if (isUpdateState())
            {
                currentmotorstatuslist = motorstatuslist;
            }
            else
            {
                currentmotorstatuslist.Clear();
            }
        }

        /// <summary>
        /// Capture McStop Tracking List
        /// </summary>
        private void CaptureMcStopList()
        {
            if (stopoutputstatuslist.Count == 0
                || stopmotorstatuslist.Count == 0)
            {
                // Not yet capture. Capture the state now
                stopoutputstatuslist = currentoutputstatuslist;
                stopmotorstatuslist = currentmotorstatuslist;
            }
        }

        /// <summary>
        /// Reset McStop Tracking List
        /// </summary>
        public void ResetMcStopList()
        {
            stopmotorstatuslist.Clear();
            stopoutputstatuslist.Clear();
        }

        /// <summary>
        /// Check motor position change and show message.
        /// </summary>
        /// <returns>The <see cref="List{MotorOutputChangeData}"/></returns>
        private int CheckMotorPositionChange(ref List<MotorOutputChangeData> changeposmotorlist)
        {
            if (stopmotorstatuslist.Count == 0)
            {
                return 0;
            }

            int nMismatchCnt = 0;
            foreach (MotorStatus motorsatus in currentmotorstatuslist)
            {
                int index = stopmotorstatuslist.FindIndex(x => x.GetMotorName() == motorsatus.GetMotorName());
                if (index >= 0)
                {
                    bool bupdateadata = false;
                    MotorOutputChangeData mpos = new MotorOutputChangeData();
                    mpos.MotorOutputName = "";
                    mpos.PreviosPosName = "";
                    mpos.PreviousOnOffStatus = "";
                    if (stopmotorstatuslist[index].MtrCurPos != motorsatus.MtrCurPos)
                    {
                        mpos.MotorOutputName = motorsatus.GetMotorName();
                        mpos.PreviosPosName = GetMotorPosName(mpos.MotorOutputName, stopmotorstatuslist[index].MtrCurPos);
                        bupdateadata = true;
                    }
                    if (stopmotorstatuslist[index].MtrCurOnOff != motorsatus.MtrCurOnOff)
                    {
                        mpos.MotorOutputName = motorsatus.GetMotorName();
                        mpos.PreviousOnOffStatus = stopmotorstatuslist[index].MtrCurOnOff == 1 ? "ON" : "OFF";
                        bupdateadata = true;
                    }
                    if (bupdateadata)
                    {
                        bupdateadata = false;
                        changeposmotorlist.Add(mpos);
                        nMismatchCnt++;
                    }
                }
            }

            return nMismatchCnt;
        }

        /// <summary>
        /// update data for sub position
        /// </summary>
        /// <param name="MotorName">The MotorName<see cref="string"/></param>
        /// <param name="iPos">The iPos<see cref="int"/></param>
        /// <returns>The <see cref="string"/></returns>
        private string GetMotorPosName(string MotorName, int iPos)
        {
            List<string> PositionName = new List<string>();
            var motorposlist1 = posservice.FindSome("Motor Name", MotorName);
            var motorposlist = motorposlist1.OrderBy(MotorDto => MotorDto.ID).ToList();
            if ((motorposlist.Count == 0) || (iPos <= 0))
            {
                return "";
            }
            foreach (MotorDto motorpos in motorposlist)
            {
                PositionName.Add(motorpos.PositionName);
                var subposlist1 = subposservice.FindSome("Position Name", motorpos.PositionName);
                var subposlist = subposlist1.OrderBy(MotorSubFieldDto => MotorSubFieldDto.ID).ToList();
                if (subposlist.Count > 0)
                {
                    foreach (MotorSubFieldDto subpos in subposlist)
                    {
                        PositionName.Add(subpos.SubFieldPosName);
                    }
                }
            }
            //
            if (PositionName.Count == 0
                || iPos > PositionName.Count)
            {
                return "";
            }
            //
            return PositionName[iPos - 1];
        }

        /// <summary>
        /// Check motor position change and show message.
        /// </summary>
        /// <param name="datalist">The datalist<see cref="List{MotorOutputChangeData}"/></param>
        /// <returns>The <see cref="List{MotorOutputChangeData}"/></returns>
        private int CheckOutputChange(ref List<MotorOutputChangeData> datalist)
        {
            if (stopoutputstatuslist.Count == 0)
                return 0;

            int nMisMatchCnt = 0;
            foreach (OutputStatus outputsatus in currentoutputstatuslist)
            {
                if (m_enableCheckOPNames.Contains(outputsatus.GetOutputName()))
                {
                    int index = stopoutputstatuslist.FindIndex(x => x.GetOutputName() == outputsatus.GetOutputName());
                    if (index >= 0)
                    {
                        MotorOutputChangeData mpos = new MotorOutputChangeData();
                        mpos.MotorOutputName = "";
                        mpos.PreviosPosName = "";
                        mpos.PreviousOnOffStatus = "";

                        if (stopoutputstatuslist[index].Status != outputsatus.Status)
                        {
                            mpos.MotorOutputName = outputsatus.GetOutputName();
                            mpos.PreviousOnOffStatus = stopoutputstatuslist[index].Status == 1 ? "ON" : "OFF";
                            datalist.Add(mpos);
                            //
                            nMisMatchCnt++;
                        }
                    }
                }
            }
            //
            return nMisMatchCnt;
        }

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// The CheckOpMtrStateChange
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        public bool CheckOpMtrStateChange()
        {
            List<MotorOutputChangeData> motorposchangelist = new List<MotorOutputChangeData>();

            int nCount = CheckMotorPositionChange(ref motorposchangelist);
            nCount += CheckOutputChange(ref motorposchangelist);

            if (nCount == 0)
            {
                ResetMcStopList();
                // No Mismatch
                return true;
            }
            //
            string displaymsg = "";
            int nMisMatchCnt = 0;
            for (int i = 0; i < motorposchangelist.Count; i++)
            {
                if (motorposchangelist[i].MotorOutputName != "")
                {
                    if (motorposchangelist[i].PreviosPosName != "")
                    {
                        displaymsg += String.Format("({0}) Please Move [{1}] Back to {2} position!\n", ++nMisMatchCnt,
                                           motorposchangelist[i].MotorOutputName, motorposchangelist[i].PreviosPosName);
                    }
                    else if (motorposchangelist[i].PreviousOnOffStatus != "")
                    {
                        displaymsg += String.Format("({0}) Please Turn [{1}] {2}!\n", ++nMisMatchCnt,
                                            motorposchangelist[i].PreviousOnOffStatus, motorposchangelist[i].MotorOutputName);
                    }
                }
            }
            // check error message;
            if (nMisMatchCnt == 0)
            {
                ResetMcStopList();
                // No Mismatch
                return true;
            }
            //
            MessageBoxView msgbox = new MessageBoxView(displaymsg);
            msgbox.ShowDialog();
            // When this setting is true we always return false to make sure the operator moves everything back
            // before we continue
            bool bAlwaysStopOnChanged = (guiIni.GetString("Maintenance", "AlwaysStopOnStateChange", "FALSE", true)) == "TRUE" ? true : false;

            if (bAlwaysStopOnChanged)
            {
                return false;
            }

            ResetMcStopList();
            return true;
        }

        #endregion Public Methods

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }
    }

    /// <summary>
    /// Motor position change class
    /// </summary>
    public class MotorOutputChangeData
    {
        #region Constructor & Destructor

        public MotorOutputChangeData()
        {
            MotorOutputName = "";
            PreviosPosName = "";
            PreviousOnOffStatus = "";
        }

        #endregion Constructor & Destructor

        public string MotorOutputName;

        public string PreviosPosName;

        public string PreviousOnOffStatus;
    }
}