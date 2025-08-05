using MitLib.Modules.UserAccount.ViewModels;
using System;
using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Modules.UserAccount.Interfaces;
using MitLib.Infrastructure.Services;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for NewUserView.xaml
    /// </summary>
    [Export]
    public partial class NewUserView : Window
    {
        /// <summary>
        /// setup service
        /// </summary>
        private SetupMessageService msgservice = new SetupMessageService();

        private UpdateUserTypeListViewModel viewModelString = new UpdateUserTypeListViewModel();

        public NewUserView()
        {
            DataContext = viewModelString;
            InitializeComponent();
            UserInfo = "Note: Name and password are case sensitive.Name must have at least 3 characters and at most 32 characters Only alphabets, numbers, space, dash(-) or underscore(_) can be used.";

            UpdateLanguageMenu();
        }

        public static readonly DependencyProperty UserInfoProperty = DependencyProperty.Register("UserInfo", typeof(string), typeof(NewUserView), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty UserNameProperty = DependencyProperty.Register("UserName", typeof(string), typeof(NewUserView), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty UserTypeProperty = DependencyProperty.Register("UserType", typeof(string), typeof(NewUserView), new UIPropertyMetadata(String.Empty));

        public string UserInfo
        {
            get { return (string)GetValue(UserInfoProperty); }
            set { SetValue(UserInfoProperty, value); }
        }

        public string UserName
        {
            get { return (string)GetValue(UserNameProperty); }
            set { SetValue(UserNameProperty, value); }
        }

        public string UserType
        {
            get { return (string)GetValue(UserTypeProperty); }
            set { SetValue(UserTypeProperty, value); }
        }

        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            Password = CurrentPw.Password;
            ConfirmPassword = ConfirmPw.Password;

            DialogResult = true;
            this.Close();
        }

        #region public LanguageProperties and Methods

        public static readonly DependencyProperty LGOKProperty = DependencyProperty.Register("LGOK", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCancelProperty = DependencyProperty.Register("LGCancel", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGUserTypeProperty = DependencyProperty.Register("LGUserType", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGUserNameProperty = DependencyProperty.Register("LGUserName", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGPasswordProperty = DependencyProperty.Register("LGPassword", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGConfirmPasswordProperty = DependencyProperty.Register("LGConfirmPassword", typeof(string), typeof(NewUserView), new UIPropertyMetadata(string.Empty));

        /// <summary>
        /// LGOK
        /// </summary>
        public string LGOK
        {
            get { return (string)GetValue(LGOKProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGOKProperty, value);
            }
        }

        /// <summary>
        /// LGCancel
        /// </summary>
        public string LGCancel
        {
            get { return (string)GetValue(LGCancelProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGCancelProperty, value);
            }
        }

        /// <summary>
        /// LGUserType
        /// </summary>
        public string LGUserType
        {
            get { return (string)GetValue(LGUserTypeProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGUserTypeProperty, value);
            }
        }

        /// <summary>
        /// LGUserName
        /// </summary>
        public string LGUserName
        {
            get { return (string)GetValue(LGUserNameProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGUserNameProperty, value);
            }
        }

        /// <summary>
        /// LGPassword
        /// </summary>
        public string LGPassword
        {
            get { return (string)GetValue(LGPasswordProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGPasswordProperty, value);
            }
        }

        /// <summary>
        /// LGConfirmPassword
        /// </summary>
        public string LGConfirmPassword
        {
            get { return (string)GetValue(LGConfirmPasswordProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGConfirmPasswordProperty, value);
            }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGOK = msgservice.GetMessageLanguageName("Ok");
            LGCancel = msgservice.GetMessageLanguageName("Cancel");

            LGUserType = msgservice.GetMessageLanguageName("User Type");
            LGUserName = msgservice.GetMessageLanguageName("User Name");
            LGPassword = msgservice.GetMessageLanguageName("Password");
            LGConfirmPassword = msgservice.GetMessageLanguageName("Confirm Password");
        }
        #endregion
    }
}