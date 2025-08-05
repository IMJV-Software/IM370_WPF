using System.Collections.Generic;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.PnPStnConfig;

namespace MitLib.InfrastructureModules.DataConstant
{
    public static class ModuleViewNames
    {
        public static class Datalog
        {
            public static readonly Dictionary<string, string> DatalogMainRegion = new Dictionary<string, string>
            {
                {"LotSpcView", "MitLib.Modules.DataLog.Views.LotSpcView"},
                {"DeviceInfoView", "MitLib.Modules.DataLog.Views.DeviceInfoView"},
                {"ProcessInfoView", "MitLib.Modules.DataLog.Views.ProcessInfoView"},
            };
        }

        public static class DatalogSubRegion
        {
            public static readonly Dictionary<string, string> LotSpcBaseRegion = new Dictionary<string, string>
            {
                {"LotSpcMsgPageView", "MitLib.Modules.DataLog.Views.LotSpcMsgPageView"},
                {"LotSpcOverallView", "MitLib.Modules.DataLog.Views.LotSpcOverallView"},
                {"LotSpcVisionStatisticsView", "MitLib.Modules.DataLog.Views.LotSpcVisionStatisticsView"},
            };

            public static readonly Dictionary<string, string> DatalogDeviceInfoMainRegion = new Dictionary<string, string>
            {
                {"CassetteInfoView", "MitLib.Modules.DataLog.Views.DeviceInfoViews.CassetteInfoView"},
                {"WaferInfoView", "MitLib.Modules.DataLog.Views.DeviceInfoViews.WaferInfoView"},
            };

            public static readonly Dictionary<string, string> DatalogProcessInfoMainRegion = new Dictionary<string, string>
            {
                {"WaferTableModuleView", "MitLib.Modules.DataLog.Views.ProcessInfoViews.WaferTableModuleView"},
                {"LoaderUnloaderModuleView", "MitLib.Modules.DataLog.Views.ProcessInfoViews.LoaderUnloaderModuleView"},
            };
        }

        public static class Cassette
        {
            public static readonly Dictionary<string, string> DatalogMainRegion = new Dictionary<string, string>
            {
                {"CassetteMapView","MitLib.Modules.Cassette.Views.CassetteMapView"},
            };
        }

        public static class Core
        {
            public static readonly Dictionary<string, string> HeaderLampRegion = new Dictionary<string, string>
           {
               {"LampsHeaderView", "MitLib.Modules.Core.Views.LampsHeaderView"}
           };
        }

        public static class CoreSubRegion
        {
            public static readonly Dictionary<string, string> SetupLampRegion = new Dictionary<string, string>
            {
               {"SetupLampsView", "MitLib.Modules.Core.Views.SetupLampsView"},
            };
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  

        public static class Help
        {
            public static readonly Dictionary<string, string> HelpCategoryRegion = new Dictionary<string, string>
            {
               {"HelpCatalogView", "MitLib.Modules.Help.Views.HelpCatalogView"}
            };

            public static readonly Dictionary<string, string> HelpDisplayRegion = new Dictionary<string, string>
            {
               {"HelpVersionView", "MitLib.Modules.Help.Views.HelpVersionView"},
               {"HelpDisplayContainerView", "MitLib.Modules.Help.Views.HelpDisplayContainerView"}
            };
        }

        public static class Jobs
        {
            public static readonly Dictionary<string, string> JobsLotsControlRegion = new Dictionary<string, string>
            {
               {"JobsLotsControlView", "MitLib.Modules.Jobs.Views.JobsLotsControlView"},
            };
        }

        public static class Maintenance
        {
            public static readonly Dictionary<string, string> MaintenanceMainRegion = new Dictionary<string, string>
            {
               {"MaintenanceMainView", "MitLib.Modules.Maintenance.Views.MaintenanceMainView"},
            };

            public static readonly Dictionary<string, string> MaintenanceIOInputRegion = new Dictionary<string, string>
            {
               {"MaintenanceIOInputView", "MitLib.Modules.Maintenance.Views.MaintenanceIOInputView"},
            };

