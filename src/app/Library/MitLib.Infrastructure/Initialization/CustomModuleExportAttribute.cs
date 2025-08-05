using Microsoft.Practices.Prism.MefExtensions.Modularity;
using System;

namespace MitLib.Infrastructure.Initialization
{
    public class CustomModuleExportAttribute : ModuleExportAttribute
    {
        public CustomModuleExportAttribute(Type moduleType, ModuleNameEnum selectedDependentSetEnum)
            : base(moduleType)
        {
            switch (selectedDependentSetEnum)
            {
                case ModuleNameEnum.InfraModuleNames:
                    {
                        base.DependsOnModuleNames = ModuleNames.InfraModuleNames.ToArray();
                    }
                    break;

                case ModuleNameEnum.MainViewModuleNames:
                    {
                        base.DependsOnModuleNames = ModuleNames.MainViewModuleNames.ToArray();
                    }
                    break;

                case ModuleNameEnum.SubViewModuleNames:
                    {
                        base.DependsOnModuleNames = ModuleNames.SubViewModuleNames.ToArray();
                    }
                    break;
            }
        }
    }
}