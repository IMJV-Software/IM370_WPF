using Microsoft.Practices.Prism.Modularity;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using MitLib.Infrastructure.Initialization;
using MitLib.InfrastructureModules.DataConstant;
using System.ComponentModel.Composition;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;
using MitLib.Modules.ReelAutoChanger.Data;
using MitLib.Infrastructure.Models;

namespace MitLib.Modules.ReelAutoChanger
{
    [CustomModuleExport(typeof(ReelAutoChangerSubViewModule), ModuleNameEnum.MainViewModuleNames)]
    public class ReelAutoChangerSubViewModule : IModule
    {
        private IServiceLocator _serviceLocator;
        private IRegionManager _regionManager;
        private IniFile confinifile = new IniFile(IniConstData.CONFIG_INI);

        [ImportingConstructor]
        public ReelAutoChangerSubViewModule(IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            _regionManager = regionManager;
            _serviceLocator = serviceLocator;
        }

        public void Initialize()
        {
           
        }
    }
}
