using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Events;
using MitLib.Infrastructure.Events;
using System.ComponentModel.Composition;
using System.Windows.Input;

namespace MitLib.Modules.Core.ViewModels
{
    [Export]
    public class ExitNavigationItemViewModel
    {
        [ImportingConstructor]
        public ExitNavigationItemViewModel(IEventAggregator eventAggregator)
        {
            m_eventAggregator = eventAggregator;
            ApplicationExitCommand = new DelegateCommand(OnApplicationExit);
        }

        private IEventAggregator m_eventAggregator;

        /// <summary>
        /// Gets the show alarm view command.
        /// </summary>
        public ICommand ApplicationExitCommand { get; set; }

        private void OnApplicationExit()
        {
            m_eventAggregator.GetEvent<ApplicationCloseEvent>().Publish(true);
        }
    }
}