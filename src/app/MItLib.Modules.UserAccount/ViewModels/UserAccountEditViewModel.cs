using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Win32;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.Events;
using MitLib.Infrastructure.Views;
using MitLib.Modules.UserAccount.Interfaces;
using MitLib.Modules.UserAccount.Views;
using MITUserAccounts;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using MitLib.Infrastructure.Interfaces;

namespace MitLib.Modules.UserAccount.ViewModels
{
    [Export]
    public class UserAccountEditViewModel : ViewModelBase
    {
        private readonly IUserAccountService m_UserAccountService;

        /// <summary>
        /// language service
        /// </summary>
        private readonly ILanguageSevice languageservice;

        [Import]
        public IRegionManager regionManager;

        [ImportingConstructor]
        public UserAccountEditViewModel(IEventAggregator eventAggregator, IUserAccountService useraccountservice, ILanguageSevice _languageservice)
        {
            VisibleImport = "Visible";
            VisibleExport = "Visible";//"Hidden";
            m_UserAccountService = useraccountservice;
            this.languageservice = _languageservice;

            UpdateUserList = LoadCollectionData();
            NewCommand = new DelegateCommand(OnNewCommand);
            ChangeNameCommand = new DelegateCommand(OnChangeNameCommand);
            ChangePasswordCommand = new DelegateCommand(OnChangePassword);
            ChangeAccountCommand = new DelegateCommand(OnChangeAccountCommand);
            DeleteCommand = new DelegateCommand(OnDeleteCommand);
            ExitCommand = new DelegateCommand(OnExitCommand);
            ImportCommand = new DelegateCommand(OnImportCommand);
            ExportCommand = new DelegateCommand(OnExportCommand);
            eventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            UpdateLanguageMenu();
        }

        public ICommand NewCommand { get; set; }
        public ICommand ChangeNameCommand { get; set; }
        public ICommand ChangePasswordCommand { get; set; }
        public ICommand ChangeAccountCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ExitCommand { get; set; }
        public ICommand ImportCommand { get; set; }
        public ICommand ExportCommand { get; set; }

        public class UserDetail
        {
            public int ID { get; set; }
            public string UserName { get; set; }
            public string UserType { get; set; }
        }

        public List<UserDetail> UpdateUserList
        {
            get { return GetValue(() => UpdateUserList); }

            set { SetValue(() => UpdateUserList, value); }
        }

        private List<UserDetail> LoadCollectionData()
        {
            List<UserDetail> users = new List<UserDetail>();
            List<User> m_userList = new List<User>();
            m_userList = m_UserAccountService.UserManagers.GetUserList();
            for (int i = 0; i < m_userList.Count; i++)
            {
                if (m_userList[i].m_nAccountType <= m_UserAccountService.CurrentUserType)
                {
                    users.Add(new UserDetail()
                    {
                        ID = i + 1,
                        UserName = m_userList[i].m_strUserName,
                        UserType = m_userList[i].GetUserTypeString(m_userList[i].m_nAccountType)
                    });
                }
            }
            return users;
        }

        public void OnNewCommand()
        {
            User m_user = new User();
            //show New user view dialog
            NewUserView newuser = new NewUserView();
            if (newuser.ShowDialog() == true)
            {
                // check all data are entered correctly
                if (newuser.UserName == "")
                {
                    MessageBoxView messagebox = new MessageBoxView("Please enter a valid User Name!");
                    messagebox.ShowDialog();

                    return;
                }

                if (newuser.Password != newuser.ConfirmPassword)
                {
                    MessageBoxView messagebox = new MessageBoxView("The 2 passwords entered are not the same!");
                    messagebox.ShowDialog();
                    return;
                }

                m_user.m_nAccountType = m_user.GetUserTypeEnum(newuser.UserType);
                m_user.m_strUserName = newuser.UserName;
                m_user.m_strPassword = newuser.Password;

                int nIndex = 0;
                // check that there's no existing user with the same name
                if (m_UserAccountService.UserManagers.IsUserExist(m_user, ref nIndex))
                {
                    MessageBoxView messagebox = new MessageBoxView(string.Format("User [{0}] already exist.\nPlease choose another user name.", m_user.m_strUserName));
                    messagebox.ShowDialog();
                    return;
                }

                if (!m_UserAccountService.UserManagers.AddUser(m_user))
                {
                    MessageBoxView messagebox = new MessageBoxView("Fail to add new User!");
                    messagebox.ShowDialog();
                    return;
                }
                UpdateUserList = LoadCollectionData();
            }
        }

