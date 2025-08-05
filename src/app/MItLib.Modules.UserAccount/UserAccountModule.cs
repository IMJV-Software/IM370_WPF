using System.ComponentModel.Composition;
using Microsoft.Practices.Prism.MefExtensions.Modularity;
using Microsoft.Practices.Prism.Modularity;

namespace MitLib.Modules.UserAccount
{
    [ModuleExport(typeof(UserAccountModule))]
    public class UserAccountModule : IModule
    {
        public void Initialize()
        {
        }
    }
}