            public static readonly Dictionary<string, string> MaintenanceIOOutputRegion = new Dictionary<string, string>
            {
               {"MaintenanceIOOutputView", "MitLib.Modules.Maintenance.Views.MaintenanceIOOutputView"},
            };

            public static readonly Dictionary<string, string> MaintenanceMotorRegion = new Dictionary<string, string>
            {
               {"MaintenanceMotorView", "MitLib.Modules.Maintenance.Views.MaintenanceMotorView"},
            };

            public static readonly Dictionary<string, string> DatalogMainRegion = new Dictionary<string, string>
            {
                {"DataLogIODisplayView","MitLib.Modules.Maintenance.Views.DataLogIODisplayView"},
            };
        }

        public static class MaintenanceSubRegion
        {
            public static readonly Dictionary<string, string> DataLogMaintenanceMainRegion = new Dictionary<string, string>
            {
               {"DataLogMaintenanceMainView", "MitLib.Modules.Maintenance.Views.DataLogMaintenanceMainView"},
            };

            public static readonly Dictionary<string, string> DataLogMaintenanceIOInputRegion = new Dictionary<string, string>
            {
               {"DataLogMaintenanceIOInputView", "MitLib.Modules.Maintenance.Views.DataLogMaintenanceIOInputView"},
            };

            public static readonly Dictionary<string, string> DataLogMaintenanceIOOutputRegion = new Dictionary<string, string>
            {
               {"DataLogMaintenanceIOOutputView", "MitLib.Modules.Maintenance.Views.DataLogMaintenanceIOOutputView"},
            };
        }

        public static class PackagePage
        {
            public static readonly Dictionary<string, string> RecipesMainRegion = new Dictionary<string, string>
            {
               {"CassetteInfoMgmtView", "MitLib.Modules.PackagePage.Views.CassetteInfoMgmtView"},
            };
        }

        public static class PackagePageSubRegion
        {
            public static readonly Dictionary<string, string> PackageInfoMainRegion = new Dictionary<string, string>
            {
               {"DeviceInfoView", "MitLib.Modules.PackagePage.Views.DeviceInfoView"},
               {"MotorPositionView", "MitLib.Modules.PackagePage.Views.MotorPositionView"},
               {"ProcessInfoView", "MitLib.Modules.PackagePage.Views.ProcessInfoView"},
            };

            public static readonly Dictionary<string, string> DeviceInfoRegion = new Dictionary<string, string>
            {
               {"CassetteInfoView", "MitLib.Modules.PackagePage.Views.CassetteInfoView"},
               {"WaferInfoView", "MitLib.Modules.PackagePage.Views.WaferInfoView"},
            };

            public static readonly Dictionary<string, string> ProcessInfoRegion = new Dictionary<string, string>
            {
               {"WaferTableModuleView", "MitLib.Modules.PackagePage.Views.WaferTableModuleView"},
               {"LoaderUnloaderModuleView", "MitLib.Modules.PackagePage.Views.LoaderUnloaderModuleView"},
            };

            public static readonly Dictionary<string, string> DatalogDeviceInfoCassetteInfoRegion = new Dictionary<string, string>
            {
                {"DataLogCassetteInfoView", "MitLib.Modules.PackagePage.DataLogViews.DataLogCassetteInfoView"},
            };

            public static readonly Dictionary<string, string> DatalogDeviceInfoWaferInfoRegion = new Dictionary<string, string>
            {
               {"DataLogWaferInfoView", "MitLib.Modules.PackagePage.DataLogViews.DataLogWaferInfoView"},
            };

            public static readonly Dictionary<string, string> DatalogProcessInfoWaferTableModuleRegion = new Dictionary<string, string>
            {
               {"DataLogWaferTableModuleView", "MitLib.Modules.PackagePage.DataLogViews.DataLogWaferTableModuleView"},
            };

