// --------------------------------------------------------------------------------------------------------------------
// <copyright file="VirtualHomeViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Virtual Home View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Threading;
    using System.Windows.Input;
    using MitLib.Infrastructure.Models;

    /// <summary>
    /// VirtualHomeViewModel
    /// </summary>
    [Export]
    public class VirtualHomeViewModel : ViewModelBase, IActiveAware
    {
        #region Fields
        private GUILogData guilog = new GUILogData("Saving Virtual Home Parameters", "Motor Name");

        /// <summary>
        /// Position service
        /// </summary>
        private readonly IMachineDataService<MotorDto> motorservice;
        /// </summary>
        private readonly IMachineService m_MachineService;

        /// <summary>
        /// Config ini file
        /// </summary>
        private IniFile m_McIniFile = new IniFile(IniConstData.MACHINE_INI);

        /// <summary>
        ///     The profile _service.
        /// </summary>
        private readonly IMachineDataService<MotorProfileDto> m_MtrProfService;

        private List<double> m_OrgMotorData = new List<double>();

        private List<string> m_sortedMotorName = new List<string>();

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="VirtualHomeViewModel"/> class.
        /// </summary>

        [ImportingConstructor]
        public VirtualHomeViewModel(IMachineService _machineService,
            IMachineDataService<MotorProfileDto> _profileservice,
            IMachineDataService<MotorDto> _motorservice)
        {
            this.motorservice =_motorservice;

            this.m_MachineService = _machineService;
            this.m_MtrProfService = _profileservice;

            this.cmdUndo = new DelegateCommand(this.OnUndo);
            this.cmdSave = new DelegateCommand(this.OnSave);
            this.cmdLoadedCommand = new DelegateCommand(this.onLoaded);
            this.cmdUnLoadedCommand = new DelegateCommand(this.onUnloaded);

            List<MotorProfileDto> motorprofilelist = new List<MotorProfileDto>();
            motorProfilelist = m_MtrProfService.FindAll();

            SortMotorListByMotorIndex();
            UpdateMotorNameList();

            IsDataValid = true;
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

        public bool IsDataValid
        {
            get { return GetValue(() => IsDataValid); }
            set { SetValue(() => IsDataValid, value); }
        }

        public int ErrorCounter
        {
            get { return GetValue(() => ErrorCounter); }
            set
            {
                SetValue(() => ErrorCounter, value);
                IsDataValid = ErrorCounter == 0;
            }
        }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Virtual_Home;
            }
        }

        /// <summary>
        /// Gets or sets the View Event Log command.
        /// </summary>
        public ICommand cmdUndo { get; set; }

        /// <summary>
        /// Gets or sets the Save command.
        /// </summary>
        public ICommand cmdSave { get; set; }

        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdLoadedCommand { get; set; }

        /// <summary>
        /// Gets or sets the Loaded Command.
        /// </summary>
        public ICommand cmdUnLoadedCommand { get; set; }

        public ObservableCollection<MotorVirtualHome> MotorVirtualHomeList
        {
            get
            {
                return this.GetValue(() => this.MotorVirtualHomeList);
            }

            set
            {
                this.SetValue(() => this.MotorVirtualHomeList, value);
            }
        }

        /// <summary>
        ///  the pkg motor Profile list
        /// </summary>
        public IList<MotorProfileDto> motorProfilelist { get; private set; }

        #endregion Public Properties

        #region Public Methods

        public void UpdateMotorNameList()
        {
            List<MotorVirtualHome> m_VHomelist = new List<MotorVirtualHome>();
            m_OrgMotorData.Clear();
            foreach (string name in m_sortedMotorName)
            {
                int index = m_VHomelist.FindIndex(x => x.MotorName == name);
                if (index < 0)
                {
                    MotorVirtualHome m_VHome = new MotorVirtualHome();

                    m_VHome.VirtualHome = m_McIniFile.GetDouble(IniConstData.VIRTUAL_HOME_SECTION_NAME, name, 0.0, true);
                    m_VHome.MotorName = name;
                    m_VHomelist.Add(m_VHome);
                    m_OrgMotorData.Add(m_VHome.VirtualHome);
                }
            }
            MotorVirtualHomeList = new ObservableCollection<MotorVirtualHome>(m_VHomelist);
        }

        private void SortMotorListByMotorIndex()
        {
            //string PnPModuleName = m_MachineService.GetModuleName((int)ModdulesDotH.Modules.MODULE_PNP);


            // prepare list to exclude
            List<MotorDto> exclusionList = new List<MotorDto>();

            //var pnpModule = motorservice.FindSome("Module Name", PnPModuleName).ToList();
           
            List<string> motorNames = m_MtrProfService.FindColumn("Motor Name").OfType<string>().ToList();
            List<int> indexes = new List<int>();

            try
            {
                // Sort Motor list by Motor ID and filter out the repeated motor
                var motorProfilelistTemp = motorProfilelist.OrderBy(MotorProfileDto => int.Parse(MotorProfileDto.MotorName.Substring(1, 2))).ToList().Distinct();

                m_sortedMotorName.Clear();
                foreach (MotorProfileDto motorprofile in motorProfilelistTemp)
                {
                    if (!exclusionList.Exists(x => x.MotorName == motorprofile.MotorName))
                    {
                        // not under exclusion, add to display
                        m_sortedMotorName.Add(motorprofile.MotorName);
                    }
                }
            }
            catch (Exception e)
            {
                this.Log().Error("Sort Motor name in Virtual Home exception: " + e.ToString());
            }
        }

        public void UpdateOrgVirtualHome()
        {
            for (int i = 0; i < MotorVirtualHomeList.Count; i++)
            {
                MotorVirtualHomeList[i].VirtualHome = m_OrgMotorData[i];
            }
        }

        /// <summary>
        /// Undo command function
        /// </summary>
        public void OnUndo()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you really want to undo the changes?", "Virtual Home: Confirm");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }
            UpdateOrgVirtualHome();
        }

        /// <summary>
        /// Save command function
        /// </summary>
        public void OnSave()
        {
            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView("Do you really want to save changes?", "Virtual Home: Confirm");
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == false)
            {
                return;
            }

            WriteVirtualHomeToIniFile();
            this.m_MachineService.SendCommand(CommandString.CMD_INITPARAMETERS);
            Thread.Sleep(1000);
            MessageBoxView msgBox = new MessageBoxView("Save Data is completed!");
            msgBox.Title = "Virtual Home: Message";
            msgBox.ShowDialog();
        }

        /// <summary>
        /// Updata Virtual Home Data Status
        /// </summary>
        public bool IsVirtualHomeDataChanged()
        {
            for (int i = 0; i < MotorVirtualHomeList.Count; i++)
            {
                if (this.MotorVirtualHomeList[i].VirtualHome != m_OrgMotorData[i])
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Updata Virtual Home Data Status
        /// </summary>
        public bool LogVirtualHomeDataChanged()
        {
            for (int i = 0; i < MotorVirtualHomeList.Count; i++)
            {
                if (this.MotorVirtualHomeList[i].VirtualHome != m_OrgMotorData[i])
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Get Current Trace Data Status
        /// </summary>
        public void WriteVirtualHomeToIniFile()
        {
            // write virtual home
            int i = 0;
            foreach (MotorVirtualHome virtualhome in MotorVirtualHomeList)
            {
                m_McIniFile.IniWriteValue(IniConstData.VIRTUAL_HOME_SECTION_NAME, virtualhome.MotorName, virtualhome.VirtualHome.ToString());
                //m_OrgMotorData[i] = virtualhome.VirtualHome;
                m_OrgMotorData[i] = (double)guilog.UpdateFieldData(virtualhome.MotorName, "VirtualHomeValue", m_OrgMotorData[i], virtualhome.VirtualHome);

                i++;
            }
        }

        /// <summary>
        /// Get Current Trace Data Status
        /// </summary>
        public void onLoaded()
        {
            UpdateMotorNameList();
        }

        public void onUnloaded()
        {
            if (IsVirtualHomeDataChanged())
            {
                OnSave();
            }
        }

        #endregion Public Methods
    }

    /// <summary>
    ///  MotorVirtualHome class
    /// </summary>
    public class MotorVirtualHome : ViewModelBase
    {
        /// <summary>
        ///
        /// </summary>
        public MotorVirtualHome()
        {
            MotorName = "";
            VirtualHome = 0.0;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="copyFrom"></param>
        public MotorVirtualHome(MotorVirtualHome copyFrom)
        {
            this.MotorName = copyFrom.MotorName;
            this.VirtualHome = copyFrom.VirtualHome;
        }

        public string MotorName
        {
            get
            {
                return this.GetValue(() => this.MotorName);
            }

            set
            {
                this.SetValue(() => this.MotorName, value);
            }
        }

        public double VirtualHome
        {
            get
            {
                return this.GetValue(() => this.VirtualHome);
            }

            set
            {
                this.SetValue(() => this.VirtualHome, value);
            }
        }
    }
}