        public void OnChangeNameCommand()
        {
            if (CurrentUserItem == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select a user!");
                messagebox.ShowDialog();
                return;
            }
            //show New user view dialog
            ChangeUserNameWindow changeuser = new ChangeUserNameWindow();
            changeuser.CurrentUserName = CurrentUserItem.UserName;
            if (changeuser.ShowDialog() == true)
            {
                //check if deleting your account// later put in
                if (m_UserAccountService.CurrentUserName == changeuser.CurrentUserName)
                {
                    MessageBoxView messagebox = new MessageBoxView("Cannot change current user name!");
                    messagebox.ShowDialog();
                    return;
                }

                if ((changeuser.NewUserName == null) || (changeuser.NewUserName.Length < 3))
                {
                    MessageBoxView messagebox = new MessageBoxView("Please enter a valid new user name!");
                    messagebox.ShowDialog();
                    return;
                }

                var ExistingUser = m_UserAccountService.UserManagers.GetUserList().Find(o => o.m_strUserName == changeuser.CurrentUserName);

                User user = new User();
                user.m_strUserName = changeuser.NewUserName;
                user.m_nAccountType = ExistingUser.m_nAccountType;
                user.m_strPassword = ExistingUser.m_strPassword;

                // check that there's no existing user with the same name
                int nIndex = 0;
                if (m_UserAccountService.UserManagers.IsUserExist(user, ref nIndex))
                {
                    MessageBoxView messagebox = new MessageBoxView(string.Format("User [{0}] already exist.\nPlease choose another user name!", user.m_strUserName));
                    messagebox.ShowDialog();
                    return;
                }

                if (m_UserAccountService.CheckDefaultUser(changeuser.CurrentUserName))
                {
                    MessageBoxView messagebox = new MessageBoxView("Cannot change default users' names!");
                    messagebox.ShowDialog();
                    return;
                }

                User EditedUser = new User();

                EditedUser.m_strUserName = changeuser.NewUserName;
                EditedUser.m_nAccountType = ExistingUser.m_nAccountType;
                EditedUser.m_strPassword = ExistingUser.m_strPassword;

                if (!m_UserAccountService.UserManagers.EditUser(ExistingUser, EditedUser))
                {
                    MessageBoxView messagebox = new MessageBoxView("Fail to change new user name!");
                    messagebox.ShowDialog();
                    return;
                }
                UpdateUserList = LoadCollectionData();
            }
        }

        public void OnChangePassword()
        {
            if (CurrentUserItem == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select a user!");
                messagebox.ShowDialog();
                return;
            }
            //show change my password view dialog
            ChangeMyPasswordWindow mypassword = new ChangeMyPasswordWindow();
            mypassword.UserName = CurrentUserItem.UserName;
            if (mypassword.ShowDialog() == true)
            {
                m_UserAccountService.UserName = mypassword.UserName;
                m_UserAccountService.NewPassword = mypassword.NewPassword;
                m_UserAccountService.CurrentPassword = mypassword.CurrentPassword;
                m_UserAccountService.ConfirmPassword = mypassword.ConfirmPassword;
                m_UserAccountService.SaveChangeMyPassword();
            }
        }