            public static readonly Dictionary<string, string> DatalogProcessInfoLoaderUnloaderModuleRegion = new Dictionary<string, string>
            {
               {"DataLogLoaderUnloaderModuleView", "MitLib.Modules.PackagePage.DataLogViews.DataLogLoaderUnloaderModuleView"},
            };
        }

        public static class Recipes
        {
            public static readonly Dictionary<string, string> RecipesMainRegion = new Dictionary<string, string>
            {
               {"RecipeMgmtView", "MitLib.Modules.Recipes.Views.RecipeMgmtView"},
               {"PackageMainView", "MitLib.Modules.Recipes.Views.PackageMainView"},
            };

            public static readonly Dictionary<string, string> PackageMainViewRegion = new Dictionary<string, string>
            {
               {"PackageMgmtView", "MitLib.Modules.Recipes.Views.PackageMgmtView"},
               {"PackageInfoMainView", "MitLib.Modules.Recipes.Views.PackageInfoMainView"},
            };

            public static readonly Dictionary<string, string> JobsRecipeRegion = new Dictionary<string, string>
            {
               {"JobRecipeMgmtGridView", "MitLib.Modules.Recipes.Views.JobRecipeMgmtGridView"},
            };
        }

        public static class Reports
        {
            public static readonly Dictionary<string, string> DatalogMainRegion = new Dictionary<string, string>
            {
                {"LotReportMainView", "MitLib.Modules.Reports.Views.LotReportMainView"},
                {"GUILogView", "MitLib.Modules.Reports.Views.GUILogView"},
            };

            public static readonly Dictionary<string, string> LotReportMainRegion = new Dictionary<string, string>
            {
               {"LotReportView", "MitLib.Modules.Reports.Views.LotReportView"},
               {"LotReportReadView", "MitLib.Modules.Reports.Views.LotReportReadView"},
            };
        }

        public static class ReportsSubRegion
        {
            public static readonly Dictionary<string, string> LotReportReadViewMainRegion = new Dictionary<string, string>
            {
               {"LotHistoryView", "MitLib.Modules.Reports.Views.LotHistoryView"},
               {"LotMessageView", "MitLib.Modules.Reports.Views.LotMessageView"},
            };
        }

        public static class SecsGem
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"SecsGemView", "MitLib.Modules.SecsGem.Views.SecsGemView"}
            };

