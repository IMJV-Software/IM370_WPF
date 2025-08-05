// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupWaferTableViewModel.cs" company="MIT">
//   
// </copyright>
// <summary>
//   Interaction logic for SetupWaferTableViewModel.cs
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.SetupModule.ViewModels
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Windows.Data;
    using System.Windows.Input;
    using System.Linq;
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Modules.SetupModule.Events;
    using System.Collections.ObjectModel;
    using MitLib.Infrastructure.Events;
    using System;
    using MitLib.Infrastructure.Views;
    //using MitLib.Modules.MessageDisplay.Data;
    using MitLib.Utility.IniFiles;
    using System.Threading;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.InfrastructureModules.Events;
    using MitLib.InfrastructureModules.Interfaces;


    /// <summary>
    /// The setup motor view model
    /// </summary>
    [Export]
    public class SetupWaferTableViewModel : ViewModelBase
    {
        #region Fields
        private string LoadedPackageName = "";

        /// machine service
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        /// write data to runtime inifile
        /// </summary>
      //  private readonly IRunTimeDataService _runtimeservice;
       
        /// <summary>
        ///     The packageservice.
        /// </summary>
        private readonly IMachineDataService<PackageInfoDto> packageservice;
       
      
        /// <summary>
        /// Pkg Position service
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> _pkgposservice;
    
        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        private IniFile inifile = new IniFile(IniConstData.RUNTIME_INI);
        private IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);

        #endregion

        #region Constructors and Destructors

        [ImportingConstructor]
        public SetupWaferTableViewModel(IEventAggregator _eventAggregator, IMachineService _machineService, 
            /*IRunTimeDataService runtimeservice,*/ IMachineDataService<MotorPositionDto> pkgmotorposservice, IMachineDataService<PackageInfoDto> _packageservice)
        {
            this.machineService = _machineService;
            this._pkgposservice = pkgmotorposservice;
           // this._runtimeservice = runtimeservice;
            this.packageservice = _packageservice;

            this.eventAggregator = _eventAggregator;
            this.eventAggregator.GetEvent<MaintenanceMessageDisplayEvent>().Subscribe(this.OnMaintenanceMessage, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(this.OnRecipeSelect, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MMFMotorStatusEvent>().Subscribe(this.OnMotorStatusUpdate, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<WaferMapSelectDieEvent>().Subscribe(OnSelectWaferDie, ThreadOption.UIThread);
            this.eventAggregator.GetEvent<PackagePageUpdateEvent>().Subscribe(OnUpdatePackage, ThreadOption.UIThread);

            this.CmdXPlus = new DelegateCommand(this.OnXPlus);
            this.CmdXMinus = new DelegateCommand(this.OnXMinus);
            this.CmdYPlus = new DelegateCommand(this.OnYPlus);
            this.CmdYMinus = new DelegateCommand(this.OnYMinus);
            this.CmdThetaCWPlus = new DelegateCommand(this.OnThetaCWPlus);
            this.CmdThetaCCWMinus = new DelegateCommand(this.OnThetaCCWMinus);

            this.CmdMoveTargetDie = new DelegateCommand(this.OnMoveTargetDie);
            this.CmdSaveTargetDie = new DelegateCommand(this.OnSaveTargetDie);

            this.CmdMoveAlignDie = new DelegateCommand(this.OnMoveAlignDie);
            this.CmdSaveAlignDie = new DelegateCommand(this.OnSaveAlignDie);

            this.CmdMoveDie = new DelegateCommand(this.OnMoveDie);
            this.CmdMoveTheta = new DelegateCommand(this.OnMoveTheta);

            UpdateJobDistanceCombo();
            UpdateDegreeCombo();
            IsAlignDie1 = true;
            IsAlignDie2 = false;
            IsTargetDie1 = true;
            IsTargetDie2 = false;
        }

        #endregion

        #region Properties
        public PackageInfoDto SelectedPackage = new PackageInfoDto();
        /// <summary>
        ///  the pkg motor pos list
        /// </summary>
        public IList<MotorPositionDto> pkgmotorposlist { get; private set; }
        /// <summary>
        ///     Gets or sets the XPos.
        /// </summary>
        public double XPos
        {
            get { return this.GetValue(() => this.XPos); }

            set
            {
                this.SetValue(() => this.XPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the YPos.
        /// </summary>
        public double YPos
        {
            get { return this.GetValue(() => this.YPos); }

            set
            {
                this.SetValue(() => this.YPos, value);
            }
        }

        /// <summary>
        ///     Gets or sets the ThetaPos.
        /// </summary>
        public double ThetaPos
        {
            get { return this.GetValue(() => this.ThetaPos); }

            set
            {
                this.SetValue(() => this.ThetaPos, value);
            }
        }

        /// <summary>
        ///     Gets or sets the TargetDie1XPos.
        /// </summary>
        public double TargetDie1XPos
        {
            get { return this.GetValue(() => this.TargetDie1XPos); }

            set
            {
                this.SetValue(() => this.TargetDie1XPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie2XPos.
        /// </summary>
        public double TargetDie2XPos
        {
            get { return this.GetValue(() => this.TargetDie2XPos); }

            set
            {
                this.SetValue(() => this.TargetDie2XPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie1YPos.
        /// </summary>
        public double TargetDie1YPos
        {
            get { return this.GetValue(() => this.TargetDie1YPos); }

            set
            {
                this.SetValue(() => this.TargetDie1YPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie2YPos.
        /// </summary>
        public double TargetDie2YPos
        {
            get { return this.GetValue(() => this.TargetDie2YPos); }

            set
            {
                this.SetValue(() => this.TargetDie2YPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie1Col.
        /// </summary>
        public int TargetDie1Col
        {
            get { return this.GetValue(() => this.TargetDie1Col); }

            set
            {
                this.SetValue(() => this.TargetDie1Col, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie2Col.
        /// </summary>
        public int TargetDie2Col
        {
            get { return this.GetValue(() => this.TargetDie2Col); }

            set
            {
                this.SetValue(() => this.TargetDie2Col, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie1Row.
        /// </summary>
        public int TargetDie1Row
        {
            get { return this.GetValue(() => this.TargetDie1Row); }

            set
            {
                this.SetValue(() => this.TargetDie1Row, value);
            }
        }
        /// <summary>
        ///     Gets or sets the TargetDie2Row.
        /// </summary>
        public int TargetDie2Row
        {
            get { return this.GetValue(() => this.TargetDie2Row); }

            set
            {
                this.SetValue(() => this.TargetDie2Row, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie1Xpos.
        /// </summary>
        public double AlignDie1XPos
        {
            get { return this.GetValue(() => this.AlignDie1XPos); }

            set
            {
                this.SetValue(() => this.AlignDie1XPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie2Xpos.
        /// </summary>
        public double AlignDie2XPos
        {
            get { return this.GetValue(() => this.AlignDie2XPos); }

            set
            {
                this.SetValue(() => this.AlignDie2XPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie1Ypos.
        /// </summary>
        public double AlignDie1YPos
        {
            get { return this.GetValue(() => this.AlignDie1YPos); }

            set
            {
                this.SetValue(() => this.AlignDie1YPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie2Ypos.
        /// </summary>
        public double AlignDie2YPos
        {
            get { return this.GetValue(() => this.AlignDie2YPos); }

            set
            {
                this.SetValue(() => this.AlignDie2YPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie1Col.
        /// </summary>
        public int AlignDie1Col
        {
            get { return this.GetValue(() => this.AlignDie1Col); }

            set
            {
                this.SetValue(() => this.AlignDie1Col, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie2Col.
        /// </summary>
        public int AlignDie2Col
        {
            get { return this.GetValue(() => this.AlignDie2Col); }

            set
            {
                this.SetValue(() => this.AlignDie2Col, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie1Row.
        /// </summary>
        public int AlignDie1Row
        {
            get { return this.GetValue(() => this.AlignDie1Row); }

            set
            {
                this.SetValue(() => this.AlignDie1Row, value);
            }
        }
        /// <summary>
        ///     Gets or sets the AlignDie2Row.
        /// </summary>
        public int AlignDie2Row
        {
            get { return this.GetValue(() => this.AlignDie2Row); }

            set
            {
                this.SetValue(() => this.AlignDie2Row, value);
            }
        }
        /// <summary>
        ///     Gets or sets the MoveDieCol.
        /// </summary>
        public int MoveDieCol
        {
            get { return this.GetValue(() => this.MoveDieCol); }

            set
            {
                this.SetValue(() => this.MoveDieCol, value);
            }
        }

        /// <summary>
        ///     Gets or sets the MoveDieCol.
        /// </summary>
        public string MessageString
        {
            get { return this.GetValue(() => this.MessageString); }

            set
            {
                this.SetValue(() => this.MessageString, value);
            }
        }
        
        /// <summary>
        ///     Gets or sets the MoveDieRow.
        /// </summary>
        public int MoveDieRow
        {
            get { return this.GetValue(() => this.MoveDieRow); }

            set
            {
                this.SetValue(() => this.MoveDieRow,value);
            }
        }
        /// <summary>
        ///     Gets or sets the Pos List.
        /// </summary>
        public ObservableCollection<double> JogDistanceList
        {
            get { return this.GetValue(() => this.JogDistanceList); }

            set
            {
                this.SetValue(() => this.JogDistanceList, value);
            }
        }

         
        /// <summary>
        ///     Gets or sets the jog distance.
        /// </summary>
        public double JogDistance
        {
            get { return this.GetValue(() => this.JogDistance); }

            set
            {
                this.SetValue(() => this.JogDistance, value);
            }
        }
        /// <summary>
        ///     Gets or sets the degree List.
        /// </summary>
        public ObservableCollection<int> ThetaDegreeList
        {
            get { return this.GetValue(() => this.ThetaDegreeList); }

            set
            {
                this.SetValue(() => this.ThetaDegreeList, value);
            }
        }
        /// <summary>
        ///     Gets or sets the selected degree .
        /// </summary>
        public int SelectedDegree
        {
            get { return this.GetValue(() => this.SelectedDegree); }

            set
            {
                this.SetValue(() => this.SelectedDegree, value);
            }
        }
        /// <summary>
        ///     Gets or sets the IsTargetDie1.
        /// </summary>
        public bool IsTargetDie1
        {
            get { return this.GetValue(() => this.IsTargetDie1); }

            set
            {
                this.SetValue(() => this.IsTargetDie1, value);
            }
        }

        /// <summary>
        ///     Gets or sets the IsTargetDie2.
        /// </summary>
        public bool IsTargetDie2
        {
            get { return this.GetValue(() => this.IsTargetDie2); }

            set
            {
                this.SetValue(() => this.IsTargetDie2, value);
              
            }
        }

        /// <summary>
        ///     Gets or sets the IsAlignDie1.
        /// </summary>
        public bool IsAlignDie1
        {
            get { return this.GetValue(() => this.IsAlignDie1); }

            set
            {
                this.SetValue(() => this.IsAlignDie1, value);
            }
        }

        /// <summary>
        ///     Gets or sets the IsAlignDie2.
        /// </summary>
        public bool IsAlignDie2
        {
            get { return this.GetValue(() => this.IsAlignDie2); }

            set
            {
                this.SetValue(() => this.IsAlignDie2, value);
            }
        }
        
        /// <summary>
        ///     Gets or sets the IsPageExpended.
        /// </summary>
        public bool IsPageExpended
        {
            get { return this.GetValue(() => this.IsPageExpended); }

            set
            {
                this.SetValue(() => this.IsPageExpended, value);

                if (value == true)
                {
                    this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
                }               
            }
        }
        
        /// <summary>
        ///     Gets or sets the VisionCenterXPos.
        /// </summary>
        public double VisionCenterXPos
        {
            get { return this.GetValue(() => this.VisionCenterXPos); }

            set
            {
                this.SetValue(() => this.VisionCenterXPos, value);
            }
        }
        /// <summary>
        ///     Gets or sets the VisionCenterYPos.
        /// </summary>
        public double VisionCenterYPos
        {
            get { return this.GetValue(() => this.VisionCenterYPos); }

            set
            {
                this.SetValue(() => this.VisionCenterYPos, value);
            }
        }
        /// <summary>
        /// Gets or sets the move  X plus command.
        /// </summary>
        public ICommand CmdXPlus { get; set; }

        /// <summary>
        /// Gets or sets the move X minus command.
        /// </summary>
        public ICommand CmdXMinus { get; set; }

        /// <summary>
        /// Gets or sets the move  Y plus command.
        /// </summary>
        public ICommand CmdYPlus { get; set; }

        /// <summary>
        /// Gets or sets the move Y minus command.
        /// </summary>
        public ICommand CmdYMinus { get; set; }
        /// <summary>
        /// Gets or sets the move  Theta plus command.
        /// </summary>
        public ICommand CmdThetaCWPlus { get; set; }

        /// <summary>
        /// Gets or sets the move Theta minus command.
        /// </summary>
        public ICommand CmdThetaCCWMinus { get; set; }

        /// <summary>
        /// Gets or sets the move Target Die command.
        /// </summary>
        public ICommand CmdMoveTargetDie { get; set; }

        /// <summary>
        /// Gets or sets the Save Target Die command.
        /// </summary>
        public ICommand CmdSaveTargetDie { get; set; }

        /// <summary>
        /// Gets or sets the move Align Die command.
        /// </summary>
        public ICommand CmdMoveAlignDie { get; set; }

        /// <summary>
        /// Gets or sets the Save Align Die command.
        /// </summary>
        public ICommand CmdSaveAlignDie { get; set; }

        /// <summary>
        /// Gets or sets the move Die command.
        /// </summary>
        public ICommand CmdMoveDie { get; set; }

        /// <summary>
        /// Gets or sets the move Theta command.
        /// </summary>
        public ICommand CmdMoveTheta { get; set; }
        #endregion

        #region Public Methods and Operators
         public void UpdateJobDistanceCombo()
        {
            List<double> jdlist = new List<double>();
            jdlist.Add(0.01);
            jdlist.Add(0.1);
            jdlist.Add(1);
            jdlist.Add(10);
            jdlist.Add(100);

            var _jobdistanceList = new ObservableCollection<double>();
            jdlist.ToList().ForEach(_jobdistanceList.Add);
            this.JogDistanceList = _jobdistanceList;
            if (this.JogDistanceList.Count > 0)
            {
                JogDistance = this.JogDistanceList[0];
            }
        }

        public void UpdateDegreeCombo()
        {
            List<int> dlist = new List<int>();
            dlist.Add(0);
            dlist.Add(90);
            dlist.Add(180);
            dlist.Add(270);

            var _degreeList = new ObservableCollection<int>();
            dlist.ToList().ForEach(_degreeList.Add);
            this.ThetaDegreeList = _degreeList;
            if (this.ThetaDegreeList.Count > 0)
            {
                SelectedDegree = this.ThetaDegreeList[0];
            }
        }
        /// <summary>
        /// Receive maintenance message from handler
        /// </summary>
        /// <param name="msg"></param>
        public void OnMaintenanceMessage(string msg)
        {
            MessageString = msg;
        }
        /// <summary>
        /// Move XPlus command
        /// </summary>
        public void OnXPlus()
        {
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_X_PLUS, JogDistance);
        }
        /// <summary>
        /// Move XMinus command
        /// </summary>
        public void OnXMinus()
        {
            double reldistance = JogDistance * -1;
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_X_MINUS, reldistance);

        }
        /// <summary>
        /// Move YPlus command
        /// </summary>
        public void OnYPlus()
        {
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_Y_PLUS, JogDistance);
        }
        /// <summary>
        /// Move YMinus command
        /// </summary>
        public void OnYMinus()
        {
            double reldistance = JogDistance * -1;
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_Y_MINUS, reldistance);

        }
        /// <summary>
        /// Move ThetaPlus command
        /// </summary>
        public void OnThetaCWPlus()
        {
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_THETA_CW, JogDistance);

        }
        /// <summary>
        /// Move ThetaMinus command
        /// </summary>
        public void OnThetaCCWMinus()
        {
            double reldistance = JogDistance * -1;
            SendMessageToHandlerForJog((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.JOG_THETA_CCW, reldistance);

        }

         /// <summary>
        /// Move Move Target Die command
        /// </summary>
        public void OnMoveTargetDie()
        {
            string msg = "";
            if (IsTargetDie1)
            {
                msg = "Confirm to Move Target Die 1 Pos?";
            }
            else
            {
                msg = "Confirm to Move Target Die 2 Pos?";
            }
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                if (IsTargetDie1)
                {
                    this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_TARGET_DIE1);
                }
                else
                {
                    this.machineService.SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_TARGET_DIE2);
                }
            }
        }

        /// <summary>
        /// Move save Target Die command
        /// </summary>
        public void OnSaveTargetDie()
        {
            string msg = "";
            if (IsTargetDie1)
            {
                msg = "Confirm to save  Target Die 1 XY Position and Row Col Number?";
            }
            else
            {
                msg = "Confirm to save  Target Die 2 XY Position and Row Col Number?";
            }
           ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            //Save die row and col
            if (IsTargetDie1)
            {
                if (IsValidDieRowCol(TargetDie1Row, TargetDie1Col, true) && IsTableWithinRing((int)VisionDataNum.TARGET_DIE_1, (int)VisionDataNum.TARGET_DIE))
                {
                    SelectedPackage.TargetDieOneCol = TargetDie1Col;
                    SelectedPackage.TargetDieOneRow = TargetDie1Row;
                }
                else
                {
                    return;
                }
            }
            else
            {
                if (IsValidDieRowCol(TargetDie2Row, TargetDie2Col, false) && IsTableWithinRing((int)VisionDataNum.TARGET_DIE_2, (int)VisionDataNum.TARGET_DIE))
                {
                    SelectedPackage.TargetDieTwoCol = TargetDie2Col;
                    SelectedPackage.TargetDieTwoRow = TargetDie2Row;
                }
                else
                {
                    return;
                }
            }
            if (IsAlignDie1)
            {
                if (!IsTableWithinRing((int)VisionDataNum.REF_DIE_1, (int)VisionDataNum.ALIGN_DIE))
                {
                    return;
                }
            }
            else if (IsAlignDie2)
            {
                if (!IsTableWithinRing((int)VisionDataNum.REF_DIE_2, (int)VisionDataNum.ALIGN_DIE))
                {
                    return;
                }
            }
            this.packageservice.Update(SelectedPackage);
            // update pos
            bool updatedieX = false;
            bool updatedieY = false;
            if (pkgmotorposlist != null)
            {
                foreach (MotorPositionDto pos in pkgmotorposlist)
                {
                    if (pos.PositionName == "Wafer Table Target Die1 X Pos")
                    {
                        if (IsTargetDie1)
                        {
                            SavePosData(pos, XPos);
                            updatedieX = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Target Die2 X Pos")
                    {
                        if (IsTargetDie2)
                        {
                            SavePosData(pos, XPos);
                            updatedieX = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Target Die1 Y Pos")
                    {
                        if (IsTargetDie1)
                        {
                            SavePosData(pos, YPos);
                            updatedieY = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Target Die2 Y Pos")
                    {
                        if (IsTargetDie2)
                        {
                            SavePosData(pos, YPos);
                            updatedieY = true;
                        }
                    }
                                   
                    if (updatedieX && updatedieY)
                    {
                        break;
                    }
                }
            }
            // send to ctrl to initialize data
            this.eventAggregator.GetEvent<PackagePageUpdateEvent>().Publish("Done");
            //this._runtimeservice.WritePackageInfo(SelectedPackage.PackageName, true);
            this.eventAggregator.GetEvent<WritePackageInfoEvent>().Publish(new Tuple<string, bool>(SelectedPackage.PackageName, true));
        }
        public bool IsValidDieRowCol(long row, long col, bool bTargetDie1)
        {
            string csMsg = "";
            int iDie = 1;
            if (!bTargetDie1)
            {
                iDie = 2;
            }

            if ((row < 0) || (row > SelectedPackage.NumofWaferRow) || (col < 0) || (col > SelectedPackage.NumofWaferCol))
            {
                csMsg = string.Format("Die {0} Position Row must be within range [1 ~ {1}] Col must be within [1 ~ {2}",
                        iDie, SelectedPackage.NumofWaferRow, SelectedPackage.NumofWaferCol);
                MessageBoxView msgbox = new MessageBoxView(csMsg);
                msgbox.ShowDialog();
                return false;
            }

            return true;
        }
        /// <summary>
        /// Move Move Align Die command
        /// </summary>
        public void OnMoveAlignDie()
        {
            string msg = "";
            if (IsAlignDie1)
            {
                msg = "Confirm to Move Align Die 1 Pos?";
            }
            else
            {
                msg = "Confirm to Move Align Die 2 Pos?";
            }
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                if (IsAlignDie1)
                {
                    SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_REF_DIE1);
                }
                else
                {
                    SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_REF_DIE2);
                }
            }
        }

        /// <summary>
        /// Move save Align Die command
        /// </summary>
        public void OnSaveAlignDie()
        {
            string msg = "";
            if (IsAlignDie1)
            {
                msg = "Confirm to save Ref Die 1 XY Position?";
            }
            else
            {
                msg = "Confirm to save Ref Die 2 XY Position?";
            }
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            bool updatedieX = false;
            bool updatedieY = false;

            if (pkgmotorposlist != null)
            {
                foreach (MotorPositionDto pos in pkgmotorposlist)
                {
                                   
                    if (pos.PositionName == "Wafer Table Ref Die1 X Pos")
                    {
                        if (IsAlignDie1)
                        {
                            SavePosData(pos, XPos);
                            updatedieX = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die2 X Pos")
                    {
                        if (IsAlignDie2)
                        {
                            SavePosData(pos, XPos);
                            updatedieX = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die1 Y Pos")
                    {
                        if (IsAlignDie1)
                        {
                            SavePosData(pos, YPos);
                            updatedieY = true;
                        }
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die2 Y Pos")
                    {
                        if (IsAlignDie2)
                        {
                            SavePosData(pos,YPos);
                            updatedieY = true;
                        }
                    }
                    if (updatedieX && updatedieY)
                    {
                        break;
                    }
                }
            }
            // send to ctrl to initialize data
            this.machineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            this.eventAggregator.GetEvent<PackagePageUpdateEvent>().Publish("Done");
        }

        /// <summary>
        /// Move Move Die command
        /// </summary>
        public void OnMoveDie()
        {
            if ((MoveDieRow < 0) || (MoveDieCol < 0))
            {
                MessageBoxView msgbox = new MessageBoxView("Invalid row and col number!");
                msgbox.ShowDialog();
                return;
            }

            string csMsg= string.Format("Confirm to move Wafer Table to Row: {0} , Col: {1}", MoveDieRow, MoveDieCol);

            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
               SendMessageToHandlerForMoveDie(MoveDieRow, MoveDieCol);
             }
        }

        /// <summary>
        /// Move Move Theta command
        /// </summary>
        public void OnMoveTheta()
        {
            string csMsg = string.Format("Confirm To Move Theta To {0} Degree Position?", SelectedDegree);
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(csMsg);
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                switch (SelectedDegree)
                {
                    case 0:
                    {
                        SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_THETA_TO_0_DEGREE_POS);
                        break;
                    }

                    case 90:
                    {
                        SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_THETA_TO_90_DEGREE_POS);
                        break;
                    }

                    case 180:
                    {
                        SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_THETA_TO_180_DEGREE_POS);
                        break;
                    }

                    case 270:
                    {
                        SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_THETA_TO_270_DEGREE_POS);
                        break;
                    }

                    default:
                    {
                        SendMessageToHandler((int)RunClasses.RUN_CLASS_WAFER_TABLE, (int)MessageEnum.MAINT_MV_THETA_TO_0_DEGREE_POS);
                        break;
                    }
                }
            }
        }

        public void SendMessageToHandler(int iModule, int iReplymessage)
        {
            this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
            Thread.Sleep(200);
            this.machineService.SendMessageToHandler(iModule, iReplymessage);
         }

        public void SendMessageToHandlerForJog(int iModule, int iReplymessage,double MoveDistance)
        {
            this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
            Thread.Sleep(200);
            string csMsg = string.Format("{0}:{1},{2},{3}", StringMessageConstData.MC_MESSAGE_SETUPMODULE, iModule, iReplymessage, MoveDistance);
            this.machineService.SendString(csMsg);
        }
        public void SendMessageToHandlerForMoveDie(int Row,int Col)
        {
            this.machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE);
            Thread.Sleep(200);
            string csMsg = string.Format("{0}:{1},{2}", StringMessageConstData.MC_MESSAGE_SETUP_WAFER_MOVEDIE,Row, Col);
            this.machineService.SendString(csMsg);
        }
        /// <summary>
        /// motor status update
        /// </summary>
        /// <param name="motorstatuslist"></param>
        public void OnMotorStatusUpdate(List<MotorStatus> motorstatuslist)
        {
            foreach (MotorStatus status in motorstatuslist)
            {
                string strtemp = status.GetMotorName();//new string(status.MotorName);
                if (strtemp.Contains("Input Table Y-Axis Servo Motor"))
                {
                    YPos = status.MtrPos;
                }
                else if (strtemp.Contains("Input Table X-Axis Servo Motor"))
                {
                    XPos = status.MtrPos;
                }
                else if (strtemp.Contains("Input Table Theta Expansion Stepper Motor"))
                {
                    ThetaPos = status.MtrPos;
                }
            }
        }
        /// <summary>
        /// update motor position and speed 
        /// </summary>
        /// <param name="selectrecipe"></param>
        public void OnRecipeSelect(Tuple<string, string> selectrecipe)
        {
            // update position
            if (selectrecipe == null)
            {
                return;
            }
            if ((selectrecipe.Item2 == "") || (selectrecipe.Item2 == null))
            {
                return;
            }

            LoadedPackageName = selectrecipe.Item2;
            DisplayPackageData(LoadedPackageName);          

        }
        /// <summary>
        /// UpdatePackageDataDispaly
        /// </summary>
        /// <param name="packageservice"></param>
        public void DisplayPackageData(string PackageName)
        {
            pkgmotorposlist = _pkgposservice.FindSome("Package Name", PackageName);
            if (pkgmotorposlist != null)
            {
                foreach (MotorPositionDto pos in pkgmotorposlist)
                {
                    if (pos.PositionName == "Wafer Table Target Die1 X Pos")
                    {
                        TargetDie1XPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Target Die2 X Pos")
                    {
                        TargetDie2XPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Target Die1 Y Pos")
                    {
                        TargetDie1YPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Target Die2 Y Pos")
                    {
                        TargetDie2YPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die1 X Pos")
                    {
                        AlignDie1XPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die2 X Pos")
                    {
                        AlignDie2XPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die1 Y Pos")
                    {
                        AlignDie1YPos = pos.ActualValue;
                    }
                    else if (pos.PositionName == "Wafer Table Ref Die2 Y Pos")
                    {
                        AlignDie2YPos = pos.ActualValue;
                    }
                }
                            
                //update row and col
                var packagelist = this.packageservice.FindSome("Package Name", PackageName);
                if (packagelist.Count > 0)
                {
                    SelectedPackage = packagelist[0];
                }
                if( (packagelist != null) && (packagelist.Count > 0))
                {
                    TargetDie1Col = packagelist[0].TargetDieOneCol;
                    TargetDie2Col = packagelist[0].TargetDieTwoCol;
                    TargetDie1Row = packagelist[0].TargetDieOneRow;
                    TargetDie2Row = packagelist[0].TargetDieTwoRow;

                }
            }
        }
        public void SavePosData(MotorPositionDto posdata, double value)
        {
            posdata.CalculatedValue = value;
            posdata.OffsetValue = 0.0;
            _pkgposservice.UpdateItem(posdata, "Position Name", "PositionName");

            string secsname = string.Format("{0} Calculated Value", posdata.PositionName);
            inifile.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, secsname, value.ToString());

            secsname = string.Format("{0} Offset Value", posdata.PositionName);
            inifile.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, secsname, "0.0");

        }
        /// <summary>
        /// Get run mode status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
                IsPageExpended = false;
        }
        /// <summary>
        /// update selected row nad col
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        public void OnSelectWaferDie(Tuple<int, int> rowcol)
        {
            MoveDieRow = rowcol.Item1;
            MoveDieCol = rowcol.Item2;
        }

        /// <summary>
        /// update package ;ist after delete package
        /// </summary>
        public void OnUpdatePackage(string str)
        {
            DisplayPackageData(LoadedPackageName); 
        }
        /// <summary>
        /// // return true if Die Position is within table ring
        /// </summary>
        /// <param name="iDie"></param>
        /// <param name="iDieType"></param>
        /// <returns></returns>
        public bool IsTableWithinRing(int iDie, int iDieType)
        {
            double dXPos = Math.Abs(XPos - VisionCenterXPos);
            double dYPos = Math.Abs(XPos - VisionCenterYPos);
            double dHypotenuse = Math.Sqrt((dXPos * dXPos) + (dYPos * dYPos));
            double dWaferDiameter = SelectedPackage.WaferSize;// CShareData::m_pRuntimeData->m_waferInfo.GetWaferDiameter();
            double dWaferTableRingDiameter = 0.0;

            if (dWaferDiameter > 304.8) // 13 inch
            {
                dWaferTableRingDiameter = configinifile.GetDoubleW(IniConstData.WAFER_TABLE_SECTION_NAME, "Max Table Ring Safety Diameter For 13 inch", 328.0);
            }
            else if (dWaferDiameter > 203.2 && dWaferDiameter <= 304.8) // 12 inch
            {
                dWaferTableRingDiameter = configinifile.GetDoubleW(IniConstData.WAFER_TABLE_SECTION_NAME, "Max Table Ring Safety Diameter For 12 inch", 309.0);
            }
            else if (dWaferDiameter > 152.4 && dWaferDiameter <= 203.2) // 8 inch
            {
                dWaferTableRingDiameter = configinifile.GetDoubleW(IniConstData.WAFER_TABLE_SECTION_NAME, "Max Table Ring Safety Diameter for 8 inch", 209.0);
            }
            else    // 6 inch
            {
                dWaferTableRingDiameter = configinifile.GetDoubleW(IniConstData.WAFER_TABLE_SECTION_NAME, "Max Table Ring Safety Diameter for 6 inch", 154.0);
            }

            double dRadius = dWaferTableRingDiameter / 2.0;

            if (dHypotenuse < dRadius)
            {
                return true;
            }
            else
            {
                string csMsg = "";
                string csDieType = "";

                if (iDieType == (int)VisionDataNum.TARGET_DIE)
                {
                    csDieType = "Target";
                }
                else
                {
                    csDieType = "Ref";
                }

                csMsg = string.Format("{0} Die {1} XY Position is not inside the Wafer Ring!", csDieType, (iDie + 1));
                MessageBoxView msgbox = new MessageBoxView(csMsg);
                msgbox.ShowDialog();
                return false;
            }
        }
        #endregion

    }
}
