using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.Prism.Regions;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using MitLib.Infrastructure.Interfaces;

namespace MitLib.Modules.Reports.ViewModels
{
    [Export]
    public class LotReportReadViewModel : ViewModelBase
    {
        private readonly IRegionManager _regionManager;
        private readonly IEventAggregator _eventAggregator;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        [ImportingConstructor]
        public LotReportReadViewModel(IRegionManager regionManager, IEventAggregator eventAggregator, ILanguageSevice _languageservice)
        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            this.languageservice = _languageservice;

            this.cmdPrintToFile = new DelegateCommand(this.OnPrintToFile);
            this.cmdExit = new DelegateCommand(this.OnExit);
            _eventAggregator.GetEvent<ExitPerformanceChartPageEvent>().Subscribe(OnExitPerformanceChartPage, ThreadOption.UIThread);
        }

        /// <summary>
        /// Gets or sets the Exit command.
        /// </summary>
        public ICommand cmdExit { get; set; }

        /// <summary>
        /// Gets or sets the PrintToFile command.
        /// </summary>
        public ICommand cmdPrintToFile { get; set; }

        /// <summary>
        /// Get and set the Toggle button for statistics
        /// </summary>
        public bool IsViewStatistics
        {
            get { return this.GetValue(() => this.IsViewStatistics); }

            set
            {
               // if (IsViewStatistics != value)
                {
                    this.SetValue(() => this.IsViewStatistics, value);
                    _eventAggregator.GetEvent<IsViewStatisticChangedEvents>().Publish(IsViewStatistics);
                }
            }
        }
        /// <summary>
        /// OnExit
        /// </summary>
        private void OnExit()
        {
            _regionManager.RequestNavigate(ReportsRegionNames.LotReportMainRegion, new Uri("LotReportView", UriKind.Relative));
        }
        /// <summary>
        /// OnExitPerformanceChartPage
        /// </summary>
        /// <param name="str"></param>
        private void OnExitPerformanceChartPage(string str)
        {
            OnExit();
        }

        /// <summary>
        /// click PrintToFile command
        /// </summary>
        public void OnPrintToFile()
        {
            _eventAggregator.GetEvent<PrintToFileEvents>().Publish(true);
        }
    }
}