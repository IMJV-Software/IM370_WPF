// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CycleTimeDynamicGraphViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Dynamic Graph View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Graph.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.InfrastructureModules.Events;
    using MitLib.Modules.Graph.Data;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    [Export]
    public class CycleTimeDynamicGraphViewModel : ViewModelBase, IActiveAware
    {
        #region Fields

        private RunModeEnum RunMode = new RunModeEnum();

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        private ChartData objChartData = new ChartData();

        private enum CycleTimeGraph
        {
            PNPTURRET,
            PNPPICK,
            MAX_GRAPH
        }

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public CycleTimeDynamicGraphViewModel(IEventAggregator _eventAggregator)
        {
            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<MMFLotSPCStatusEvent>().Subscribe(this.OnLotSPCStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<PnpTurretCycleTimeGraphEvent>().Subscribe(OnPnPTurretGraph, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<PnpPickCycleTimeGraphEvent>().Subscribe(OnPnPPickGraph, ThreadOption.UIThread);

            ChartTitle = "PnP Turret Cycle Time";
            IsShowGraph = new bool[(int)CycleTimeGraph.MAX_GRAPH];
        }

        ~CycleTimeDynamicGraphViewModel()
        {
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

        #region public Properties

        public string HeaderInfo
        {
            get
            {
                return "MIT Dynamic Graph";
            }
        }

        /// <summary>
        /// Chart Title
        /// </summary>
        public string ChartTitle
        {
            get
            {
                return this.GetValue(() => this.ChartTitle);
            }

            set
            {
                this.SetValue(() => this.ChartTitle, value);
            }
        }

        /// <summary>
        /// Gets or sets PnPTurretData.
        /// </summary>
        public ObservableCollection<ChartData> PnPTurretData
        {
            get
            {
                return this.GetValue(() => this.PnPTurretData);
            }

            set
            {
                this.SetValue(() => this.PnPTurretData, value);
            }
        }

        /// <summary>
        /// Gets or sets PnPPick1Data.
        /// </summary>
        public ObservableCollection<ChartData> PnPPick1Data
        {
            get
            {
                return this.GetValue(() => this.PnPPick1Data);
            }

            set
            {
                this.SetValue(() => this.PnPPick1Data, value);
            }
        }

        /// <summary>
        /// Gets or sets PnPPick1Data.
        /// </summary>
        public bool[] IsShowGraph
        {
            get
            {
                return this.GetValue(() => this.IsShowGraph);
            }

            set
            {
                this.SetValue(() => this.IsShowGraph, value);
            }
        }

        #endregion public Properties

        #region public methods and function

        /// <summary>
        public ObservableCollection<ChartData> UpdateGraphData(ObservableCollection<ChartData> chartdata, int data)
        {
            List<ChartData> lineseries = new List<ChartData>();
            bool bfirst = true;
            if (chartdata == null)
            {
                lineseries.Add(new ChartData() { Name = DateTime.Now, Value = 0.0 });
            }
            else
            {
                foreach (ChartData cdata in chartdata)
                {
                    if (chartdata.Count > 20)
                    {
                        if (bfirst)
                        {
                            bfirst = false;
                            continue;
                        }
                    }
                    lineseries.Add(cdata);
                }
            }
            objChartData.Name = DateTime.Now;
            objChartData.Value = (double)data;

            /* if (chartdata.Count > 20)
            {
                lineseries.Sort(delegate(ChartData x, ChartData y)
                {
                    return x.Name.CompareTo(y.Name);
                });
                lineseries.RemoveAt(0);
            }*/
            lineseries.Add(objChartData);

            var linedata = new ObservableCollection<ChartData>(lineseries);
            return linedata;
        }

        /// <summary>
        /// update in lot spc status from MMF
        /// </summary>
        /// <param name="inputlist"></param>
        public void OnLotSPCStatusUpdate(LotSPCStatus lotspcdata)
        {
            if (RunMode != RunModeEnum.MCRUNNING)
            {
                return;
            }
            if (IsShowGraph[(int)CycleTimeGraph.PNPTURRET])
            {
                int PnPTurret = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.PNPTURRETCYCLE);
                PnPTurretData = UpdateGraphData(PnPTurretData, PnPTurret);
            }
            else if (IsShowGraph[(int)CycleTimeGraph.PNPPICK])
            {
                int PnPPick = lotspcdata.GetIntData((int)nsLotSPC.eSpcLng.PNPPICKCYCLE);
                PnPTurretData = UpdateGraphData(PnPTurretData, PnPPick);
            }
        }

        public void SetShowGraph(int iShowGraph)
        {
            for (int i = 0; i < (int)CycleTimeGraph.MAX_GRAPH; i++)
            {
                IsShowGraph[i] = false;
            }

            if (PnPTurretData != null)
            {
                PnPTurretData.Clear();
                UpdateGraphData(PnPTurretData, 0);
            }
            IsShowGraph[iShowGraph] = true;
        }

        /// <summary>
        /// On RunMode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = runmode;
        }

        /// <summary>
        /// OnPnPTurretGraph
        /// </summary>
        /// <param name="str"></param>
        public void OnPnPTurretGraph(string str)
        {
            ChartTitle = "PnP Turret Cycle Time";
            SetShowGraph((int)CycleTimeGraph.PNPTURRET);
        }

        /// <summary>
        /// OnPnPPickGraph
        /// </summary>
        /// <param name="str"></param>
        public void OnPnPPickGraph(string str)
        {
            ChartTitle = "PnP Pick Cycle Time";
            SetShowGraph((int)CycleTimeGraph.PNPPICK);
        }

        #endregion public methods and function
    }
}