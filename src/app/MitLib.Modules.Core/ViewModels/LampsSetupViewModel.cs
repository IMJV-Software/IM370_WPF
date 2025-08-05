namespace MitLib.Modules.Core.ViewModels
{
    using Infrastructure.Utilities;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.ComponentModel.Composition;

    [Export]
    public class LampsSetupViewModel : ViewModelBase
    {
        #region Private Fields

        private LampVMHelper m_lampVMHelper;

        #endregion Private Fields

        /// <summary>
        /// Initializes a new instance of the <see cref="LampsSetupViewModel"/> class.
        /// </summary>
        /// <param name="_eventAggregator"></param>
        /// <param name="service"></param>
        [ImportingConstructor]
        public LampsSetupViewModel(IEventAggregator eventAggregator, IMachineDataService<LightConfigDto> service)
        {
            //m_LightConfigService = service;

            eventAggregator.GetEvent<SelectedLampChangeEvent>().Subscribe(OnSelectedLampChange, ThreadOption.UIThread);

            m_lampVMHelper = new LampVMHelper();
            m_lampVMHelper.PropertyChanged += LampVMHelper_PropertyChanged;
        }

        private void LampVMHelper_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            LampVMHelper obj = (LampVMHelper)sender;

            if (e.PropertyName == GenericUtility.GetMemberName(() => obj.LampStatusList))
            {
                LampStatusList = obj.LampStatusList;
            }
        }

        #region Public Properties

        public ObservableCollection<LampInfo> LampStatusList
        {
            get
            {
                return GetValue(() => this.LampStatusList);
            }
            private set
            {
                SetValue(() => LampStatusList, value);
            }
        }

        #endregion Public Properties

        #region Private Methods

        private void OnSelectedLampChange(LightConfigDto lightConfig)
        {
            m_lampVMHelper.UpdateLampSelectedMode(lightConfig);
        }

        #endregion Private Methods
    }
}