            public static readonly Dictionary<string, string> StatusBarSecsGemRegion = new Dictionary<string, string>
            {
               {"SecsGemStatusBarView", "MitLib.Modules.SecsGem.Views.SecsGemStatusBarView"},
            };
        }

        public static class SecsGemSubRegion
        {
            public static readonly Dictionary<string, string> SecsGemWaferMapRegion = new Dictionary<string, string>
            {
                {"SecsGemWaferMapView", "MitLib.Modules.SecsGem.Views.SecsGemWaferMapView"},
            };

            public static readonly Dictionary<string, string> SecsGemControlButtonRegion = new Dictionary<string, string>
            {
                {"SecsGemControlButtonView", "MitLib.Modules.SecsGem.Views.SecsGemControlButtonView"},
            };

            public static readonly Dictionary<string, string> SecsGemRecipeRegion = new Dictionary<string, string>
            {
                {"SecsGemRecipeView", "MitLib.Modules.SecsGem.Views.SecsGemRecipeView"},
            };

            public static readonly Dictionary<string, string> SecsGemStripMapRegion = new Dictionary<string, string>
            {
                {"SecsGemStripMapView", "MitLib.Modules.SecsGem.Views.SecsGemStripMapView"},
            };

            public static readonly Dictionary<string, string> SecsGemDatasetRegion = new Dictionary<string, string>
            {
                {"SecsGemDatasetView", "MitLib.Modules.SecsGem.Views.SecsGemDatasetView"},
            };
        }

        public static class Setup
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"SecurityLevelView", "MitLib.Modules.Setup.Views.SecurityLevelView"},
               {"SetupLightsView", "MitLib.Modules.Setup.Views.SetupLightsView"},
            };
        }

        public static class SetupComm
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"SetupCommView", "MitLib.Modules.SetupComm.Views.SetupCommView"},
            };
        }

        public static class SetupCommSubRegion
        {
            //public static readonly Dictionary<string, string> SetupCommPortRegion = new Dictionary<string, string>
            //{
            //   {"SetupCommPortView", "MitLib.Modules.SetupComm.Views.SetupCommPortView"},
            //};

            //public static readonly Dictionary<string, string> SetupCommSocketRegion = new Dictionary<string, string>
            //{
            //   {"SetupCommSocketView", "MitLib.Modules.SetupComm.Views.SetupCommSocketView"},
            //};
        }

        public static class SetupModule
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"ModuleSetupView", "MitLib.Modules.SetupModule.Views.ModuleSetupView"},
            };
        }

        public static class SetupModuleSubRegion
        {
            public static readonly Dictionary<string, string> ModuleSetupRegion = new Dictionary<string, string>
            {
               {"WaferTableSetupView", "MitLib.Modules.SetupModule.Views.WaferTableSetupView"},
               {"LoaderUnloaderSetupView", "MitLib.Modules.SetupModule.Views.LoaderUnloaderSetupView"},
            };
        }

        public static class SetupSystem
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"SystemMainView", "MitLib.Modules.SetupSystem.Views.SystemMainView"},
               {"VirtualHomeView", "MitLib.Modules.SetupSystem.Views.VirtualHomeView"},
            };
        }

        public static class SetupSystemSubRegion
        {
            static SetupSystemSubRegion()
            {
                IniFile configIni = new IniFile(IniConstData.ULT_INI);

                bool bEnable = configIni.GetBool("Realtime Wafer Map", "Option Update Realtime Wafer Map", "No", true);
                if (bEnable)
                {
                    SystemSetupRegion.Add("RealTimeULTBinCodeView", "MitLib.Modules.Wafer.Views.RealTimeULTBinCodeView");
                }
            }
            public static readonly Dictionary<string, string> SetupLotAutoDeleteRegion = new Dictionary<string, string>
            {
               {"LotAutoDeleteView", "MitLib.Modules.Reports.Views.LotAutoDeleteView"}
            };

            public static readonly Dictionary<string, string> SystemSetupRegion = new Dictionary<string, string>
            {
               {"SystemView", "MitLib.Modules.SetupSystem.Views.SystemView"},
               {"TraceTimeDataView", "MitLib.Modules.SetupSystem.Views.TraceTimeDataView"},
            };
        }

        public static class UserAccount
        {
            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"UserAccountView", "MitLib.Modules.UserAccount.Views.UserAccountView"},
            };

            public static readonly Dictionary<string, string> HeaderLogInRegion = new Dictionary<string, string>
            {
               {"LogInMainView", "MitLib.Modules.UserAccount.Views.LogInMainView"}
            };
        }

        public static class UserAccountSubRegion
        {
            public static readonly Dictionary<string, string> UserAccountRegion = new Dictionary<string, string>
            {
               {"UserAccountEditView", "MitLib.Modules.UserAccount.Views.UserAccountEditView"},
            };
        }

        public static class Wafer
        {
            public static readonly Dictionary<string, string> DatalogMainRegion = new Dictionary<string, string>
            {
                {"DataLogWaferMapView","MitLib.Modules.Wafer.Views.DataLogWaferMapView"},
            };

            public static readonly Dictionary<string, string> PackageInfoMainRegion = new Dictionary<string, string>
            {
               {"RecipeWaferMapView", "MitLib.Modules.Wafer.Views.RecipeWaferMapView"},
            };

            public static readonly Dictionary<string, string> SetupMainRegion = new Dictionary<string, string>
            {
               {"BinCodeColorView", "MitLib.Modules.Wafer.Views.BinCodeColorView"},
            };
        }

        public static class WaferSubRegion
        {
            public static readonly Dictionary<string, string> MapViewerRegion = new Dictionary<string, string>
            {
               {"MapViewerButtonView", "MitLib.Modules.Wafer.Views.MapViewerButtonView"},
            };
        }
    }
}