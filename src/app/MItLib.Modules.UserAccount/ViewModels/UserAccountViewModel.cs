using Microsoft.Practices.Prism;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.Prism.Regions;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.Views;
using MitLib.Modules.UserAccount.Events;
using MitLib.Modules.UserAccount.Interfaces;
using MitLib.Modules.UserAccount.Views;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Windows.Input;
using MitLib.Infrastructure.Logging;
using MitLib.Infrastructure.IniFile;
using MitLib.Utility.IniFiles;

namespace MitLib.Modules.UserAccount.ViewModels
{
    [Export]
    public class UserAccountViewModel : ViewModelBase, IHeaderInfoProvider<string>, IActiveAware
    {
        #region Fields
        private IniFile m_guiinifile = new IniFile(IniConstData.GUIDLL_INI);
        private IniFile m_configinifile = new IniFile(IniConstData.CONFIG_INI);
        /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        private readonly IUserAccountService m_UserAccountService;

        /// <summary>
        /// machine service
        /// </summary>
        private readonly IMachineService machineService;

        /// <summary>
        /// language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        private IRegionManager regionManager;
        private IEventAggregator EventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        [ImportingConstructor]
        public UserAccountViewModel(IRegionManager regionManager, IEventAggregator eventAggregator, IMachineService _machineService, IMachineDataService<SecurityLevelDto> _securityservice, IMachineDataService<SubSecurityLevelDto> _subsecurityservice, IUserAccountService useraccountservice, ILanguageSevice _languageservice)
        {
            this.machineService = _machineService;
            this.regionManager = regionManager;
            // for Secsurity Level
            this.securityservice = _securityservice;

            // for Secsurity Level
            this.subsecurityservice = _subsecurityservice;

            m_UserAccountService = useraccountservice;
            this.languageservice = _languageservice;

            ChangePasswordCommand = new DelegateCommand(OnChangePassword);
            UserAccountCommand = new DelegateCommand(OnUserAccount);
            EventAggregator = eventAggregator;

            //{{for testing
            //user.m_nAccountType = User.USER_TYPE.USER_SUPERUSER;
            //user.m_strUserName = "SuperUser";
            //}}

            isaccessright = true;
            SubSecurityList = new List<SubSecurityLevelDto>(subsecurityservice.FindAll());
            SecurityList = new List<SecurityLevelDto>(securityservice.FindAll());

            this.EventAggregator.GetEvent<UserAccountLoginEvent>().Subscribe(OnUserAccountLogin, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);

            UpdateLanguageMenu();
        }

