// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataLogAllInputIODisplayViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The DataLog All Input IO Display View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Maintenance.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Modules.Maintenance.Data;
    using Properties;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Windows.Input;

    [Export]
    public class DataLogAllInputIODisplayViewModel : ViewModelBase, IActiveAware
    {
        #region Public Properties

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return Resources.TabHeaderAllInputIODisplay;
            }
        }

        #endregion Public Properties

        #region Fields

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<IOInputDto> service;

        /// <summary>
        /// the language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public DataLogAllInputIODisplayViewModel(IEventAggregator eventAggregator, IMachineDataService<IOInputDto> _service, IMachineService _machineService, ILanguageSevice _languageservice)
        {
            this.service = _service;
            this.machineService = _machineService;
            this.languageservice = _languageservice;
            // UpdateAllIOList();
            addinputList = new List<IOInputDto>();

            this.CmdAdd = new DelegateCommand(this.OnAddInputIO);
            this.CmdRemove = new DelegateCommand(this.OnRemoveInputIO);

            this.cmdLoadPage = new DelegateCommand(this.OnLoadPage);
            this.cmdUnLoadPage = new DelegateCommand(this.OnUnloadPage);

            IsAdd = false;
            IsRemove = false;
            eventAggregator.GetEvent<MMFInputStatusEvent>().Subscribe(this.OnInputStatusUpdate, ThreadOption.UIThread, false, x => this.IsActive & this.m_bPageLoaded);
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
                if (value == true)
                {
                    UpdateAllIOList();
                }
            }
        }

        #endregion Active Page Properties and function

        private readonly IMachineService machineService;

        public ICommand cmdLoadPage { get; set; }
        public ICommand cmdUnLoadPage { get; set; }

        private bool m_bPageLoaded = false;
        private bool m_bRefreshIOStarted = false;

        private void OnLoadPage()
        {
            Console.WriteLine("Page load");

            m_bPageLoaded = true;
            if (IsActive)
                StartRefreshIO(true);
        }

        private void OnUnloadPage()
        {
            Console.WriteLine("Page Unload");
            m_bPageLoaded = false;

            if (m_bRefreshIOStarted)
            {
                StartRefreshIO(false);
            }
        }

        /// <summary>
        /// trigger control to start / stop update io to shm
        /// </summary>
        /// <param name="bStart"></param>
        private void StartRefreshIO(bool bStart)
        {
            machineService.SendPostWinMsgToHandler(MessageConstantData.WM_ON_GUI_TO_HANDLER, (int)MessageEnum.HGUI_REFRESH_INPUTS, bStart ? 1 : 0);
            m_bRefreshIOStarted = bStart;
        }

        #region Properties

        /// <summary>
        ///     Gets or sets the add input IO from all IO list.
        /// </summary>
        public ICommand CmdAdd { get; set; }

        /// <summary>
        ///     Gets or sets the add input IO from add list.
        /// </summary>
        public ICommand CmdRemove { get; set; }

        /// <summary>
        ///     Gets or sets the add input list.
        /// </summary>
        public List<IOInputDto> addinputList { get; set; }

        /// <summary>
        ///     Gets or sets the all input list.
        /// </summary>
        public IList<IOInputDto> allinputList { get; set; }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<IOInputDto> AllIOInputList
        {
            get
            {
                return this.GetValue(() => this.AllIOInputList);
            }

            set
            {
                this.SetValue(() => this.AllIOInputList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<IOInputDto> AddIOInputList
        {
            get
            {
                return this.GetValue(() => this.AddIOInputList);
            }

            set
            {
                this.SetValue(() => this.AddIOInputList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the select add Input IO.
        /// </summary>
        public IOInputDto SelectAddInputIO
        {
            get
            {
                return this.GetValue(() => this.SelectAddInputIO);
            }

            set
            {
                this.SetValue(() => this.SelectAddInputIO, value);
                IsAdd = true;
                IsRemove = false;
            }
        }

        /// <summary>
        ///     Gets or sets the select remove Input IO.
        /// </summary>
        public IOInputDto SelectRemoveInputIO
        {
            get
            {
                return this.GetValue(() => this.SelectRemoveInputIO);
            }

            set
            {
                this.SetValue(() => this.SelectRemoveInputIO, value);
                IsAdd = false;
                IsRemove = true;
            }
        }

        /// <summary>
        ///     Gets or sets the select add buttom enable/disable.
        /// </summary>
        public bool IsAdd
        {
            get
            {
                return this.GetValue(() => this.IsAdd);
            }

            set
            {
                this.SetValue(() => this.IsAdd, value);
            }
        }

        /// <summary>
        ///     Gets or sets the select remove buttom enable/disable.
        /// </summary>
        public bool IsRemove
        {
            get
            {
                return this.GetValue(() => this.IsRemove);
            }

            set
            {
                this.SetValue(() => this.IsRemove, value);
            }
        }

        #endregion Properties

        #region Public Methods and Operators

        public void UpdateAllIOList()
        {
            var inputList = this.service.FindAll();
            if (allinputList == null)
            {
                allinputList = new List<IOInputDto>();
            }
            else
            {
                allinputList.Clear();
            }

            foreach (IOInputDto Input in inputList)
            {
                if (Input.DisplayDisable == "False")
                {
                    allinputList.Add(Input);
                }
            }
            UpdateAllInputList();
        }

        public void OnAddInputIO()
        {
            if (SelectAddInputIO == null)
            {
                return;
            }

            foreach (IOInputDto input in addinputList)
            {
                if (input.InputName == SelectAddInputIO.InputName)
                {
                    return;
                }
            }

            addinputList.Add(SelectAddInputIO);
            UpdateAddInputList();
            IsAdd = false;
            IsRemove = false;
        }

        public void OnRemoveInputIO()
        {
            if (SelectRemoveInputIO == null)
            {
                return;
            }

            List<IOInputDto> removeiolist = new List<IOInputDto>();
            foreach (IOInputDto input in addinputList)
            {
                if (input.InputName != SelectRemoveInputIO.InputName)
                {
                    removeiolist.Add(input);
                }
            }

            addinputList = removeiolist;

            this.AddIOInputList.Clear();

            UpdateAddInputList();

            IsAdd = false;
            IsRemove = false;
        }

        /// <summary>
        /// update in put status from MMF
        /// </summary>
        /// <param name="inputlist"></param>
        public void OnInputStatusUpdate(List<InputStatus> inputlist)
        {
            foreach (InputStatus status in inputlist)
            {
                string strtemp = status.GetInputName();//new string(status.InputName);

                foreach (IOInputDto input in this.addinputList)
                {
                    if (input.InputName == strtemp)
                    {
                        input.InputStatus = Convert.ToBoolean(status.Status) ? IOStatus.On : IOStatus.Off;
                        break;
                    }
                }
                UpdateAddInputList();

                // Only need to refresh IO states on AddInputList
                //foreach (IOInputDto input in this.allinputList)
                //{
                //    if (input.InputName == strtemp)
                //    {
                //        if (Convert.ToBoolean(status.Status) == true)
                //        {
                //            input.InputStatus = IOStatus.On;
                //        }
                //        else
                //        {
                //            input.InputStatus = IOStatus.Off;
                //        }
                //        break;
                //    }
                //}
                //UpdateAllInputList();
            }
        }

        public void UpdateAllInputList()
        {
            if (allinputList == null)
            {
                return;
            }

            this.AllIOInputList = new ObservableCollection<IOInputDto>(allinputList);
        }

        public void UpdateAddInputList()
        {
            this.AddIOInputList = new ObservableCollection<IOInputDto>(addinputList);
        }

        #endregion Public Methods and Operators

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGSelectedInputIODisplay
        /// </summary>
        public string LGSelectedInputIODisplay
        {
            get { return GetValue(() => LGSelectedInputIODisplay); }
            set { SetValue(() => LGSelectedInputIODisplay, value); }
        }

        /// <summary>
        /// LGAllInputIODisplay
        /// </summary>
        public string LGAllInputIODisplay
        {
            get { return GetValue(() => LGAllInputIODisplay); }
            set { SetValue(() => LGAllInputIODisplay, value); }
        }

        /// <summary>
        /// LGAdd
        /// </summary>
        public string LGAdd
        {
            get { return GetValue(() => LGAdd); }
            set { SetValue(() => LGAdd, value); }
        }

        /// <summary>
        /// LGRemove
        /// </summary>
        public string LGRemove
        {
            get { return GetValue(() => LGRemove); }
            set { SetValue(() => LGRemove, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGSelectedInputIODisplay = languageservice.GetMaintenanceLanguageName("Selected Input IO Display");
            LGAllInputIODisplay = languageservice.GetMaintenanceLanguageName("All Input IO Display");
            LGAdd = languageservice.GetMaintenanceLanguageName("Add");
            LGRemove = languageservice.GetMaintenanceLanguageName("Remove");
        }
        #endregion
    }
}