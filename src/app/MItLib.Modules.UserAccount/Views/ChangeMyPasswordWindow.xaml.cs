using System;
using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Modules.UserAccount.ViewModels;
using MitLib.Infrastructure.Services;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for ChangeMyPasswordView.xaml
    /// </summary>
    [Export]
    public partial class ChangeMyPasswordWindow : Window
    {
        /// <summary>
        /// setup service
        /// </summary>
        private SetupMessageService msgservice = new SetupMessageService();

        public ChangeMyPasswordWindow()
        {
            InitializeComponent();

            UpdateLanguageMenu();
        }

        public static readonly DependencyProperty UserNameProperty = DependencyProperty.Register("UserName", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(String.Empty));

        public string UserName
        {
            get { return (string)GetValue(UserNameProperty); }
            set { SetValue(UserNameProperty, value); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        public string CurrentPassword;
        public string NewPassword;
        public string ConfirmPassword;

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            CurrentPassword = CurrentPW.Password;
            NewPassword = NewPW.Password;
            ConfirmPassword = NewPwConfirm.Password;

            DialogResult = true;
            this.Close();
        }

        #region public LanguageProperties and Methods

        public static readonly DependencyProperty LGOKProperty = DependencyProperty.Register("LGOK", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCancelProperty = DependencyProperty.Register("LGCancel", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGCurrentPasswordProperty = DependencyProperty.Register("LGCurrentPassword", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGUserNameProperty = DependencyProperty.Register("LGUserName", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGNewPasswordProperty = DependencyProperty.Register("LGNewPassword", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGConfirmPasswordProperty = DependencyProperty.Register("LGConfirmPassword", typeof(string), typeof(ChangeMyPasswordWindow), new UIPropertyMetadata(string.Empty));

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
        /// LGCurrentPassword
        /// </summary>
        public string LGCurrentPassword
        {
            get { return (string)GetValue(LGCurrentPasswordProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGCurrentPasswordProperty, value);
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
        /// LGNewPassword
        /// </summary>
        public string LGNewPassword
        {
            get { return (string)GetValue(LGNewPasswordProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGNewPasswordProperty, value);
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

            LGUserName = msgservice.GetMessageLanguageName("User Name");
            LGCurrentPassword = msgservice.GetMessageLanguageName("Current Password");

            LGNewPassword = msgservice.GetMessageLanguageName("New Password");
            LGConfirmPassword = msgservice.GetMessageLanguageName("Confirm Password");
        }
        #endregion
    }
}