using System;
using System.ComponentModel.Composition;
using System.Windows;
using MitLib.Modules.UserAccount.ViewModels;
using MitLib.Infrastructure.Services;

namespace MitLib.Modules.UserAccount.Views
{
    /// <summary>
    /// Interaction logic for ChangeAccountTypeView.xaml
    /// </summary>
    [Export]
    public partial class ChangeAccountTypeWindow : Window
    {
        /// <summary>
        /// setup service
        /// </summary>
        private SetupMessageService msgservice = new SetupMessageService();

        private UpdateUserTypeListViewModel viewModelString = new UpdateUserTypeListViewModel();

        public ChangeAccountTypeWindow()
        {
            DataContext = viewModelString;
            InitializeComponent();

            UpdateLanguageMenu();
        }

        public static readonly DependencyProperty UserNameProperty = DependencyProperty.Register("UserName", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty UserTypeProperty = DependencyProperty.Register("UserType", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(String.Empty));
        public static readonly DependencyProperty NewUserTypeProperty = DependencyProperty.Register("NewUserType", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(String.Empty));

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

        public string NewUserType
        {
            get { return (string)GetValue(NewUserTypeProperty); }
            set { SetValue(NewUserTypeProperty, value); }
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
        public static readonly DependencyProperty LGChangeAccountTypeProperty = DependencyProperty.Register("LGChangeAccountType", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGOKProperty = DependencyProperty.Register("LGOK", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCancelProperty = DependencyProperty.Register("LGCancel", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));

        public static readonly DependencyProperty LGUserNameProperty = DependencyProperty.Register("LGUserName", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGCurrentAccountTypeProperty = DependencyProperty.Register("LGCurrentAccountType", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));
        public static readonly DependencyProperty LGNewAccountTypeProperty = DependencyProperty.Register("LGNewAccountType", typeof(string), typeof(ChangeAccountTypeWindow), new UIPropertyMetadata(string.Empty));

        /// <summary>
        /// LGChangeAccountType
        /// </summary>
        public string LGChangeAccountType
        {
            get { return (string)GetValue(LGChangeAccountTypeProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGChangeAccountTypeProperty, value);
            }
        }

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
        /// LGCurrentAccountType
        /// </summary>
        public string LGCurrentAccountType
        {
            get { return (string)GetValue(LGCurrentAccountTypeProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGCurrentAccountTypeProperty, value);
            }
        }

        /// <summary>
        /// LGNewAccountType
        /// </summary>
        public string LGNewAccountType
        {
            get { return (string)GetValue(LGNewAccountTypeProperty); }
            set
            {
                value = msgservice.GetMessageLanguageName(value);
                SetValue(LGNewAccountTypeProperty, value);
            }
        }

        /// <summary>
        /// UpdateLanguageMenu
        /// </summary>
        public void UpdateLanguageMenu()
        {
            LGChangeAccountType = msgservice.GetMessageLanguageName("Change Account Type");
            LGOK = msgservice.GetMessageLanguageName("Ok");
            LGCancel = msgservice.GetMessageLanguageName("Cancel");
            LGUserName = msgservice.GetMessageLanguageName("User Name");
            LGCurrentAccountType = msgservice.GetMessageLanguageName("Current Account Type");
            LGNewAccountType = msgservice.GetMessageLanguageName("New Account Type");
        }

        #endregion
    }
}