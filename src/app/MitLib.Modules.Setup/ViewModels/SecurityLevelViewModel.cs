// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecurityLevelViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   The security level view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.ViewModels
{
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Windows.Input;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Logging;

    /// <summary>
    ///     The security level view model.
    /// </summary>
    [Export]
    public class SecurityLevelViewModel : ViewModelBase, IActiveAware
    {
        #region private Properties

        private GUILogData guilog = new GUILogData("Saving Security Level Parameters", "Page Name");
        private GUILogData subguilog = new GUILogData("Saving Security Level Parameters", "Sub Page Name");

        private List<SubSecurityLevelDto> subsecurityB4Update = new List<SubSecurityLevelDto>();
        private List<SecurityLevelDto> securityB4Update = new List<SecurityLevelDto>();

        
        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator eventAggregator { get; set; }

        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> _service;

        /// <summary>
        ///     The _subservice.
        /// </summary>
        private readonly IMachineDataService<SubSecurityLevelDto> _subservice;

        private IList<SubSecurityLevelDto> m_subSecurityList;

        #endregion private Properties

        #region Constructors and Destructors

        [ImportingConstructor]
        public SecurityLevelViewModel(IEventAggregator _eventAggregator, IMachineDataService<SecurityLevelDto> service, IMachineDataService<SubSecurityLevelDto> subservice)
        {
            eventAggregator = _eventAggregator;
            // for Secsurity Level
            _service = service;
            UpdateSecurityLevelList();
            // for Sub Secsurity Level
            _subservice = subservice;
            UpdateSubSecurityLevelList();

            IsDirty = false;
            CmdSave = new DelegateCommand(SaveSecurityLevel);
            CmdUndo = new DelegateCommand(UndoSecurityLevel);

            IsSubDirty = false;
            CmdSubSave = new DelegateCommand(SaveSubSecurityLevel);
            CmdSubUndo = new DelegateCommand(UndoSubSecurityLevel);

            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            isaccessright = true;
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
                if (value)
                {
                    if (!isaccessright)
                    {
                        MessageBoxView messagebox = new MessageBoxView("Unauthorized User ! Please Login As a Higher Level!!");
                        messagebox.ShowDialog();
                        return;
                    }
                }
            }
        }

        #endregion Active Page Properties and function

        #region Public Properties

        /// <summary>
        ///     Gets or sets the save Security Level command.
        /// </summary>
        public ICommand CmdSave { get; set; }

        /// <summary>
        ///     Gets or sets the Undo Security Level command.
        /// </summary>
        public ICommand CmdUndo { get; set; }

        /// <summary>
        ///     Gets or sets the save Sub Security Level command.
        /// </summary>
        public ICommand CmdSubSave { get; set; }

        /// <summary>
        ///     Gets or sets the Undo Sub Security Level command.
        /// </summary>
        public ICommand CmdSubUndo { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty.
        /// </summary>
        public bool IsDirty
        {
            get { return GetValue(() => IsDirty); }
            set { SetValue(() => IsDirty, value); }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty for sub security level.
        /// </summary>
        public bool IsSubDirty
        {
            get { return GetValue(() => IsSubDirty); }
            set { SetValue(() => IsSubDirty, value); }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether is dirty for sub security level.
        /// </summary>
        public SecurityLevelDto SelectSecurityLevel
        {
            get { return GetValue(() => SelectSecurityLevel); }
            set { SetValue(() => SelectSecurityLevel, value); }
        }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<SecurityLevelDto> UpdateSecurityList
        {
            get { return GetValue(() => UpdateSecurityList); }
            set { SetValue(() => UpdateSecurityList, value); }
        }

        /// <summary>
        ///     Gets or sets the Input list.
        /// </summary>
        public ObservableCollection<SubSecurityLevelDto> UpdateSubSecurityList
        {
            get { return GetValue(() => UpdateSubSecurityList); }
            set { SetValue(() => UpdateSubSecurityList, value); }
        }

        /// <summary>
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        public string HeaderInfo
        {
            get { return SubSecurityLevelPage.Security_Level; }
        }

        #endregion Public Properties



        #region Methods

        /// <summary>
        /// The save security level.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        public void SaveSecurityLevel()
        {
            int i = 0;
            foreach (SecurityLevelDto c in UpdateSecurityList)
            {
                _service.Update(c);
                guilog.LogDifferences(securityB4Update[i], c);
                securityB4Update[i] = c.DeepCopy();
                i++;
            }
            this.Log().InfoFormat("Successful to Save Security Level Data at Security Level Setting Page!");

            IsDirty = false;
        }

        /// <summary>
        /// The save sub security level.
        /// </summary>
        /// <param name="list">
        /// The list.
        /// </param>
        public void SaveSubSecurityLevel()//TOCHECK UI changes doesn't update
        {
            int i = 0;
            foreach (SubSecurityLevelDto c in m_subSecurityList)
            {
                _subservice.Update(c);
                subguilog.LogDifferences(subsecurityB4Update[i], c);
                subsecurityB4Update[i] = c.DeepCopy();
                i++;
            }
            this.Log().InfoFormat("Successful to Save SubSecurity Level Data at Security Level Setting Page!");

            IsSubDirty = false;
        }

        /// <summary>
        /// Undo security level
        /// </summary>
        public void UndoSecurityLevel()
        {
            UpdateSecurityLevelList();
            IsDirty = false;
        }

        /// <summary>
        /// Undo sub security level
        /// </summary>
        public void UndoSubSecurityLevel()
        {
            UpdateSubSecurityLevelList();
            IsSubDirty = false;
        }

        /// <summary>
        /// update current security level list
        /// </summary>
        public void UpdateSecurityLevelList()
        {
            if (securityB4Update.Count > 0)
            {
                securityB4Update.Clear();
            }
            var securityList = _service.FindAll();
            UpdateSecurityList = new ObservableCollection<SecurityLevelDto>(securityList);
            foreach (SecurityLevelDto securitylevel in securityList)
            {
                securitylevel.PropertyChanged += SecurityLevelPropertyChanged;
                securityB4Update.Add(securitylevel.DeepCopy());
            }
        }

        /// <summary>
        /// update origin undo security level list
        /// </summary>
        public void UpdateSubSecurityLevelList()
        {
            if (subsecurityB4Update.Count > 0)
            {
                subsecurityB4Update.Clear();
            }
            m_subSecurityList = _subservice.FindAll();
            UpdateSubSecurityList = new ObservableCollection<SubSecurityLevelDto>(m_subSecurityList);
            foreach (SubSecurityLevelDto subsecuritylevel in m_subSecurityList)
            {
                subsecuritylevel.PropertyChanged += SubSecurityLevelPropertyChanged;
                subsecurityB4Update.Add(subsecuritylevel.DeepCopy());
            }
        }

        /// <summary>
        /// User Log In access right
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            var subsecuritylist = Datalist.Item2;
            User user = Datalist.Item1;
            int i = subsecuritylist.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Security_Level);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)subsecuritylist[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }
        }

        /// <summary>
        /// The Security level_ property changed.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        private void SecurityLevelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
        }

        /// <summary>
        /// The Security level_ property changed.
        /// </summary>
        /// <param name="sender">
        /// The sender.
        /// </param>
        /// <param name="e">
        /// The e.
        /// </param>
        private void SubSecurityLevelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsSubDirty = true;
        }

        #endregion Methods
    }
}