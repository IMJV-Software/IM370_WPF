// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotReportMainViewwModel.cs" company="">
//
// </copyright>
// <summary>
//   The Lot Report Main Vieww Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using System.ComponentModel.Composition;

    [Export]
    public class LotReportMainViewModel : ViewModelBase, IHeaderInfoProvider<string>
    {
        /// <summary>
        ///     Gets the header info.
        /// </summary>

        #region Constructors and Destructors

        [ImportingConstructor]
        public LotReportMainViewModel(IEventAggregator eventAggregator)
        {
            // always enable
            //eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            isenabled = true;
        }

        #endregion Constructors and Destructors

        #region public Properties

        public bool isenabled
        {
            get { return GetValue(() => isenabled); }
            set { SetValue(() => isenabled, value); }
        }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Lot_Report;
            }
        }

        #endregion public Properties

        #region public methods and function

        /// <summary>
        /// Run Mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                isenabled = false;
            }
            else
            {
                isenabled = true;
            }
        }

        #endregion public methods and function
    }
}