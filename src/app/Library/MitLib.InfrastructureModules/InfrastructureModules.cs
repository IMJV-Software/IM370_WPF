// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InfrastructureModules.cs" company="">
//
// </copyright>
// <summary>
//   The infrastructure modules.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    using Microsoft.Practices.Prism.Regions;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.SharedMem.Data;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Events;
    using MitLib.InfrastructureModules.Interfaces;
    using System;
    using System.ComponentModel.Composition;
    using MitLib.Infrastructure.Logging;
    using System.Collections.Generic;
   
    /// <summary>
    /// The infrastructure module.
    /// </summary>
    //[Priority(1)]
    //[Module(ModuleName = "InfrastructureModules")]
    [ModuleExport(typeof(InfrastructureModules))]
    public class InfrastructureModules : ViewModelBase, IModule
    {
        #region Field

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        private IMachineService machineService;

        /// <summary>
        /// The runtime data service service
        /// </summary>
        private readonly IRunTimeDataService runtimeservice;

        /// <summary>
        ///     The log.
        /// </summary>
        private readonly ILogger log = LogManager.GetLogger<InfrastructureModules>();

        private ProgressBarView progressBar;

        private readonly IMachineDataService<MotorProfileDto> m_MtrProfService;

        private IMMFService<InputStatus> m_inputService;
        private IMMFService<OutputStatus> m_outputService;
        private IMMFService<MotorStatus> m_motorService;
        private IMMFService<LotSPCStatus> m_lotspcService;
        private IMMFService<WaferInfoStatus> m_waferinfoService;
        private IMMFService<RunModeStatus> m_runmodeService;
        private IMMFService<MotionControllerdataStatus> m_MCdataService;
        #endregion Field

        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        #region Constructors and Destructors

        [ImportingConstructor]
        public InfrastructureModules(IEventAggregator _eventAggregator,
                                     IRunTimeDataService _runtimeservice,
                                     IMachineService _machineService,
                                     IMachineDataService<MotorProfileDto> _profileservice,
                                    IMMFService<RunModeStatus> runmodeService, IMMFService<WaferInfoStatus> waferinfoService,
                                    IMMFService<LotSPCStatus> lotspcService, IMMFService<InputStatus> inputService,
                                    IMMFService<OutputStatus> outputService, IMMFService<MotorStatus> motorService,
                                    IMMFService<MotionControllerdataStatus> mcService,
                                    IRegionManager regionManager)
        {
            m_inputService = inputService;
            m_outputService = outputService;
            m_motorService = motorService;
            m_lotspcService = lotspcService;
            m_waferinfoService = waferinfoService;
            m_runmodeService = runmodeService;
            m_MtrProfService = _profileservice;
            m_MCdataService = mcService;

            runtimeservice = _runtimeservice;
            machineService = _machineService;
            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<SaveCalculatedMotorPositionEvent>().Subscribe(OnSaveCalculatedMotorPosition, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<WriteDbToIniFileEvent>().Subscribe(OnWriteDbToIniFile, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<WritePackageInfoEvent>().Subscribe(OnWritePackageInfo, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<WritePackageDataEvent>().Subscribe(OnWritePackageData, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
            // use this to centralise all InitParameters call
            this.eventAggregator.GetEvent<InitParametersEvent>().Subscribe(OnInitParameters, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineControlMessageReceivedEvent>().Subscribe(OnMachineControlMessageReceived, ThreadOption.UIThread);

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = m_MtrProfService.FindAll();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        public void OnSaveCalculatedMotorPosition(Tuple<string, int> data)
        {
            if (String.IsNullOrEmpty(data.Item1))
            {
                // no package name, ignore
                return;
            }

            if ((ModdulesDotH.Modules)data.Item2 == ModdulesDotH.Modules.MODULE_INVALID)//update all motorPos to ini, not only recalculated positions
            {
                string msg = String.Format("Updating motor position for loaded recipe. Please Wait.....");
                progressBar = new ProgressBarView(msg);
                progressBar.Show();

                //var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                this.runtimeservice.WriteMotorSpeedInfo(data.Item1);
                //Console.WriteLine("MotorSpeed Write {0}", stopwatch.ElapsedMilliseconds);

                //stopwatch = System.Diagnostics.Stopwatch.StartNew();
                this.runtimeservice.WriteMotorPositionInfo(data.Item1);
                //Console.WriteLine("MotorPos Write {0}", stopwatch.ElapsedMilliseconds);
                this.log.Info(String.Format("OnSaveCalculatedMotorPosition({0})", data.Item1));
            }
            else
            {
                this.runtimeservice.SaveCalculatedMotorPosition(data.Item1, (ModdulesDotH.Modules)data.Item2);

                ModdulesDotH.Modules eMod = (ModdulesDotH.Modules)data.Item2;
                this.log.Info(String.Format("SaveCalculatedMotorPosition({0}, {1})", data.Item1, eMod.ToString()));

            }

            if (progressBar != null)
                progressBar.Close();
        }


        /// <summary>
        /// OnWriteDataToIniFile
        /// </summary>
        /// <param name="data"></param>
        public void OnWriteDbToIniFile(Tuple<string, string> data)
        {
            string packageName = data.Item2;
            string recipeName = data.Item1;
            if (String.IsNullOrEmpty(packageName) 
                || String.IsNullOrEmpty(recipeName))
            {
                return;
            }
            // write database data to runtime.ini file
            this.runtimeservice.WriteMotorSpeedInfo(packageName);
            
            this.runtimeservice.WritePackageInfo(packageName);
            this.runtimeservice.WriteRecipeInfo(recipeName);
            this.runtimeservice.WriteMotorPositionInfo(packageName);
            // trigger handler to CRun::InitParameters()
            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            this.eventAggregator.GetEvent<RunTimeDataUpdatedEvent>().Publish("");
        }

        /// <summary>
        /// OnWritePackageInfo
        /// </summary>
        /// <param name="data"></param>
        public void OnWritePackageInfo(string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }
            
            this.runtimeservice.WritePackageInfo(packageName);
            this.log.Info(String.Format("OnWritePackageInfo({0})", packageName));
        }

        /// <summary>
        /// OnUpdateCassetteInfo
        /// </summary>
        /// <param name="data"></param>
        //public void OnUpdateCassetteInfo(PackageInfo data)
        //{
        //    if (data == null)
        //    {
        //        return;
        //    }

        //    this.runtimeservice.UpdateCassetteSlotPosForAllPackage(data);
        //}

        /// <summary>
        ///
        /// </summary>
        public void OnWritePackageData(Tuple<string, string> data)
        {
            if ((data.Item1 == "") || (data.Item2 == ""))
            {
                return;
            }
            this.runtimeservice.WritePackageData(data.Item1, data.Item2);
        }

        public void OnInitializationDone(bool input)
        {
            m_lotspcService.Start();
            m_waferinfoService.Start();
            m_runmodeService.Start();
        }

        public void OnInitParameters(int a)
        {
            machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            this.log.Info("Trigger CRun::InitParameters()");
        }

        /// <summary>
        /// Machine Control Message Received event
        /// </summary>
        /// <param name="wp"></param>
        private void OnMachineControlMessageReceived(int wp)
        {
            if (wp == (int)MessageConstantData.CONTROL_MSG_ENUM.CTRL_ALL_RUNS_RDY)
            {
                if (motorProfilelist[0].CardType < (long)MotorProfileDto.ControllerEnum.ACS_CONTROLLER)
                {
                    m_inputService.Start();
                    m_outputService.Start();
                    m_motorService.Start();
                }
                else
                    m_MCdataService.Start();
            }
        }
        #endregion Public Methods and Operators
    }
}