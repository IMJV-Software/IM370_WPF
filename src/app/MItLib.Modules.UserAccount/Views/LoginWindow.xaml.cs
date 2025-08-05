using System;
using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Modules.UserAccount.ViewModels;
using MitLib.Modules.UserAccount.Interfaces;
using MitLib.Infrastructure.Services;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for NewUserView.xaml
    /// </summary>
    [Export]
    public partial class LoginWindow : Window
    {
        /// <summary>
        /// setup service
        /// </summary>
        private SetupMessageService msgservice = new SetupMessageService();

        public LoginWindow()
        {
            InitializeComponent();
            TxtBoxUserName.Focus();

            UpdateLanguageMenu();
        }

        public static readonly DependencyProperty UserNameProperty = DependencyProperty.Register("UserName", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty IsAutoLogoutEnableProperty = DependencyProperty.Register("IsAutoLogoutEnable", typeof(bool), typeof(LoginWindow), new UIPropertyMetadata(true));
        public static readonly DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(int), typeof(LoginWindow), new UIPropertyMetadata(1));
        public static readonly DependencyProperty VisibleProperty = DependencyProperty.Register("IsVisibleDuration", typeof(bool), typeof(LoginWindow), new UIPropertyMetadata(true));

        public string UserName
        {
            get { return (string)GetValue(UserNameProperty); }
            set { SetValue(UserNameProperty, value); }
        }

        public bool IsAutoLogoutEnable
        {
            get { return (bool)GetValue(IsAutoLogoutEnableProperty); }
            set { SetValue(IsAutoLogoutEnableProperty, value); }
        }

        public int Duration
        {
            get { return (int)GetValue(DurationProperty); }
            set { SetValue(DurationProperty, value); }
        }

        public bool IsVisibleDuration
        {
            get { return (bool)GetValue(VisibleProperty); }
            set { SetValue(VisibleProperty, value); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        public string Password { get; set; }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            Password = pwBox.Password;

            DialogResult = true;
            this.Close();
        }

        #region public LanguageProperties and Methods

        public static readonly DependencyProperty LGOKProperty = DependencyProperty.Register("LGOK", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCancelProperty = DependencyProperty.Register("LGCancel", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGEnableAutoLogoutProperty = DependencyProperty.Register("LGEnableAutoLogout", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGUserNameProperty = DependencyProperty.Register("LGUserName", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGPasswordProperty = DependencyProperty.Register("LGPassword", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGDurationProperty = DependencyProperty.Register("LGDuration", typeof(string), typeof(LoginWindow), new UIPropertyMetadata(string.Empty));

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
        /// LGEnableAutoLogout
        /// </summary>
        public string LGEnableAutoLogout
        {
            get { return (string)GetValue(LGEnableAutoLogoutProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGEnableAutoLogoutProperty, value);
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
        /// LGDuration
        /// </summary>
        public string LGDuration
        {
            get { return (string)GetValue(LGDurationProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGDurationProperty, value);
            }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGOK = msgservice.GetMessageLanguageName("Ok");
            LGCancel = msgservice.GetMessageLanguageName("Cancel");

            LGEnableAutoLogout = msgservice.GetMessageLanguageName("Auto Logout");
            LGUserName = msgservice.GetMessageLanguageName("User Name");
            LGPassword = msgservice.GetMessageLanguageName("Password");
            LGDuration = msgservice.GetMessageLanguageName("Duration (min)");
        }
         #endregion
    }
    
}