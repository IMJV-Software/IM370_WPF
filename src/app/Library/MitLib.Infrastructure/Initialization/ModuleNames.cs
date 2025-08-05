using System.Collections;
using System.Collections.Generic;

namespace MitLib.Infrastructure.Initialization
{
    public static class ModuleNames
    {
        public static List<string> InfraModuleNames = new List<string>()
        {
                "InfrastructureModule",
                "InfrastructureModules",
        };

        public static List<string> MainViewModuleNames = new List<string>()
            {
            "AlarmModule",
            "CoreModule",
            "DataLogModule",
            "HelpModule",
            "JobsModule",
            "MaintenanceModule",
            "RecipesModule",
            "SecsGemModule",
            "SetupModule",
            "WaferModule",
            "WaferClusterModule",
            "WaferMapModule",
            "RecipePageModule", //to be remove
            "ReelAutoChangerModule",
            };

        public static List<string> SubViewModuleNames = new List<string>()
        {
            "CassetteSubViewModule",
            "CoreSubViewModule",
            "DatalogSubViewModule",
            "MaintenanceSubViewModule",
            "PackagePageSubViewModule",
            "RecipesSubViewModule",
            "ReportsSubViewModule",
            "SecsGemSubViewModule",
            "SetupSubViewModule",
            "SetupCommSubViewModule",
            "SetupModuleSubViewModule",
            "SetupSystemSubViewModule",
            "UserAccountSubViewModule",
            "WaferSubViewModule",
            "WaferClusterSubViewModule",
            "ReelAutoChangerSubViewModule",
        };

        public static void GetOrRemoveName(ICollection loadedDLLs)
        {
            List<string> DLLName = new List<string>();
            List<string> RemoveList = new List<string>();
            foreach (string loadedDLL in loadedDLLs)
            {
                string dllFullName = loadedDLL.Substring(loadedDLL.LastIndexOf('\\') + 1);
                if (!dllFullName.Contains("MITLIB.MODULES"))
                    continue;

                string modulename = dllFullName.Substring(dllFullName.Substring(0, dllFullName.LastIndexOf('.')).LastIndexOf('.') + 1).Replace(".DLL", "");
                DLLName.Add(modulename);
            }

            foreach (var modulename in MainViewModuleNames)
            {
                string projectName = modulename.Replace("Module", "");
                if (DLLName.Contains(projectName.ToUpper()))
                    continue;

                RemoveList.Add(modulename);
            }

            foreach (var removeItem in RemoveList)
            {
                MainViewModuleNames.Remove(removeItem);
            }

            RemoveList.Clear();
            foreach (var subviewmodulename in SubViewModuleNames)
            {
                string projectName = subviewmodulename.Replace("SubViewModule", "");
                if (DLLName.Contains(projectName.ToUpper()))
                    continue;

                RemoveList.Add(subviewmodulename);
            }

            foreach (var removeitem in RemoveList)
            {
                SubViewModuleNames.Remove(removeitem);
            }

            DLLName = null;
            RemoveList = null;
        }
    }
}