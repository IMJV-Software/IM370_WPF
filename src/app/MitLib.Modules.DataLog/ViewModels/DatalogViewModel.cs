
namespace MitLib.Modules.DataLog.ViewModels
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Modules.DataLog.Events;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="DatalogOperatorViewModel" />
    /// </summary>
    [Export]
    public partial class DatalogViewModel : ViewModelBase
    {
        #region Constructor & Destructor

        [ImportingConstructor]
        public DatalogViewModel(IEventAggregator _ea)
        {
            ea = _ea;
            ea.GetEvent<OperatorProcessEvent>().Subscribe(OnOperatorProcess, ThreadOption.UIThread);
            isEnable = true;
        }

        #endregion Constructor & Destructor

        #region Fields & Constant

        public bool isEnable
        {
            get { return GetValue(() => isEnable); }
            set { SetValue(() => isEnable, value); }
        }

        #region Private Fields

        private IEventAggregator ea;

        #endregion Private Fields

        #endregion Fields & Constant

        /// <summary>
        /// User Log In change trigger event
        /// </summary>
        /// <param name="sublist"></param>
        private void OnOperatorProcess(bool bState)
        {
            isEnable = bState ? false : true;
        }

    }
}
