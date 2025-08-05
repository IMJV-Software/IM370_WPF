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
    public partial class ChangeUserNameWindow : Window
    {
        /// <summary>
        /// setup service
        /// </summary>
        private SetupMessageService msgservice = new SetupMessageService();

        public ChangeUserNameWindow()
        {
            InitializeComponent();

            UpdateLanguageMenu();
        }

        public static readonly DependencyProperty CurrentUserNameProperty = DependencyProperty.Register("CurrentUserName", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty NewUserNameProperty = DependencyProperty.Register("NewUserName", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(String.Empty));

        public string CurrentUserName
        {
            get { return (string)GetValue(CurrentUserNameProperty); }
            set { SetValue(CurrentUserNameProperty, value); }
        }

        public string NewUserName
        {
            get { return (string)GetValue(NewUserNameProperty); }
            set { SetValue(NewUserNameProperty, value); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }

        #region public LanguageProperties and Methods

        public static readonly DependencyProperty LGOKProperty = DependencyProperty.Register("LGOK", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCancelProperty = DependencyProperty.Register("LGCancel", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGCurrentUserNameProperty = DependencyProperty.Register("LGCurrentUserName", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGNewUserNameProperty = DependencyProperty.Register("LGNewUserName", typeof(string), typeof(ChangeUserNameWindow), new UIPropertyMetadata(string.Empty));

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
        /// LGCurrentUserName
        /// </summary>
        public string LGCurrentUserName
        {
            get { return (string)GetValue(LGCurrentUserNameProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGCurrentUserNameProperty, value);
            }
        }

        /// <summary>
        /// LGNewUserName
        /// </summary>
        public string LGNewUserName
        {
            get { return (string)GetValue(LGNewUserNameProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGNewUserNameProperty, value);
            }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGOK = msgservice.GetMessageLanguageName("Ok");
            LGCancel = msgservice.GetMessageLanguageName("Cancel");

            LGCurrentUserName = msgservice.GetMessageLanguageName("Current User Name");
            LGNewUserName = msgservice.GetMessageLanguageName("New User Name");
        }
        #endregion
    }
}