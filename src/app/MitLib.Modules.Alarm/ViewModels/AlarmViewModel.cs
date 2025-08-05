// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The alarm view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Alarm.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Alarm.Properties;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Linq;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;
    using MitLib.Modules.SecsGem.Events;

    /// <summary>
    ///     The alarm view model.
    /// </summary>
    [Export]
    public class AlarmViewModel : ViewModelBase, IActiveAware
    {
        #region Private Fields

        private IniFile m_inifile = new IniFile(IniConstData.GUIDLL_INI);
        private IEventAggregator m_EventAggregator;
        private readonly IAlarmService m_alarmService;

        /// <summary>
        /// the service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        private string m_alarmImgDir = Resources.AlarmImgDirectory;
        private bool m_bIsActive;

        #endregion Private Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmViewModel" /> class.
        ///     Parameterless constructor for design time
        /// </summary>
        public AlarmViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmViewModel"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public AlarmViewModel(IEventAggregator eventAggregator, IAlarmService _alarmService, ILanguageSevice _languageservice)
        {
            m_EventAggregator = eventAggregator;
            m_alarmService = _alarmService;
            languageservice = _languageservice;

            CmdNextCategoryLevel = new DelegateCommand(ChangeCategoryLevel);
            CmdSaveChanges = new DelegateCommand(SaveEditedAlarmInfo);

            AlarmList = new ObservableCollection<AlarmDto>();
            m_EventAggregator.GetEvent<AlarmDisplayEvent>().Subscribe(AlarmUpdateEventReceived, ThreadOption.UIThread);

            IsOffline = false;
            IsEditMode = false;

            UpdateLanguageMenu();
        }

        #endregion Constructors and Destructors

        #region Public Properties

        public bool IsActive
        {
            get { return m_bIsActive; }
            set
            {
                if (value)
                    UpdateSelectedAlarmInfo(false);
               // else
                   // EnquireToSaveChanges();
                m_bIsActive = value;
            }
        }

        public event EventHandler IsActiveChanged;

        public ICommand CmdNextCategoryLevel { get; set; }

        public ICommand CmdSaveChanges { get; set; }

        /// <summary>
        ///     Gets or sets the alarm list.
        /// </summary>
        public ObservableCollection<AlarmDto> AlarmList
        {
            get { return GetValue(() => AlarmList); }
            set { SetValue(() => AlarmList, value); }
        }

        public bool IsEnableSave
        {
            get { return GetValue(() => IsEnableSave); }
            set { SetValue(() => IsEnableSave, value); }
        }

        public AlarmDto CurrentAlarmItem
        {
            get { return GetValue(() => CurrentAlarmItem); }
            set
            {
                if (value != null)
                {
                    //EnquireToSaveChanges();
                    SetValue(() => CurrentAlarmItem, value);
                    AlarmMsgImg = FindImgFile(value.MessageId);
                    UpdateSelectedAlarmInfo(false);
                }
            }
        }

        public string SelectedAlarmMsg
        {
            get { return GetValue(() => SelectedAlarmMsg); }
            set
            {
                SetValue(() => SelectedAlarmMsg, value);
                IfAlarmInfoEdited();
            }
        }

        public string SelectedAlarmRemedy
        {
            get { return GetValue(() => SelectedAlarmRemedy); }
            set
            {
                SetValue(() => SelectedAlarmRemedy, value);
                IfAlarmInfoEdited();
            }
        }

        public int SelectedAlarmCategory
        {
            get { return GetValue(() => SelectedAlarmCategory); }
            set
            {
                SetValue(() => SelectedAlarmCategory, value);
                IfAlarmInfoEdited();
            }
        }

        public ImageSource AlarmMsgImg
        {
            get { return GetValue(() => AlarmMsgImg); }
            set { SetValue(() => AlarmMsgImg, value); }
        }

        public bool IsEditMode
        {
            get { return GetValue(() => IsEditMode); }
            set { SetValue(() => IsEditMode, value); }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is off line.
        /// </summary>
        public bool IsOffline
        {
            get { return GetValue(() => IsOffline); }
            set
            {
                if (value)
                {
                    if (AlarmList.Count > 0)
                    {
                        MessageBoxView msgbox = new MessageBoxView("Alarm Message is displaying. Can not display offline!");
                        msgbox.ShowDialog();
                        return;
                    }
                }
                SetValue(() => IsOffline, value);
                if (IsOffline)
                {
                    this.Log().Debug(@"ToggleOfflineEdit");
                    var alarmList = m_alarmService.GetAlarmDataList();
                    AlarmList = new ObservableCollection<AlarmDto>(alarmList);
                }
                else
                {
                    AlarmList.Clear();
                    ClearAlarmDetailDisplay();
                }
            }
        }

        #endregion Public Properties

        #region Public Methods and Operators
        public void ClearAlarmDetailDisplay()
        {
            if (SelectedAlarmMsg != null)
            {
                IsEnableSave = false;
                IsEditMode = false;
                SelectedAlarmMsg = "";
            }
            if (SelectedAlarmRemedy != null)
            {
                IsEnableSave = false;
                IsEditMode = false;
                SelectedAlarmRemedy = "";
            }
            if (IsOffline)
            {
                IsOffline = false;
            }
        }
        /// <summary>
        /// The alarm update event received.
        /// </summary>
        /// <param name="alarmInfo">
        /// The alarm info.
        /// </param>
        public void AlarmUpdateEventReceived(AlarmInfo alarmInfo)
        {
            ClearAlarmDetailDisplay();

            if (alarmInfo.Id == -1)// for restart button for clear all alarm and warning message
            {
                m_EventAggregator.GetEvent<UpdateAlarmAtLotMessageDataEvent>().Publish(alarmInfo);// update Lot Message Data table
                //   AlarmList.Clear();
                ClearAllAlarm();
                this.Log().InfoFormat("Clear All Alarm and warning.");
                return;
            }
            if (alarmInfo.Id == -2)// for reset alarm button for clear all alarm message
            {
                List<AlarmDto> warninglist = new List<AlarmDto>();

                foreach (AlarmDto alarm in AlarmList)
                {
                    if (alarm.AlarmType != AlarmType.Jam)
                    {
                        warninglist.Add(alarm);
                    }
                }

                AlarmList = new ObservableCollection<AlarmDto>(warninglist);
                this.Log().InfoFormat("Clear All Alarm without warning.");
                m_EventAggregator.GetEvent<UpdateAlarmAtLotMessageDataEvent>().Publish(alarmInfo);// update Lot Message Data table

                return;
            }

            if (alarmInfo.State == 1)
            {
                if (!IsAlarmExist(alarmInfo))
                {
                    AlarmList.Add(alarmInfo.AlarmDto);
                    m_EventAggregator.GetEvent<UpdateAlarmAtLotMessageDataEvent>().Publish(alarmInfo);// update Lot Message Data table

                    if (alarmInfo.Id > 20)
                    {
                        m_EventAggregator.GetEvent<MachineReceivedAlarmWarningEvent>().Publish("");
                        m_EventAggregator.GetEvent<SecsgemAlarmEvent>().Publish(new Tuple<string, string>(Convert.ToString(alarmInfo.AlarmDto.Id), alarmInfo.AlarmDto.Message));
                    }
                }
                this.Log().InfoFormat("Display Alarm: {0},{1},{2}", alarmInfo.AlarmDto.AlarmType, alarmInfo.AlarmDto.Id, alarmInfo.AlarmDto.Message);
            }
            else
            {
                if (AlarmList.Count == 0)
                {
                    return;
                }
                bool bfind = false;
                AlarmDto oldAlarm = new AlarmDto();
                foreach (AlarmDto alarm in AlarmList)
                {
                    if (alarm.Id == alarmInfo.Id)
                    {
                        oldAlarm = alarm;
                        bfind = true;
                    }
                }
                // AlarmDto oldAlarm = AlarmList.Single(x => x.Id == alarmInfo.Id);
                if (bfind)
                {
                    AlarmList.Remove(oldAlarm);
                    m_EventAggregator.GetEvent<UpdateAlarmAtLotMessageDataEvent>().Publish(alarmInfo);// update Lot Message Data table
                    this.Log().DebugFormat("Clear Alarm: {0}", alarmInfo.Id);
                }
            }
        }

        /// <summary>
        /// Clear all alarm except system warning
        /// </summary>
        public void ClearAllAlarm()
        {
            List<AlarmDto> warningList = new List<AlarmDto>();

            foreach (AlarmDto alarm in AlarmList)
            {
                if ((alarm.AlarmType == AlarmType.Warning) && (alarm.Id < 15))
                {
                    warningList.Add(alarm);
                }
            }

            AlarmList = new ObservableCollection<AlarmDto>(warningList);
        }

        #endregion Public Methods and Operators

        #region Private Methods

        private void EnquireToSaveChanges()
        {
            if (IsEnableSave)
            {
                ConfirmMessageBoxView confirmBox = new ConfirmMessageBoxView("Do you want to save the edited information?");
                confirmBox.ShowDialog();
                if (confirmBox.DialogResult == true)
                    UpdateSelectedAlarmInfo(true);
            }
        }

        private void ChangeCategoryLevel()
        {
            SelectedAlarmCategory = (SelectedAlarmCategory < Enum.GetNames(typeof(AlarmCategory)).Length - 1) ? ++SelectedAlarmCategory : 0;
        }

        private void SaveEditedAlarmInfo()
        {
            UpdateSelectedAlarmInfo(true);
        }

        private ImageSource FindImgFile(string fileName)
        {
            string[] imgExt = new string[] { ".jpg", ".png", ".bmp" };
            string rootPath = m_inifile.GetString("Alarm Image", "Alarm Image Path Folder", m_alarmImgDir);
            Directory.CreateDirectory(rootPath);
            string[] files = Directory.GetFiles(rootPath, fileName + ".*");

            if (files.Length > 0)
            {
                foreach (string file in files)
                {
                    string ext = Path.GetExtension(file);
                    if (imgExt.Contains(ext))
                        return new BitmapImage(new Uri(file, UriKind.Absolute));
                }
            }
            return null;
        }

        private bool IsAlarmExist(AlarmInfo alarm)
        {
            foreach (AlarmDto alm in AlarmList)
            {
                if (alm.Id == alarm.Id)
                {
                    return true;
                }
            }
            return false;
        }

        private AlarmInfo IsAlarmInfoExist(AlarmInfo alarm)
        {
            AlarmInfo ainfo = null;
            foreach (AlarmDto alm in AlarmList)
            {
                if (alm.Id == alarm.Id)
                {
                    ainfo = new AlarmInfo(alarm.Id, alarm.State);
                    ainfo.AlarmDto = alm;
                    return ainfo;
                }
            }
            return ainfo;
        }

        private void IfAlarmInfoEdited()
        {
            if (CurrentAlarmItem == null)
            {
                IsEnableSave = false;
                return;
            }
            if (CurrentAlarmItem.Message != SelectedAlarmMsg || CurrentAlarmItem.Remedy1 != SelectedAlarmRemedy || CurrentAlarmItem.AlarmCategory != SelectedAlarmCategory)
                IsEnableSave = true;
            else
                IsEnableSave = false;
        }

        private void UpdateSelectedAlarmInfo(bool isEditedToSave)
        {
            if (CurrentAlarmItem == null)
                return;
            if (isEditedToSave)
            {
                CurrentAlarmItem.Message = SelectedAlarmMsg;
                CurrentAlarmItem.Remedy1 = SelectedAlarmRemedy;
                CurrentAlarmItem.AlarmCategory = SelectedAlarmCategory;

                m_alarmService.Update(CurrentAlarmItem);
            }
            else
            {
                SelectedAlarmMsg = CurrentAlarmItem.Message;
                SelectedAlarmRemedy = CurrentAlarmItem.Remedy1;
                SelectedAlarmCategory = CurrentAlarmItem.AlarmCategory;
            }
            IsEnableSave = false;
        }

        #endregion Private Methods

        #region public LanguageProperties and  Methods

        /// <summary>
        /// LGMessage
        /// </summary>
        public string LGMessage
        {
            get { return GetValue(() => LGMessage); }
            set { SetValue(() => LGMessage, value); }
        }

        /// <summary>
        /// LGRemedy
        /// </summary>
        public string LGRemedy
        {
            get { return GetValue(() => LGRemedy); }
            set { SetValue(() => LGRemedy, value); }
        }

        public string LGMessageList
        {
            get { return GetValue(() => LGMessageList); }
            set { SetValue(() => LGMessageList, value); }
        }

        /// <summary>
        /// LGDiagram
        /// </summary>
        public string LGDiagram
        {
            get { return GetValue(() => LGDiagram); }
            set { SetValue(() => LGDiagram, value); }
        }

        /// <summary>
        /// LGModule
        /// </summary>
        public string LGModule
        {
            get { return GetValue(() => LGModule); }
            set { SetValue(() => LGModule, value); }
        }

        /// <summary>
        /// LGCategory
        /// </summary>
        public string LGCategory
        {
            get { return GetValue(() => LGCategory); }
            set { SetValue(() => LGCategory, value); }
        }

        /// <summary>
        /// LGOffline
        /// </summary>
        public string LGOffline
        {
            get { return GetValue(() => LGOffline); }
            set { SetValue(() => LGOffline, value); }
        }

        public string LGEdit
        {
            get { return GetValue(() => LGEdit); }
            set { SetValue(() => LGEdit, value); }
        }

        /// <summary>
        /// LGSave
        /// </summary>
        public string LGSave
        {
            get { return GetValue(() => LGSave); }
            set { SetValue(() => LGSave, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGMessage = languageservice.GetAlarmsLanguageName("Message") + ":";
            LGRemedy = languageservice.GetAlarmsLanguageName("Remedy");
            LGMessageList = languageservice.GetAlarmsLanguageName("Message List");
            LGDiagram = languageservice.GetAlarmsLanguageName("Diagram");
            LGModule = languageservice.GetAlarmsLanguageName("Module") + ":";
            LGCategory = languageservice.GetAlarmsLanguageName("Category") + ":";
            LGOffline = languageservice.GetAlarmsLanguageName("Offline");
            LGEdit = languageservice.GetAlarmsLanguageName("Edit");
            LGSave = languageservice.GetAlarmsLanguageName("Save");
        }
        #endregion
    }
}