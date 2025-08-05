using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Behavior;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.DataEnum;
using MitLib.Infrastructure.Enums;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Logging;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows.Threading;
using System.Threading;
using System.Linq;
using System.Timers;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;

namespace MitLib.Modules.Core.ViewModels
{
    [Export]
    public class HeaderViewModel : ViewModelBase
    {
        /// <summary>
        ///     The run mode state mapper.
        /// </summary>
        ///       
        //private static System.Timers.Timer uiTimer;
        private bool bCheckMessageDisplay = true;
        private int iItemIndex = 0;
        private int m_nIntervalElapse = 0;
        private const int tmrIntervalMS = 200;  // 

        private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
        private HashSet<string> MainMessageDisplayList = new HashSet<string>();

        private readonly EnumMapper<RunModeEnum> runmodeStateMapper = new EnumMapper<RunModeEnum>();

        private IRecipeService _recipeService;

        /// <summary>
        /// the service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        private IEventAggregator EventAggregator { get; set; }

        private List<int> WarningId = new List<int>();

        private IniFile configinifile = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// 
        /// </summary>
        protected HeaderViewModel()
        {
        }

        ~HeaderViewModel()
        {
            if (_lock != null)
                _lock.Dispose();
        }

        [ImportingConstructor]
        public HeaderViewModel(IEventAggregator eventAggregator, IRecipeService recipeService, ILanguageSevice _languageservice)
        {
            UpdateTime();
            _recipeService = recipeService;
            this.languageservice = _languageservice;
            CurrentLotName = "";
            CurrentRecipeName = _recipeService.GetCurrentRecipeName();
            CurrentPackageName = "";
            LoginLevel = "Operator";
            MachineName = "Model: " + configinifile.GetString("Machine", "Machine Model", "IM311");

            CreateTimer();

            this.EventAggregator = eventAggregator;
            this.EventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeUpdated, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<LotStartedEvent>().Subscribe(OnLotStarted, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineMainMessageUpdateEvent>().Subscribe(OnMainMessageStatus, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<AlarmUpdateEvent>().Subscribe(this.OnWarningUpdateReceived, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<MachineMainDiplayUpdateEvent>().Subscribe(this.OnMachineMainDiplayUpdate, ThreadOption.UIThread);

            RunMode = "Idle";
            MainMessageDisplay = "";

            UpdateLanguageMenu();

            SWVersion = configinifile.GetString("App Version", "Version", "V1.0.0.0");
        }


        public string SWVersion
        {
            get { return GetValue(() => SWVersion); }
            set { SetValue(() => SWVersion, value); }
        }

        public string MainMessageDisplay
        {
            get { return GetValue(() => MainMessageDisplay); }
            set { SetValue(() => MainMessageDisplay, value); }
        }

        public string LoginLevel
        {
            get { return GetValue(() => LoginLevel); }
            set { SetValue(() => LoginLevel, value); }
        }

        public string LoginUserName
        {
            get { return GetValue(() => LoginUserName); }
            set { SetValue(() => LoginUserName, value); }
        }

        public String CurrentDateTime
        {
            get { return GetValue(() => CurrentDateTime); }
            set { SetValue(() => CurrentDateTime, value); }
        }

        public string CurrentRecipeName
        {
            get { return GetValue(() => CurrentRecipeName); }
            set { SetValue(() => CurrentRecipeName, value); }
        }

        public string CurrentPackageName
        {
            get { return GetValue(() => CurrentPackageName); }
            set { SetValue(() => CurrentPackageName, value); }
        }

        public string CurrentLotName
        {
            get { return GetValue(() => CurrentLotName); }
            set { SetValue(() => CurrentLotName, value); }
        }

        public string RunMode
        {
            get { return GetValue(() => RunMode); }
            set { SetValue(() => RunMode, value); }
        }

        public string MachineName
        {
            get { return GetValue(() => MachineName); }
            set { SetValue(() => MachineName, value); }
        }

        /// <summary>
        /// configure folder to hide
        /// </summary>
        public static readonly string[] HiddenFoldersOrFiles =
        {
            @"D:\Machine\Ini",
            @"D:\Machine\Database",
            @"D:\Machine\DebugLog",
        };

        /// <summary>
        /// create interval timer for display refresh
        /// </summary>
        protected void CreateTimer()
        {
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(tmrIntervalMS) };
            t.Tick += (s, ev) => RefreshDisplay();
            t.Start();
        }

        /// <summary>
        /// refresh display items
        /// </summary>
        public void RefreshDisplay()
        {
            // update display time
            UpdateTime();
            // update display message
            UpdateMainMsgDisplay(1000 / tmrIntervalMS); // update interval 1s
        }

        public void OnMainMessageStatus(string msg)
        {
            //MainMessageDisplay = msg;
            UpdateMessageDisplayToList(msg);
        }

        /// <summary>
        /// The recipe update event
        /// </summary>
        /// <param name="recipe"></param>
        public void OnRecipeUpdated(Tuple<string, string> recipe)
        {
            CurrentRecipeName = recipe.Item1;
            CurrentPackageName = recipe.Item2;
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User struserdata = Datalist.Item1;
            string usertype = "(" + struserdata.GetUserTypeString(struserdata.m_nAccountType) + ")";
            string username = struserdata.m_strUserName;
            LoginUserName = username + "\n" + usertype;
            SetFileSecurity((struserdata.m_nAccountType == User.USER_TYPE.USER_SUPERUSER), HiddenFoldersOrFiles);
        }

        /// <summary>
        /// the lot started event
        /// </summary>
        public void OnLotStarted(LotInfo lotinfo)
        {
            CurrentLotName = lotinfo.LotNumber;
        }

        public void OnRunModeStatus(RunModeEnum runmode)
        {
            RunMode = this.runmodeStateMapper.StringValue(runmode);
            if (runmode == RunModeEnum.MCINITIALIZED)
            {
                // clear all warning and alarm message;
                AlarmInfo alarmInfo = new AlarmInfo(-1, 0);
                this.EventAggregator.GetEvent<AlarmUpdateEvent>().Publish(alarmInfo);
            }
        }

        public void OnWarningUpdateReceived(AlarmInfo alarmInfo)
        {
            if (!Enum.IsDefined(typeof(SYSTEM_WARNING), alarmInfo.Id))
            {
                return;
            }
            //
            if (alarmInfo.State == 1)
            {
                int a = this.WarningId.Find(x => x == alarmInfo.Id);
                if (a == 0)
                {
                    this.WarningId.Add(alarmInfo.Id);
                    string str = GetWarningMsgDisplay(alarmInfo.Id);
                    UpdateMessageDisplayToList(str);
                }

            }
            else
            {
                int a = this.WarningId.Find(x => x == alarmInfo.Id);
                if (a > 0)
                {
                    this.WarningId.Remove(alarmInfo.Id);
                    string str = GetWarningMsgDisplay(alarmInfo.Id);
                    UpdateMessageDisplayToList(str, false);
                }

            }
        }

        public void OnMachineMainDiplayUpdate(Tuple<bool, string> msgdata)
        {
            //  MainMessageDisplay = msg;
            if (msgdata.Item1 == true)
            {
                UpdateMessageDisplayToList(msgdata.Item2);
            }
            else
            {
                UpdateMessageDisplayToList(msgdata.Item2, false);
            }
        }

        /// <summary>
        /// convert to warning msg id
        /// </summary>
        /// <param name="iswitchid"></param>
        /// <returns></returns>
        public string GetWarningMsgDisplay(int id)
        {
            string warnTxt = String.Empty;

            bool defined = Enum.IsDefined(typeof(SYSTEM_WARNING), id);

            if (!defined)
            {
                return warnTxt;
            }

            // defined.. try to decode the description
            SYSTEM_WARNING eId = (SYSTEM_WARNING)id;

            warnTxt = eId.ToDescription();

            if (String.IsNullOrEmpty(warnTxt))
                warnTxt = eId.ToString();

            return warnTxt;
        }

        /// <summary>
        /// add / remove display message to / from hashset list
        /// </summary>
        /// <param name="str"></param>
        /// <param name="bAdd"></param>
        public void UpdateMessageDisplayToList(string str, bool bAdd = true)
        {
            if (str == "")
            {
                return;
            }

            _lock.EnterWriteLock();

            try
            {
                bCheckMessageDisplay = false;
                if (bAdd)
                {
                    MainMessageDisplayList.Add(str);
                }
                else
                {
                    MainMessageDisplayList.Remove(str);
                }


                bCheckMessageDisplay = true;
            }

            finally
            {
                if (_lock.IsWriteLockHeld)
                    _lock.ExitWriteLock();
            }
        }

        /// <summary>
        /// set file security attributes
        /// </summary>
        /// <param name="toBeViewable"></param>
        /// <param name="ProtectTheseFolders"></param>
        private void SetFileSecurity(bool toBeViewable, string[] ProtectTheseFolders)
        {
            foreach (string folder in ProtectTheseFolders)
            {
                Directory.CreateDirectory(folder);
                if (toBeViewable)
                    File.SetAttributes(folder, (File.GetAttributes(folder) & ~(FileAttributes.Hidden)));
                else
                    File.SetAttributes(folder, (File.GetAttributes(folder) | (FileAttributes.Hidden)));

            }
        }

        /// <summary>
        /// update display time
        /// </summary>
        public void UpdateTime()
        {
            CurrentDateTime = DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString();
            CurrentDateTime = DateTime.Now.ToString("dd MMM yyyy hh:mm:ss");
        }

        /// <summary>
        /// retrieve item to display from hashset list
        /// </summary>
        /// <param name="nIntervalCount"></param>
        private void UpdateMainMsgDisplay(int nIntervalCount)
        {
            if (m_nIntervalElapse++ < nIntervalCount)
            {
                return;
            }

            m_nIntervalElapse = 0;

            _lock.EnterReadLock();
            try
            {
                if (bCheckMessageDisplay)
                {
                    if (MainMessageDisplayList.Count > 0)
                    {
                        if (iItemIndex >= MainMessageDisplayList.Count)
                        {
                            iItemIndex = 0;
                        }
                        //
                        string strtemp = MainMessageDisplayList.ElementAtOrDefault(iItemIndex);
                        if (strtemp != null)
                        {
                            MainMessageDisplay = strtemp;
                        }
                        //
                        iItemIndex++;
                    }
                    else
                    {
                        MainMessageDisplay = "";
                        iItemIndex = 0;
                    }
                }
            }
            finally
            {
                if (_lock.IsReadLockHeld)
                    _lock.ExitReadLock();
            }

        }

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGStart
        /// </summary>
        public string LGRecipe
        {
            get { return GetValue(() => LGRecipe); }
            set { SetValue(() => LGRecipe, value); }
        }

        /// <summary>
        /// LGLot
        /// </summary>
        public string LGLot
        {
            get { return GetValue(() => LGLot); }
            set { SetValue(() => LGLot, value); }
        }

        /// <summary>
        /// LGPackage
        /// </summary>
        public string LGPackage
        {
            get { return GetValue(() => LGPackage); }
            set { SetValue(() => LGPackage, value); }
        }

        /// <summary>
        /// LGDate
        /// </summary>
        public string LGDate
        {
            get { return GetValue(() => LGDate); }
            set { SetValue(() => LGDate, value); }
        }

        /// <summary>
        /// LGRunMode
        /// </summary>
        public string LGRunMode
        {
            get { return GetValue(() => LGRunMode); }
            set { SetValue(() => LGRunMode, value); }
        }

        /// <summary>
        /// UpdateLanguageHeader
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGRecipe = languageservice.GetMainViewLanguageName("Recipe:");
            LGLot = languageservice.GetMainViewLanguageName("Lot:");
            LGPackage = languageservice.GetMainViewLanguageName("Pkg.:");
            LGDate = languageservice.GetMainViewLanguageName("Date:");
            LGRunMode = languageservice.GetMainViewLanguageName("Run Mode");
        }
        #endregion
    }


    public class WarningMessage
    {
        public int Id;
        public int state;

        public WarningMessage()
        {
            Id = 0;
            state = 0;
        }
    }

}