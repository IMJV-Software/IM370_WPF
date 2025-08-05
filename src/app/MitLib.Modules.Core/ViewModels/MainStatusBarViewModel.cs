using MitLib.Infrastructure.Data;
using System.ComponentModel.Composition;
using System.Reflection;

namespace MitLib.Modules.Core.ViewModels
{
    [Export]
    public class MainStatusBarViewModel : ViewModelBase
    {
        [ImportingConstructor]
        public MainStatusBarViewModel()
        {
        }

        public string Version
        {
            get { return GetValue(() => Version); }
            set { SetValue(() => Version, value); }
        }
    }
}