// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DynamicGraphView.cs" company="">
//
// </copyright>
// <summary>
//   The Graph View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Graph.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Logging;
    using MitLib.Modules.Graph.Data;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;

    [Export]
    public class DynamicGraphViewModel : ViewModelBase
    {
        #region Fields

        private Thread MyThread;
        private ChartData objChartData = new ChartData();
        private Random r = new Random();
        private bool endWork;

        /// <summary>
        ///     The worker thread.
        /// </summary>
        private Thread workerThread;

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public DynamicGraphViewModel()
        {
            lineSeries1Data = new ObservableCollection<ChartData>();
            InitializeDataPoints();
            this.cmdStart = new DelegateCommand(this.OnStart);
        }

        #endregion Constructors and Destructors

        ~DynamicGraphViewModel()
        {
            this.Stop();
        }

        #region public Properties

        public string HeaderInfo
        {
            get
            {
                return "MIT Graph";
            }
        }

        /// <summary>
        /// Gets or sets the cmdStart  command.
        /// </summary>
        public ICommand cmdStart { get; set; }

        public List<ChartData> lineseries = new List<ChartData>();

        public ObservableCollection<ChartData> lineSeries1Data
        {
            get
            {
                return this.GetValue(() => this.lineSeries1Data);
            }

            set
            {
                this.SetValue(() => this.lineSeries1Data, value);
            }
        }

        #endregion public Properties

        #region public methods and function

        /// <summary>
        /// Start thread
        /// </summary>
        public void Start()
        {
            this.workerThread = new Thread(this.MainWorker) { IsBackground = true };
            this.Log().Info(@"Starting Dynamic Graph Thread");
            this.workerThread.Start();
        }

        /// <summary>
        /// Stop Thread
        /// </summary>
        /// <returns></returns>
        public bool Stop()
        {
            this.endWork = true;
            const int MillisecondsTimeout = 100;
            return JoinThread(this.workerThread, MillisecondsTimeout);
        }

        /// <summary>
        /// Join Thread
        /// </summary>
        /// <param name="thread"></param>
        /// <param name="millisecondsTimeout"></param>
        /// <returns></returns>
        private static bool JoinThread(Thread thread, int millisecondsTimeout)
        {
            return thread == null || thread.Join(millisecondsTimeout);
        }

        /// <summary>
        ///     The main worker.
        /// </summary>
        private void MainWorker()
        {
            while (!this.endWork)
            {
                objChartData.Name = DateTime.Now;
                objChartData.Value = r.NextDouble() * 50;

                if (lineseries.Count > 20)
                {
                    lineseries.Sort(delegate (ChartData x, ChartData y)
                    {
                        return x.Name.CompareTo(y.Name);
                    });
                    lineseries.RemoveAt(0);
                }
                lineseries.Add(objChartData);

                lineSeries1Data = new ObservableCollection<ChartData>(lineseries);
                Thread.Sleep(1000);
            }

            this.Log().Info(@"Exit Dynamic Graph Thread");
        }

        public int GetFirstItem(List<ChartData> datalist)
        {
            int i = 0;
            bool bfirstitem = true;
            ChartData tempdata = new ChartData();
            foreach (ChartData data in datalist)
            {
                if (bfirstitem)
                {
                    bfirstitem = false;
                    tempdata = data;
                }
            }
            return i;
        }

        /*    public  void AddLineSeries()
            {
                lineSeries = AddLineSeries(Brushes.Tomato);
                lineSeries.DependentValuePath = "Value";
                lineSeries.IndependentValuePath = "Name";
                lineSeries.ItemsSource = lineSeries1Data;
                simChart.Series.Add(lineSeries);
            }

            public LineSeries AddLineSeries(Brush lineColor)
            {
                temp = new LineSeries()
                {
                    PolylineStyle = this.FindResource("PolylineStyle") as Style,
                    DataPointStyle = this.FindResource("LineDataPointStyle") as Style,
                    Style = this.FindResource("CommonLineSeries") as Style,
                    Tag = lineColor
                };
                return temp;
            }*/

        public void InitializeDataPoints()
        {
            lineseries.Add(new ChartData() { Name = DateTime.Now, Value = 0.0 });
            Thread.Sleep(1000);
            for (int i = 0; i < 5; i++)
            {
                lineseries.Add(new ChartData() { Name = DateTime.Now, Value = new Random().NextDouble() * 10 });
                Thread.Sleep(1000);
            }

            lineSeries1Data = new ObservableCollection<ChartData>(lineseries);
        }

        public void OnStart()
        {
            this.Start();
        }

        #endregion public methods and function
    }
}