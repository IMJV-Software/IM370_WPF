using Microsoft.Practices.Prism.Events;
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
using System.Linq;
using System.Timers;

namespace MitLib.Modules.UserAccount.Services
{
    [Export(typeof(IUserAccountService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class UserAccountService : IUserAccountService
    {
        /// <summary>
        ///     The _service.
        /// </summary>
        ///  /// <summary>
        ///     The _service.
        /// </summary>
        private readonly IMachineDataService<SecurityLevelDto> securityservice;

        private readonly IMachineDataService<SubSecurityLevelDto> subsecurityservice;
        private IEventAggregator EventAggregator { get; set; }
        private User m_user = new User();
        private UserManager m_usermanager = new UserManager();
        private List<User> m_userList = new List<User>();
        private string _username;
        private string _currentusername;

        // private string _newusername;
        private string _newpassword;

        private string _currentpassword;
        private string _confirmpassword;
        private string _usertype;

        // private string _newusertype;
        private bool _isenabled;

        private int _duration;
        private User.USER_TYPE _currentuserType;
        private DateTime startTime = new DateTime();
        private TimeSpan timeSpent = new TimeSpan();

        [ImportingConstructor]
        public UserAccountService(IEventAggregator eventAggregator, IMachineDataService<SecurityLevelDto> _securityservice, IMachineDataService<SubSecurityLevelDto> _subsecurityservice)
        {
            // for Secsurity Level
            this.securityservice = _securityservice;
            // for Secsurity Level
            this.subsecurityservice = _subsecurityservice;

            m_user.m_strUserName = "Operator";
            m_user.m_nAccountType = User.USER_TYPE.USER_OPERATOR;
            CurrentUserName = m_user.m_strUserName;
            CurrentUserType = m_user.m_nAccountType;
            DurationMinutes = 0;
            EventAggregator = eventAggregator;
            eventAggregator.GetEvent<UserAccountAutoLogoutEvent>().Subscribe(OnUserAccountAutoLogout, ThreadOption.UIThread);
            eventAggregator.GetEvent<InitializationDoneEvent>().Subscribe(OnInitializationDone, ThreadOption.UIThread);
        }

        public void OnUserAccountAutoLogout(string str)
        {
        }

        public void OnInitializationDone(bool input)
        {
            System.Timers.Timer myTimer = new System.Timers.Timer();
            myTimer.Elapsed += new ElapsedEventHandler(OnTimer);
            myTimer.Interval = 100;
            myTimer.AutoReset = true;
            myTimer.Enabled = true;
        }

        public bool CheckDefaultUser(string username)
        {
            if (username == "SuperUser"
                || username == "Engineer"
                || username == "Technician"
                || username == "Operator")
            {
                return true;
            }
            else
                return false;
        }

        public bool SaveChangeMyPassword()
        {
            string strPassword = CurrentPassword;
            m_user.EncryptPassword(ref strPassword);

            var ExistingUser = m_usermanager.GetUserList().Find(o => o.m_strUserName == UserName);

            // check that current password is correct
            if (strPassword != ExistingUser.m_strPassword)
            {
                MessageBoxView messagebox = new MessageBoxView("Incorrect current password!");
                messagebox.ShowDialog();
                return false;
            }

            // check if the new password and confirm new password is the same
            if (NewPassword != ConfirmPassword)
            {
                MessageBoxView messagebox = new MessageBoxView("Invalid new password!");
                messagebox.ShowDialog();
                return true;
            }

            strPassword = NewPassword;
            m_user.EncryptPassword(ref strPassword);

            User EditedUser = new User();

            EditedUser.m_strUserName = ExistingUser.m_strUserName;
            EditedUser.m_strPassword = strPassword;
            EditedUser.m_nAccountType = ExistingUser.m_nAccountType;

            if (m_usermanager.EditUser(ExistingUser, EditedUser))
            {
                return true;
            }
            else
            {
                MessageBoxView messagebox = new MessageBoxView("Fail to change new user account!");
                messagebox.ShowDialog();
                return false;
            }
        }

        public UserManager UserManagers
        {
            get { return m_usermanager; }
            set { m_usermanager = value; }
        }

        public string UserName
        {
            get { return _username; }
            set
            {
                if (_username != value)
                {
                    _username = value;
                }
            }
        }

        public string CurrentUserName
        {
            get { return _currentusername; }
            set
            {
                if (_currentusername != value)
                {
                    _currentusername = value;
                }
            }
        }

        public string UserType
        {
            get { return _usertype; }
            set
            {
                if (_usertype != value)
                {
                    _usertype = value;
                }
            }
        }

        public string NewPassword
        {
            get { return _newpassword; }
            set
            {
                if (_newpassword != value)
                {
                    _newpassword = value;
                }
            }
        }

        public string CurrentPassword
        {
            get { return _currentpassword; }
            set
            {
                if (_currentpassword != value)
                {
                    _currentpassword = value;
                }
            }
        }

        public string ConfirmPassword
        {
            get { return _confirmpassword; }
            set
            {
                if (_confirmpassword != value)
                {
                    _confirmpassword = value;
                }
            }
        }

        public bool IsLogoutEnable
        {
            get { return _isenabled; }
            set { _isenabled = value; }
        }

        public int DurationMinutes
        {
            get { return _duration; }
            set
            {
                _duration = value;
                if ((IsLogoutEnable) && (_duration > 0))
                {
                    startTime = DateTime.Now;
                }
            }
        }

        public User.USER_TYPE CurrentUserType
        {
            get { return _currentuserType; }
            set { _currentuserType = value; }
        }

        /// <summary>
        /// On Timer
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        public void OnTimer(Object source, ElapsedEventArgs e)
        {
            if (DurationMinutes > 0)
            {
                timeSpent = DateTime.Now - startTime;
                if (timeSpent.TotalMilliseconds > (DurationMinutes * 60 * 1000))
                {
                    DurationMinutes = 0;
                    CurrentUserType = User.USER_TYPE.USER_OPERATOR;
                    CurrentUserName = "Operator";

                    User user = new User();
                    user.m_nAccountType = User.USER_TYPE.USER_OPERATOR;
                    user.m_strUserName = "Operator";

                    List<SubSecurityLevelDto> SubSecurityList = subsecurityservice.FindAll().ToList();

                    List<SecurityLevelDto> SecurityList = securityservice.FindAll().ToList();
                    this.EventAggregator.GetEvent<UserAccountUserChangedEvent>().Publish(new Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>>(user, SubSecurityList, SecurityList));
                }
            }
        }

        /// <summary>
        /// If user account is valid and account level is equal or above engineer level
        /// true : login level equal / above engineer
        /// false : level below engineer
        /// </summary>
        /// <returns></returns>
        public bool IsUserAccountLoginOK(User.USER_TYPE minUserLevel = User.USER_TYPE.USER_ENGINEER)
        {
            //show change my password view dialog
            LoginWindow mypassword = new LoginWindow();
            mypassword.Duration = 0;
            mypassword.IsVisibleDuration = false;
            if (mypassword.ShowDialog() == true)  // ok
            {
                if (mypassword.UserName == "")
                {
                    MessageBoxView messagebox = new MessageBoxView("Please enter a valid User Name!");
                    messagebox.ShowDialog();
                    return false;
                }

                User user = new User();
                user.m_strUserName = mypassword.UserName;
                user.m_strPassword = mypassword.Password;
                if (!UserManagers.AuthenticateUser(user))
                {
                    MessageBoxView messagebox = new MessageBoxView("Invalid Password!");
                    messagebox.ShowDialog();
                    return false;
                }

                IsLogoutEnable = false;
                DurationMinutes = 0;

                if (user.m_nAccountType < minUserLevel)
                {
                    return false;
                }
                return true;
            }
            //cancel
            return false;
        }
    }
}