        public void OnChangeAccountCommand()
        {
            // check if there's any item selected
            if (CurrentUserItem == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select a user!");
                messagebox.ShowDialog();
                return;
            }
            //show change my password view dialog
            ChangeAccountTypeWindow myaccount = new ChangeAccountTypeWindow();
            myaccount.UserName = CurrentUserItem.UserName;
            myaccount.UserType = CurrentUserItem.UserType;
            if (myaccount.ShowDialog() == true)
            {
                if (m_UserAccountService.CurrentUserName == myaccount.UserName)
                {
                    MessageBoxView messagebox = new MessageBoxView("Cannot change current user type!");
                    messagebox.ShowDialog();
                    return;
                }

                if (m_UserAccountService.CheckDefaultUser(myaccount.UserName))
                {
                    MessageBoxView messagebox = new MessageBoxView("Cannot change default users' account type!");
                    messagebox.ShowDialog();
                    return;
                }

                User EditedUser = new User();

                // need to use another method to locate the selected user
                var ExistingUser = m_UserAccountService.UserManagers.GetUserList().Find(o => o.m_strUserName == myaccount.UserName);

                EditedUser.m_strUserName = ExistingUser.m_strUserName;
                EditedUser.m_strPassword = ExistingUser.m_strPassword;
                EditedUser.m_nAccountType = ExistingUser.GetUserTypeEnum(myaccount.NewUserType);

                if (!m_UserAccountService.UserManagers.EditUser(ExistingUser, EditedUser))
                {
                    MessageBoxView messagebox = new MessageBoxView("Fail to update new account type!");
                    messagebox.ShowDialog();
                    return;
                }
                UpdateUserList = LoadCollectionData();
            }
        }

        public void OnDeleteCommand()
        {
            // check if there's any item selected
            if (CurrentUserItem == null)
            {
                MessageBoxView messagebox = new MessageBoxView("Please select a user!");
                messagebox.ShowDialog();
                return;
            }
            var user = m_UserAccountService.UserManagers.GetUserList().Find(o => o.m_strUserName == CurrentUserItem.UserName);
            if (m_UserAccountService.CheckDefaultUser(user.m_strUserName))
            {
                MessageBoxView messagebox = new MessageBoxView("Cannot delete default users!");
                messagebox.ShowDialog();
                return;
            }

            //check if deleting your account// later put in
            if (m_UserAccountService.CurrentUserName == CurrentUserItem.UserName)
            {
                MessageBoxView messagebox = new MessageBoxView("Cannot delete own account!");
                messagebox.ShowDialog();
                return;
            }

            ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(string.Format("Confirm to delete user [{0}]?", CurrentUserItem.UserName));
            confirmmessagebox.ShowDialog();
            if (confirmmessagebox.DialogResult == true)
            {
                //  need to use another method to locate the selected user
                if (!m_UserAccountService.UserManagers.DeleteUser(user))
                {
                    MessageBoxView messagebox = new MessageBoxView("Fail to delete user!");
                    messagebox.ShowDialog();
                    return;
                }
            }
            UpdateUserList = LoadCollectionData();
        }

        public void OnExitCommand()
        {
            if (regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion] != null)
            {
                List<object> views = new List<object>(regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion].Views);

