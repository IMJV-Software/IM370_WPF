// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotSpcOverallViewModel.xaml.cs" company="">
//
// </copyright>
// <summary>
//   Interaction logic for LotSpcOverallViewModel.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.DataLog.ViewModels
{
    using Infrastructure.Models;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.DataLog.Properties;
    using MitLib.Utility.IniFiles;
    using System;
    using System.ComponentModel.Composition;
    using System.Collections.ObjectModel;
    using System.Windows.Media;
    using System.Windows.Input;
    using Microsoft.Practices.Prism.Commands;
    [Export]
    public class LotSpcOverallViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Private Fields

        private const int SEC_IN_HOUR = 3600;
        private const int SEC_IN_MIN = 60;

        private IniFile m_runTimeINI = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile m_configINI = new IniFile(IniConstData.CONFIG_INI);

        #endregion Private Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public LotSpcOverallViewModel(IEventAggregator eventAggregator)
        {
            eventAggregator.GetEvent<LotStartedEvent>().Subscribe(OnLotStarted, ThreadOption.UIThread);
            eventAggregator.GetEvent<MMFLotSPCStatusEvent>().Subscribe(this.OnLotSPCStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);

            this.cmdLoadPage = new DelegateCommand(OnLoadPage);

            IsVisibleShiftMonitor = m_configINI.GetBool("Shift Monitor", "Shift Monitor Enable", "No", true);

            InitializeData();
        }

        #endregion Constructors and Destructors

        #region Active Page Properties and function

        private bool m_active;

        public event EventHandler IsActiveChanged;

        public bool IsActive
        {
            get { return m_active; }
            set
            {
                m_active = value;
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties
        public ICommand cmdLoadPage { get; set; }

        /// <summary>
        ///     Gets or sets the recipe name.
        /// </summary>
        public string RecipeName
        {
            get { return GetValue(() => RecipeName); }
            set
            {
                SetValue(() => RecipeName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the package name.
        /// </summary>
        public string PackageName
        {
            get { return GetValue(() => PackageName); }
            set
            {
                SetValue(() => PackageName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the lot start name.
        /// </summary>
        public string LotStartTime
        {
            get { return GetValue(() => LotStartTime); }
            set
            {
                SetValue(() => LotStartTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the lot number.
        /// </summary>
        public string LotNumber
        {
            get { return GetValue(() => LotNumber); }
            set
            {
                SetValue(() => LotNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the lot quantity.
        /// </summary>
        public int LotQuantity
        {
            get { return GetValue(() => LotQuantity); }
            set
            {
                SetValue(() => LotQuantity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the operator.
        /// </summary>
        public string Operator
        {
            get { return GetValue(() => Operator); }
            set
            {
                SetValue(() => Operator, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Shift.
        /// </summary>
        public string Shift
        {
            get { return GetValue(() => Shift); }
            set
            {
                SetValue(() => Shift, value);
            }
        }

        /// <summary>
        ///     Gets or sets the ProcessTime.
        /// </summary>
        public string ProcessTime
        {
            get { return GetValue(() => ProcessTime); }
            set
            {
                SetValue(() => ProcessTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the UPH/ cycle time.
        /// </summary>
        public long UPH
        {
            get { return GetValue(() => UPH); }
            set
            {
                SetValue(() => UPH, value);
            }
        }

        /// <summary>
        ///     Gets or sets the SprintUPH.
        /// </summary>
        public string SprintUPH
        {
            get { return GetValue(() => SprintUPH); }
            set
            {
                SetValue(() => SprintUPH, value);
            }
        }

        public double ProcessedWaferCount
        {
            get { return GetValue(() => ProcessedWaferCount); }
            set { SetValue(() => ProcessedWaferCount, value); }
        }

        public string TotalTime
        {
            get { return GetValue(() => TotalTime); }
            set
            {
                SetValue(() => TotalTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the RegularProduction.
        /// </summary>
        public string RegularProduction
        {
            get { return GetValue(() => RegularProduction); }
            set
            {
                SetValue(() => RegularProduction, value);
            }
        }

        /// <summary>
        ///     Gets or sets the NoMaterial.
        /// </summary>
        public string NoMaterial
        {
            get { return GetValue(() => NoMaterial); }
            set
            {
                SetValue(() => NoMaterial, value);
            }
        }

        /// <summary>
        ///     Gets or sets the StopMachine.
        /// </summary>
        public string StopMachine
        {
            get { return GetValue(() => StopMachine); }
            set
            {
                SetValue(() => StopMachine, value);
            }
        }

        /// <summary>
        ///     Gets or sets the ManufacturingTime.
        /// </summary>
        public string ManufacturingTime
        {
            get { return GetValue(() => ManufacturingTime); }
            set
            {
                SetValue(() => ManufacturingTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the MTBA.
        /// </summary>
        public string MTBA
        {
            get { return GetValue(() => MTBA); }
            set
            {
                SetValue(() => MTBA, value);
            }
        }

        /// <summary>
        ///     Gets or sets the JamCount.
        /// </summary>
        public long JamCount
        {
            get { return GetValue(() => JamCount); }
            set
            {
                SetValue(() => JamCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the AssistCount.
        /// </summary>
        public long AssistCount
        {
            get { return GetValue(() => AssistCount); }
            set
            {
                SetValue(() => AssistCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the FailureCount.
        /// </summary>
        public long FailureCount
        {
            get { return GetValue(() => FailureCount); }
            set
            {
                SetValue(() => FailureCount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the JamTime.
        /// </summary>
        public string JamTime
        {
            get { return GetValue(() => JamTime); }
            set
            {
                SetValue(() => JamTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the AssistTime.
        /// </summary>
        public string AssistTime
        {
            get { return GetValue(() => AssistTime); }
            set
            {
                SetValue(() => AssistTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the FailureTime.
        /// </summary>
        public string FailureTime
        {
            get { return GetValue(() => FailureTime); }
            set
            {
                SetValue(() => FailureTime, value);
            }
        }

        public string HeaderInfo
        {
            get
            {
                return Resources.SubTHLotSpcOverall;
            }
        }

        /// <summary>
        /// Gets or sets a collection of ShiftMonitor Info List
        /// </summary>
        public ObservableCollection<ShiftMonitorInfo> ShiftMonitorList
        {
            get { return GetValue(() => ShiftMonitorList); }
            set { SetValue(() => ShiftMonitorList, value); }
        }

        /// <summary>
        /// Gets or sets the Visible Shift Monitor
        /// </summary>
        public bool IsVisibleShiftMonitor
        {
            get { return GetValue(() => IsVisibleShiftMonitor); }
            set { SetValue(() => IsVisibleShiftMonitor, value); }
        }

        #endregion Public Properties

        #region Private Methods

        /// <summary>
        /// OnLoadPage
        /// </summary>
        private void OnLoadPage()
        {
            if (IsActive)
            {
                if (IsVisibleShiftMonitor)
                {
                    UpdateShiftMonitorData();
                }
            }
        }

        /// <summary>
        /// Function to update ShiftMonitorData
        /// </summary>
        private void UpdateShiftMonitorData()
        {
            ShiftMonitorList = new ObservableCollection<ShiftMonitorInfo>();
            int iShiftQtyProcessedCount = m_configINI.GetInteger("Shift Monitor", "Total Shift", 3, true);
            int iShiftMonitorCurrent = m_runTimeINI.GetInteger("Shift Monitor", "Current Shift No", 0);
            for (int i = 0; i < iShiftQtyProcessedCount; i++)
            {
                int iShiftNo = i;
                Brush colorBackground = Brushes.White;

                if (iShiftNo == iShiftMonitorCurrent)
                {
                    colorBackground = Brushes.LightGreen;
                }

                string strShiftName = String.Format("Shift {0} Count", iShiftNo + 1);
                int iShiftValue = m_runTimeINI.GetInteger("Shift Monitor", strShiftName, 0);

                ShiftMonitorList.Add(new ShiftMonitorInfo(strShiftName, iShiftValue, colorBackground));
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// the lot started event
        /// </summary>
        public void OnLotStarted(LotInfo lotinfo)
        {
            if (lotinfo.LotNumber != "Lot Not Open")
            {
                RecipeName = lotinfo.RecipeName;
                PackageName = lotinfo.PackageName;
                LotStartTime = lotinfo.StartTime;
                LotNumber = lotinfo.LotNumber;
                Operator = lotinfo.OperatorName;
            }
            else
            {
                RecipeName = "";
                PackageName = "";
                LotStartTime = "";
                LotNumber = "";
                LotQuantity = 0;
                Operator = "";
                Shift = "";
            }
        }

        /// <summary>
        /// Initialize display data
        /// </summary>
        public void InitializeData()
        {
            ProcessTime = "00:00:00";
            UPH = 0;
            SprintUPH = "0/0.000";

            ProcessedWaferCount = 0;

            TotalTime = "00:00:00";
            RegularProduction = "00:00:00";
            NoMaterial = "00:00:00";
            StopMachine = "00:00:00";
            ManufacturingTime = "00:00:00";
            MTBA = "00:00:00";

            JamCount = 0;
            AssistCount = 0;
            FailureCount = 0;

            JamTime = "00:00:00";
            AssistTime = "00:00:00";
            FailureTime = "00:00:00";

            if (RunTimeData.IsLotOpened())
            {
                LotNumber = RunTimeData.GetLotNumber();
                LotQuantity = m_runTimeINI.GetInteger(IniConstData.LOT_INFORMATION_SECTION_NAME, "LotQty", 0);
                RecipeName = RunTimeData.GetRecipeName();
                PackageName = RunTimeData.GetPackageName();
                Operator = m_runTimeINI.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "OperatorID", "");
                Shift = m_runTimeINI.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "ShiftID", "");
                LotStartTime = m_runTimeINI.GetString(IniConstData.LOT_INFORMATION_SECTION_NAME, "StartTime", "");
                return;
            }
            else
            {
                RecipeName = "";
                PackageName = "";
                LotStartTime = "";
                LotNumber = "";
                LotQuantity = 0;
                Operator = "";
                Shift = "";
            }
        }

        /// <summary>
        /// update in lot spc status from MMF
        /// </summary>
        /// <param name="inputlist"></param>
        public void OnLotSPCStatusUpdate(LotSPCStatus lotspcdata)
        {
            ProcessTime = GetHrMinSecFormat((lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.PROCESSTIME)) / 1000);
            UPH = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.PROCESSUPH);
            SprintUPH = String.Format("{0}/{1:0.000}", lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.SPRINTUPH_), lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.CYCLETIME));

            TotalTime = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.TOTALTIME));
            RegularProduction = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.REGULARPRODUCTIONTIME));
            NoMaterial = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.NOMATERIALTIME));
            StopMachine = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.STOPMACHINETIME));
            ManufacturingTime = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.MANUFACTURINGTIME_));
            MTBA = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.MTBA_));

            JamCount = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.JAMCOUNT_);
            AssistCount = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.ASSISTCOUNT);
            FailureCount = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.FAILURECOUNT_);

            JamTime = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.JAMTIME));
            AssistTime = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.ASSISTTIME));
            FailureTime = GetHrMinSecFormat(lotspcdata.GetDoubleData((int)nsLotSPC.eSpcDbl.FAILURETIME_));

            ProcessedWaferCount = m_runTimeINI.GetInteger(IniConstData.CONVEYOR_AWA_SECTION_NAME, "Processed Strip Count", 0);

            if (IsVisibleShiftMonitor)
            {
                UpdateShiftMonitorData();
            }
        }

        public string GetHrMinSecFormat(double dSec)
        {
            if (dSec < 0) // sec less than 0
            {
                return "00:00:00";
            }

            string csTemp;

            long iHr = (long)(dSec / SEC_IN_HOUR);                            // get hour in integer
            int iMin = (int)((dSec - (iHr * SEC_IN_HOUR)) / SEC_IN_MIN);          // get min in integer
            int iSec = (int)((dSec - (iHr * SEC_IN_HOUR) - (iMin * SEC_IN_MIN))); // get sec in integer

            //  get string format in hours:Mins:Secs
            csTemp = String.Format("{0:00}:{1:00}:{2:00}", iHr, iMin, iSec);

            return csTemp;
        }

        #endregion Public Properties
    }

    /// <summary>
    /// Class for ShiftMonitorInfo
    /// </summary>
    public class ShiftMonitorInfo : ViewModelBase
    {
        //// <summary>
        /// ShiftName
        /// </summary>
        public string ShiftName
        {
            get { return GetValue(() => ShiftName); }
            set { SetValue(() => ShiftName, value); }
        }

        /// <summary>
        /// ShiftValue
        /// </summary>
        public int ShiftValue
        {
            get { return GetValue(() => ShiftValue); }
            set { SetValue(() => ShiftValue, value); }
        }

        /// <summary>
        /// ShiftBackgroundColor
        /// </summary>
        public Brush ShiftBackgroundColor
        {
            get { return GetValue(() => ShiftBackgroundColor); }
            set { SetValue(() => ShiftBackgroundColor, value); }
        }

        /// <summary>
        /// ShiftMonitorInfo
        /// </summary>
        /// <param name="strShiftName"></param>
        /// <param name="iShiftValue"></param>
        /// <param name="color"></param>
        public ShiftMonitorInfo(string strShiftName, int iShiftValue, Brush colorBackground)
        {
            this.ShiftName = strShiftName;
            this.ShiftValue = iShiftValue;
            this.ShiftBackgroundColor = colorBackground;
        }
    }

}