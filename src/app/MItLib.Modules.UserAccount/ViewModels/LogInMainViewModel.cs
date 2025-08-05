// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogInMainViewModel.cs" company="MIT">
//
// </copyright>
// <summary>
//   TODO: Update summary.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.UserAccount.ViewModels
{
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Modules.UserAccount.Events;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;

    /// <summary>
    /// The LogInMainViewModel
    /// </summary>
    [Export]
    public class LogInMainViewModel : ViewModelBase
    {
        #region Fields

        private const string LOGINPIC_FILE_PATH = @"D:\\Machine\\LogInPic\\";
        private IEventAggregator EventAggregator { get; set; }

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AlarmNavigationItemViewModel"/> class.
        /// </summary>
        /// <param name="regionManager">
        /// The region manager.
        /// </param>
        [ImportingConstructor]
        public LogInMainViewModel(IEventAggregator eventAggregator)
        {
            this.EventAggregator = eventAggregator;
            this.cmdLoginCommand = new DelegateCommand(this.LoginCommand);
            this.EventAggregator.GetEvent<MachineRunModeUpdateEvent>().Subscribe(OnRunModeStatus, ThreadOption.UIThread);
            this.EventAggregator.GetEvent<UserAccountUserChangedEvent>().Subscribe(OnUserLogin, ThreadOption.UIThread);

            IsBtnEnable = true;
            string filename = LOGINPIC_FILE_PATH + "photo.jpg";
            if (!Directory.Exists(LOGINPIC_FILE_PATH))
            {
                Directory.CreateDirectory(LOGINPIC_FILE_PATH);
            }
            SetImageData(filename);

            //A bug in initialization sequence, ChangePasswordViewModel will call Publish before loginMainViewmodel subscribe. Temporarily Solution.
            string usertype = "(Operator)";
            string username = "Operator";
            LoginUserName = username + "\n" + usertype;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /* public ImageSource ImageSource
         {
             get { return imageSource; }
             set
             {
                 imageSource = value;
                 OnPropertyChanged("ImageSource");
             }
         }*/

        public ImageSource imagesource
        {
            get { return GetValue(() => imagesource); }
            set { SetValue(() => imagesource, value); }
        }

        /// <summary>
        /// Gets the UserLoginCommand.
        /// </summary>
        public ICommand cmdLoginCommand { get; set; }

        /// <summary>
        /// button enable
        /// </summary>
        public bool IsBtnEnable
        {
            get { return GetValue(() => IsBtnEnable); }
            set { SetValue(() => IsBtnEnable, value); }
        }

        public string LoginUserName
        {
            get { return GetValue(() => LoginUserName); }
            set { SetValue(() => LoginUserName, value); }
        }

        #endregion Public Properties

        #region Methods

        public void SetImageData(string picfilename)
        {
            string filename = LOGINPIC_FILE_PATH + "photo.jpg";
            if (!File.Exists(picfilename))
            {
                picfilename = filename;
                if (!File.Exists(picfilename))
                {
                    return;
                }
            }
            byte[] data = File.ReadAllBytes(picfilename);
            var source = new BitmapImage();
            source.BeginInit();
            source.StreamSource = new MemoryStream(data);
            source.EndInit();

            // use public setter
            imagesource = source;
        }

        /// <summary>
        /// The show Main view.
        /// </summary>
        private void LoginCommand()
        {
            this.EventAggregator.GetEvent<UserAccountLoginEvent>().Publish("");
        }

        /// <summary>
        /// Get Run mode Status
        /// </summary>
        /// <param name="runmode"></param>
        public void OnRunModeStatus(RunModeEnum runmode)
        {
            if ((runmode == RunModeEnum.MCINITIALIZING) || (runmode == RunModeEnum.MCRUNNING))
            {
                IsBtnEnable = false;
            }
            else
            {
                IsBtnEnable = true;
            }
        }

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        public void OnUserLogin(Tuple<User, List<SubSecurityLevelDto>, List<SecurityLevelDto>> Datalist)
        {
            User user = Datalist.Item1;
            string filename = LOGINPIC_FILE_PATH + user.m_strUserName + ".jpg";
            SetImageData(filename);
            string usertype = "(" + user.GetUserTypeString(user.m_nAccountType) + ")";
            string username = user.m_strUserName;
            LoginUserName = username + "\n" + usertype;
        }

        #endregion Methods
    }
}