                foreach (object view in views)
                {
                    regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion].Remove(view);
                }
            }
        }

        public void OnImportCommand()
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "*.mdb|*.*";
            if (open.ShowDialog() == true)
            {
                int nResult = m_UserAccountService.UserManagers.ImportList(open.FileName);

                if (nResult == 1)
                {
                    MessageBoxResult dr = MessageBox.Show("Confirm to overwrite user accounts?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (dr == MessageBoxResult.Yes)
                    {
                        m_UserAccountService.UserManagers.OverwriteList();
                        UpdateUserList = LoadCollectionData();
                        MessageBoxView messagebox = new MessageBoxView("User Accounts Imported Successfully!");
                        messagebox.ShowDialog();
                    }
                }
                else if (nResult == 2)
                {
                    MessageBoxView messagebox = new MessageBoxView("Invalid file format!\nImport failed!");
                    messagebox.ShowDialog();
                }
                else if (nResult == 0)
                {
                    MessageBoxView messagebox = new MessageBoxView("Empty file!\nImport failed!");
                    messagebox.ShowDialog();
                }
            }
        }

        public void OnExportCommand()
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "*.mdb|*.*";

            if (save.ShowDialog() == true)
            {
                if (m_UserAccountService.UserManagers.ExportList(save.FileName.Contains(".mdb") ? save.FileName : save.FileName + ".mdb"))
                {
                    MessageBoxView messagebox = new MessageBoxView("User Accounts Exported Successfully!");
                    messagebox.ShowDialog();
                }
            }
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;

            //if (m_UserAccountService.CurrentUserType == User.USER_TYPE.USER_OPERATOR)
            //{
            //    //remove region for user account page
            //    if (regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion] != null)
            //    {
            //        List<object> views = new List<object>(regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion].Views);

            //        foreach (object view in views)
            //        {
            //            regionManager.Regions[UserAccountSubRegionNames.UserAccountRegion].Remove(view);
            //        }
            //    }
            //}
            UpdateUserList = LoadCollectionData();
        }

        public string VisibleImport
        {
            set
            {
                SetValue(() => VisibleImport, value);
            }
            get
            {
                return GetValue(() => VisibleImport);
            }
        }

        public string VisibleExport
        {
            set
            {
                SetValue(() => VisibleExport, value);
            }
            get
            {
                return GetValue(() => VisibleExport);
            }
        }

        public UserDetail CurrentUserItem
        {
            get { return GetValue(() => CurrentUserItem); }

            set { SetValue(() => CurrentUserItem, value); }
        }

        #region public LanguageProperties and Methods

        /// <summary>
        /// LGMITUserAccount
        /// </summary>
        public string LGMITUserAccount
        {
            get { return GetValue(() => LGMITUserAccount); }
            set { SetValue(() => LGMITUserAccount, value); }
        }

        /// <summary>
        /// LGNew
        /// </summary>
        public string LGNew
        {
            get { return GetValue(() => LGNew); }
            set { SetValue(() => LGNew, value); }
        }

        /// <summary>
        /// LGChangeName
        /// </summary>
        public string LGChangeName
        {
            get { return GetValue(() => LGChangeName); }
            set { SetValue(() => LGChangeName, value); }
        }

        /// <summary>
        /// LGChangePassword
        /// </summary>
        public string LGChangePassword
        {
            get { return GetValue(() => LGChangePassword); }
            set { SetValue(() => LGChangePassword, value); }
        }

        /// <summary>
        /// LGChangeAccount
        /// </summary>
        public string LGChangeAccount
        {
            get { return GetValue(() => LGChangeAccount); }
            set { SetValue(() => LGChangeAccount, value); }
        }

        /// <summary>
        /// LGDelete
        /// </summary>
        public string LGDelete
        {
            get { return GetValue(() => LGDelete); }
            set { SetValue(() => LGDelete, value); }
        }

        /// <summary>
        /// LGExit
        /// </summary>
        public string LGExit
        {
            get { return GetValue(() => LGExit); }
            set { SetValue(() => LGExit, value); }
        }

        /// <summary>
        /// LGImport
        /// </summary>
        public string LGImport
        {
            get { return GetValue(() => LGImport); }
            set { SetValue(() => LGImport, value); }
        }

        /// <summary>
        /// LGExport
        /// </summary>
        public string LGExport
        {
            get { return GetValue(() => LGExport); }
            set { SetValue(() => LGExport, value); }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGMITUserAccount = languageservice.GetSetupLanguageName("MIT User Account");
            LGNew = languageservice.GetSetupLanguageName("New");
            LGChangeName = languageservice.GetSetupLanguageName("Change Name");
            LGChangePassword = languageservice.GetSetupLanguageName("Change Password");
            LGChangeAccount = languageservice.GetSetupLanguageName("Change Account");
            LGDelete = languageservice.GetSetupLanguageName("Delete");
            LGExit = languageservice.GetSetupLanguageName("Exit");
            LGImport = languageservice.GetSetupLanguageName("Import");
            LGExport = languageservice.GetSetupLanguageName("Export");
        }
        #endregion
    }
}