        ~UserAccountViewModel()
        {
            EventAggregator.GetEvent<UserAccountAutoLogoutEvent>().Publish("");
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
        /// User access right
        /// </summary>
        public bool isaccessright
        {
            get { return GetValue(() => isaccessright); }
            set { SetValue(() => isaccessright, value); }
        }

        /// <summary>
        /// Sub Security Data List
        /// </summary>
        public List<SubSecurityLevelDto> SubSecurityList = new List<SubSecurityLevelDto>();

        /// <summary>
        /// Security list
        /// </summary>
        public List<SecurityLevelDto> SecurityList = new List<SecurityLevelDto>();

        public ICommand ChangePasswordCommand { get; set; }

        public ICommand UserAccountCommand { get; set; }

        public string HeaderInfo
        {
            get { return SubSecurityLevelPage.Change_Password; }
        }

        #endregion Public Properties

        public void OnChangePassword()
        {
            //remove region for user account page
            //if (regionManager.Regions[UserRegionNames.UserAccountRegion] != null)
            //{
            //    List<object> views = new List<object>(regionManager.Regions[UserRegionNames.UserAccountRegion].Views);

            //    foreach (object view in views)
            //    {
            //        regionManager.Regions[UserRegionNames.UserAccountRegion].Remove(view);
            //    }
            //}

            //show change my password view dialog
            ChangeMyPasswordWindow mypassword = new ChangeMyPasswordWindow();
            mypassword.UserName = m_UserAccountService.CurrentUserName;
            if (mypassword.ShowDialog() == true)
            {
                m_UserAccountService.UserName = mypassword.UserName;
                m_UserAccountService.NewPassword = mypassword.NewPassword;
                m_UserAccountService.CurrentPassword = mypassword.CurrentPassword;
                m_UserAccountService.ConfirmPassword = mypassword.ConfirmPassword;
                m_UserAccountService.SaveChangeMyPassword();
            }
        }

        public void OnUserAccount()
        {
            if (m_UserAccountService.CurrentUserType == User.USER_TYPE.USER_OPERATOR)
            {
                MessageBoxView messagebox = new MessageBoxView("Operator can not access.Please log in to higher level user to access user account!");
                messagebox.ShowDialog();
                return;
            }
            regionManager.RequestNavigate(UserAccountSubRegionNames.UserAccountRegion,
               new Uri("UserAccountEditView", UriKind.Relative));
        }

        public void OnUserAccountLogin(string str)
        {
            //show change my password view dialog
            LoginWindow mypassword = new LoginWindow();
            // add in default name.
            mypassword.Duration = 5;
            string csDefaultUserName = m_guiinifile.GetString( "Authentication", "Default User Name","Operator",true);
            mypassword.UserName = csDefaultUserName;

            if (m_configinifile.GetBool("Hardware", "Input Bench Debug", "Yes"))
            {
                mypassword.UserName = "imjv";
                mypassword.IsAutoLogoutEnable = false;
            }

            if (mypassword.ShowDialog() == true)
            {
                if (mypassword.UserName == "")
                {
                    MessageBoxView messagebox = new MessageBoxView("Please enter a valid User Name!");
                    messagebox.ShowDialog();
                    return;
                }

                User user = new User();
                user.m_strUserName = mypassword.UserName;
                user.m_strPassword = mypassword.Password;
                if (!m_UserAccountService.UserManagers.AuthenticateUser(user))
                {
                    MessageBoxView messagebox = new MessageBoxView("Invalid Password!");
                    messagebox.ShowDialog();
                    return;
                }
                if (mypassword.IsAutoLogoutEnable)
                {
                    if ((mypassword.Duration < 0) && (mypassword.Duration > 30))
                    {
                        MessageBoxView messagebox = new MessageBoxView("Duration out of range (1-30)min!");
                        messagebox.ShowDialog();
                        return;
                    }
                    m_UserAccountService.IsLogoutEnable = mypassword.IsAutoLogoutEnable;
                    m_UserAccountService.DurationMinutes = mypassword.Duration;
                }
                else
                {
                    m_UserAccountService.IsLogoutEnable = false;
                    m_UserAccountService.DurationMinutes = 0;
                }

                if (user.m_strUserName != m_UserAccountService.CurrentUserName)
                {
                    m_UserAccountService.CurrentUserType = user.m_nAccountType;
                    m_UserAccountService.CurrentUserName = user.m_strUserName;
                    m_UserAccountService.CurrentPassword = user.m_strPassword;

                    SubSecurityList = new List<SubSecurityLevelDto>(subsecurityservice.FindAll());
                    SecurityList = new List<SecurityLevelDto>(securityservice.FindAll());

                    this.EventAggregator.GetEvent<UserAccountUserChangedEvent>().Publish(new Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>>(user, SubSecurityList, SecurityList));
                   
                    string msg = String.Format("User Log In:User-{0},Level-{1}", user.m_strUserName, user.GetUserTypeString(user.m_nAccountType));
                    this.Log().Info(msg);

                    OnUserLogin(user);
                }
            }
        }

        public void OnInitializationDone(bool input)
        {
            User user = new User();
            user.m_nAccountType = User.USER_TYPE.USER_OPERATOR;
            user.m_strUserName = "Operator";

            m_UserAccountService.CurrentUserName = user.m_strUserName;
            m_UserAccountService.CurrentUserType = user.m_nAccountType;

            this.EventAggregator.GetEvent<UserAccountUserChangedEvent>().Publish(new Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>>(user, SubSecurityList, SecurityList));

            OnUserLogin(user);
        }

        /// <summary>
        /// User log in event trigger
        /// </summary>
        /// <param name="user"></param>
        public void OnUserLogin(User user)
        {
            int i = SubSecurityList.FindIndex(x => x.SubPageName == SubSecurityLevelPage.Change_Password);
            if (i < 0) return;

            if ((int)user.m_nAccountType < (int)SubSecurityList[i].SecurityLevel)
            {
                isaccessright = false;
            }
            else
            {
                isaccessright = true;
            }

            if ((int)user.m_nAccountType == (int)User.USER_TYPE.USER_OPERATOR)
            {
                // To hide the InI and Database Folder
                SetIniandDatabaseFolder(false);
            }
            else
            {
                // To show the InI and Database Folder if login as other than Operator
                SetIniandDatabaseFolder(true);
            }
        }

        /// <summary>
        /// SetIniandDatabaseFolder
        /// </summary>
        /// <param name="boShow"></param>
        private void SetIniandDatabaseFolder(bool boShow)
        {
            HideUnHideDirectory("D:\\Machine\\Ini", boShow);
            HideUnHideDirectory("D:\\Machine\\Database", boShow);
            HideUnHideDirectory("D:\\Machine\\DebugLog", boShow);
        }

        public void HideUnHideDirectory(string path, bool bshow)
        {
            var dir = new DirectoryInfo(path);

            if (bshow)
            {
                dir.Attributes |= FileAttributes.Normal;
            }
            else
            {
                //  dir.Attributes = dir.Attributes & ~FileAttributes.Hidden;
                File.SetAttributes(path, FileAttributes.Hidden | FileAttributes.System);
            }
        }

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGChangePassword
        /// </summary>
        public string LGChangePassword
        {
            get { return GetValue(() => LGChangePassword); }
            set { SetValue(() => LGChangePassword, value); }
        }

        /// <summary>
        /// LGUserAccount
        /// </summary>
        public string LGUserAccount
        {
            get { return GetValue(() => LGUserAccount); }
            set { SetValue(() => LGUserAccount, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGChangePassword = languageservice.GetSetupLanguageName("Change Password");
            LGUserAccount = languageservice.GetSetupLanguageName("User Account");
        }
        #endregion
    }
}