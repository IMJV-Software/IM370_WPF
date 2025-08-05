using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.IniFile;
using MitLib.Infrastructure.Views;
using MitLib.Utility.IniFiles;
using MitLib.Utility.ZipUnZipFile;
using System.Windows.Input;
using System.Threading;
using MitLib.Infrastructure.Services;
using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.RecipeHandlers;
using MitLib.Infrastructure.RecipeDatas;

namespace MitLib.Infrastructure.RmsHandler
{
    public class RmsHandler : IRmsHandler
    {
        #region Private Fields
        MitLib.Utility.IniFiles.IniFile configIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.CONFIG_INI);
        MitLib.Utility.IniFiles.IniFile runtimeIni = new MitLib.Utility.IniFiles.IniFile(IniConstData.RUNTIME_INI);

        IExportImportService _exportImportSvc;
        IRecipeHandler _recipeHandler;
        IMachineService _machineSvc;

        bool _rmsWithVision = true;
        bool _zipIncludeVisionItem = true;

        VisionConfig _visionCfg;

        #endregion

        /// <summary>
        /// construct
        /// </summary>
        /// <param name="exportImportService"></param>
        /// <param name="recipeHandler"></param>
        /// <param name="machineService"></param>
        public RmsHandler(IExportImportService exportImportService,
                          IRecipeHandler recipeHandler,
                          IMachineService machineService)
        {
            _exportImportSvc = exportImportService;
            _recipeHandler = recipeHandler;
            _machineSvc = machineService;
        }

        /// <summary>
        /// initialize
        /// 
        /// [RMS]
        /// Vision RMS = Yes
        /// Include Vision Item In Zip = Yes
        /// Num Of Vision System = 1
        /// </summary>
        public void Initialize()
        {
            _rmsWithVision = configIni.GetBool("RMS", "Vision RMS", "Yes", true);

            // option to exclude vision item
            // eg. : Sigurd hostlink = exclude vision item from zip file. Just trigger vision to import & export
            _zipIncludeVisionItem = configIni.GetBool("RMS", "Include Vision Item In Zip", "Yes", true);

            // init vision configuration
            int numOfSys = configIni.GetInteger("RMS", "Num Of Vision System", 1);
            _visionCfg = new VisionConfig(numOfSys);
            //
            return;
        }

        /// <summary>
        /// query option
        /// </summary>
        /// <returns></returns>
        public bool WithVisionOption()
        {
            return _rmsWithVision;
        }

        #region RMS Export routines
        /// <summary>
        /// export handler recipe to [Recipe].mdb
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ExportMdb(string recipeName)
        {
            ZipUnZipFile zip = new ZipUnZipFile();
            string handlerRecipeFile = recipeName + ".mdb";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, handlerRecipeFile);
            // export mdb file
            List<string> optionList = new List<string>();
            List<string> packageList = new List<string>();

            optionList = _exportImportSvc.GetOptionList((int)ExportImportService.OPTION_TYPE.ALL_DATA);
            packageList = _exportImportSvc.GetPackageList(recipeName);
            if (packageList.Count == 0)
            {
                return false;
            }

            if (!Directory.Exists(FolderConstData.PPDIR_TEMP_FOLDER))
            {
                Directory.CreateDirectory(FolderConstData.PPDIR_TEMP_FOLDER);
            }

            if (!_exportImportSvc.ExportData(handlerRecipeTmpFilePath, optionList, packageList))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// inform vision to export the recipe
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ExportVision(string recipeName)
        {
            runtimeIni.IniWriteValue("Recipe Update Status", "Recipe Name", recipeName);
            // cause circular dependency
            //_machineSvc.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.GUI_REQUEST_GP_EXPORT_RECIPE);
            return true;
        }

        /// <summary>
        /// ZipRecipe
        /// <inputFile>
        /// D:\PPDIR\Temp\RecipeName.mdb
        /// D:\PPDIR\RecipeName_GP.zip
        /// D:\PPDIR\GPINFO.zip
        /// </inputFile>
        /// <outputFile>RecipeName.zip</outputFile>
        /// <zipContent>
        /// RecipeName.mdb
        /// RecipeName_GP.zip
        /// GPINFO.zip
        /// </zipContent>
        /// </summary>
        /// <param name="recipename"></param>
        public bool ZipRecipe(string recipeName)
        {
            ZipUnZipFile zip = new ZipUnZipFile();

            string recipeZip = recipeName + ".zip";
            string handlerRecipeFile = recipeName + ".mdb";

            string recipeZipFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, recipeZip);
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, handlerRecipeFile);
 
            //
            List<Tuple<string, string>> filesList = new List<Tuple<string, string>> 
                                { 
                                    new Tuple<string, string>(handlerRecipeTmpFilePath, handlerRecipeTmpFilePath) 
                                };
            // vision option
            if (WithVisionOption()
                && _zipIncludeVisionItem)
            {
                _visionCfg.InitParameters(recipeName);
                List<visionRmsFiles> visionRms = _visionCfg.RmsRecipe();

                string gpExportPath = configIni.GetString("GP Vision", "GP RMS Map Drive Path", @"N:\", true);

                foreach (var item in visionRms)
                {
                    filesList.Add(new Tuple<string, string>(
                            System.IO.Path.Combine(gpExportPath, item.recipeFile),
                            System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, item.recipeFile)
                            ));

                    filesList.Add(new Tuple<string, string>(
                            System.IO.Path.Combine(gpExportPath, item.gpInfoFile),
                            System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, item.gpInfoFile)
                            ));
                }

                // prepare temp folder if not exist
                List<string> gpSysFolder = _visionCfg.SysFolder();

                foreach (string gpFolder in gpSysFolder)
                {
                    string folder = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, gpFolder);
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                    else
                    {
                        // delete all the file within folder to avoid cluttering with old residual files
                        DirectoryInfo dir = new DirectoryInfo(folder);
                        foreach (FileInfo fi in dir.GetFiles())
                        {
                            try
                            {
                                fi.Delete();
                            }
                            catch (Exception) { } // Ignore all exceptions
                        }
                    }
                }
            }
            //
            string[] arrZipFiles = new string[filesList.Count];
            // copy to temp folder for zipping process
            int i = 0;
            foreach (var item in filesList)
            {
                if (item.Item1 != item.Item2)
                {
                    if (!CopyFile(item.Item1, item.Item2, true))
                    {
                        return false;
                    }
                    Thread.Sleep(50);
                }

                // prepare list of files to zip
                arrZipFiles[i++] = item.Item2;
            }

            //make to zip file
            zip.CreateZipFile(arrZipFiles, recipeZipFilePath, FolderConstData.PPDIR_TEMP_FOLDER);

            if (!zip.IsZipDone(2))
                return false;

            // success create <RecipeName>.zip, delete the temp file
            foreach (string item in arrZipFiles)
            {
                try
                {
                    File.Delete(item);
                }
                catch (Exception) { } // Ignore all exceptions
            }

            return true;
        } 
        #endregion

        #region RMS Import routines
        /// <summary>
        /// unzip all files recipe [Recipe].zip
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool UnZipRecipe(string recipeName)
        {
            string handlerRecipeFile = recipeName + ".mdb";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, handlerRecipeFile);

            // prepare temp folder
            if (!Directory.Exists(FolderConstData.PPDIR_TEMP_FOLDER))
            {
                Directory.CreateDirectory(FolderConstData.PPDIR_TEMP_FOLDER);
            }

            // prepare list of files extracted
            List<string> outputFiles = new List<string> { handlerRecipeTmpFilePath };
            List<Tuple<string, string>> gpWorkFiles = new List<Tuple<string, string>>();
            List<Tuple<string, string>> gpBackupFiles = new List<Tuple<string, string>>();
            if (WithVisionOption()
                && _zipIncludeVisionItem)
            {
                _visionCfg.InitParameters(recipeName);
                List<visionRmsFiles> visionRms = _visionCfg.RmsRecipe();

                string gpExportPath = configIni.GetString("GP Vision", "GP RMS Map Drive Path", @"N:\", true);

                string backupPath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, "Backup");

                foreach (var item in visionRms)
                {
                    string tmpVisionRecipe = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, item.recipeFile);
                    string tmpGpInfo = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, item.gpInfoFile);
                    // prepare gp option component
                    outputFiles.Add(tmpVisionRecipe);
                    outputFiles.Add(tmpGpInfo);
                    //
                    gpWorkFiles.Add(new Tuple<string, string>(
                            tmpVisionRecipe,
                            System.IO.Path.Combine(gpExportPath, item.recipeFile)));

                    gpWorkFiles.Add(new Tuple<string, string>(
                            tmpGpInfo,
                            System.IO.Path.Combine(gpExportPath, item.gpInfoFile)));

                    // backup file
                    gpBackupFiles.Add(new Tuple<string, string>(
                            tmpVisionRecipe,
                            System.IO.Path.Combine(backupPath, item.recipeFile)));

                    gpBackupFiles.Add(new Tuple<string, string>(
                            tmpGpInfo,
                            System.IO.Path.Combine(backupPath, item.gpInfoFile)));

                }

                if (!Directory.Exists(backupPath))
                {
                    Directory.CreateDirectory(backupPath);
                }

                // prepare temp folder if not exist
                List<string> gpSysFolder = _visionCfg.SysFolder();

                foreach (string gpFolder in gpSysFolder)
                {
                    string folder = System.IO.Path.Combine(backupPath, gpFolder);
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                }

            }
            // D:\PPDIR\[Recipe].zip
            string recipeZipFile = recipeName + ".zip";
            string recipeZipFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, recipeZipFile);

            // checking recipe zip file exist
            if (!File.Exists(recipeZipFilePath))
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                string msg = String.Format("Recipe Zip file does not exist to load recipe data.\n[{0}]!", recipeZipFilePath);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return false;
            }

            // unzip recipe.zip file
            ZipUnZipFile zip = new ZipUnZipFile();
            zip.ExtractZipFile(recipeZipFilePath, FolderConstData.PPDIR_TEMP_FOLDER);

            // check all unzipped files exist
            foreach (string file1 in outputFiles)
            {
                // check unzip file exist
                if (!File.Exists(file1))
                {
                    string msg = String.Format("Recipe file does not exist after unzip!\n[{0}]\nPlease Check Zip File at PPDIR Folder!\n[{1}]", file1, recipeZipFilePath);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                    return false;
                }
            }

            // move GP zip file to GP share Folder
            foreach (var gpFile in gpWorkFiles)
            {
                if (!CopyFile(gpFile.Item1, gpFile.Item2, true))
                {
                    return false;
                }
            } 
            
            // backup a copy to backup folder
            foreach (var gpFile in gpBackupFiles)
            {
                if (!CopyFile(gpFile.Item1, gpFile.Item2, true))
                {
                    return false;
                }

                try
                {
                    // delete gp tmp file
                    File.Delete(gpFile.Item1);
                }
                catch (Exception) { } // Ignore all exceptions

                Thread.Sleep(50);
            }

            return true;
        }

        /// <summary>
        /// inform vision to import recipe
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ImportVision(string recipeName)
        {
            runtimeIni.IniWriteValue("Recipe Update Status", "Recipe Name", recipeName);

            //send inform Handler to GP Zip file ready for import recipe
            //_machineSvc.SendMessageToHandler((int)RunClasses.RUN_CLASS_XYTHETA_VISION, (int)MessageEnum.GUI_REQUEST_GP_IMPORT_RECIPE);
            return true;
        }

        /// <summary>
        /// import [Recipe].mdb into MitPkg.mdb
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ImportMdb(string recipeName)
        {
            string recipeFile = recipeName + ".mdb";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, recipeFile);

            // select option
            bool bLoadDeviceInfoOnly = configIni.GetBool("SECSGEM", "RecipeImportDeviceInfoOnly", "TRUE", true);
            List<string> optionlist = new List<string>();
            optionlist = _exportImportSvc.GetOptionList(bLoadDeviceInfoOnly
                                                                    ? (int)ExportImportService.OPTION_TYPE.DEVICE_DATA
                                                                    : (int)ExportImportService.OPTION_TYPE.ALL_DATA);

            // import database .mdb file to package database.    
            if (!_exportImportSvc.ImportData(handlerRecipeTmpFilePath, optionlist, true))
            {
                string msg = String.Format("Fail to Import the recipe file [{0}]!", handlerRecipeTmpFilePath);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return false;
            }

            //
            var recipedata1 = (RecipeData)_recipeHandler.GetRecipe("Recipe Name", recipeName);
            //
            if (recipedata1 == null)
            {
                // not found
                return false;
            }

            string backupPath = System.IO.Path.Combine(FolderConstData.PPDIR_TEMP_FOLDER, "Backup");
            string handlerRecipeBackupFilePath = System.IO.Path.Combine(backupPath, recipeFile);
            //
            if (!CopyFile(handlerRecipeTmpFilePath, handlerRecipeBackupFilePath, true))
            {
                //
            }

            try
            {
                File.Delete(handlerRecipeTmpFilePath);
            }
            catch (Exception) { } // Ignore all exceptions

            Thread.Sleep(50);
            // MoveZipFileToBackup(recipename);

            return true;
        } 
        #endregion

        #region public Formatted Recipe Methods

        /// <summary>
        /// ImportFormattedRcp
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ImportFormattedRcp(string recipeName)
        {
            string recipeFile = recipeName + ".rcp";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, recipeFile);

            // select option
            bool bLoadDeviceInfoOnly = configIni.GetBool("SECSGEM", "RecipeImportDeviceInfoOnly", "TRUE", true);

            // import database .rcp file to package database.    
            if (!_exportImportSvc.ImportFormattedData(handlerRecipeTmpFilePath, bLoadDeviceInfoOnly))
            {
                string msg = String.Format("Fail to Import the recipe file [{0}]!", handlerRecipeTmpFilePath);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return false;
            }

            //
            var recipedata1 = (RecipeData)_recipeHandler.GetRecipe("Recipe Name", recipeName);
            //
            if (recipedata1 == null)
            {
                _recipeHandler.LoadRecipe(recipeName);
                // not found
               // return false;
            }
            return true;
        }
        /// <summary>
        /// export handler recipe to [Recipe].rcp
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ExportFormattedRcp(string recipeName)
        {
            ZipUnZipFile zip = new ZipUnZipFile();
            string handlerRecipeFile = recipeName + ".rcp";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, handlerRecipeFile);
            List<Tuple<string, string>> filesList = new List<Tuple<string, string>>();

            if (!Directory.Exists(FolderConstData.PPDIR_FOLDER))
            {
                Directory.CreateDirectory(FolderConstData.PPDIR_FOLDER);
            }
              // vision option
            if (WithVisionOption()
                && _zipIncludeVisionItem)
            {
                _visionCfg.InitParameters(recipeName);
                List<visionRmsFiles> visionRms = _visionCfg.RmsRecipe();

                string gpExportPath = configIni.GetString("GP Vision", "GP RMS Map Drive Path", @"N:\", true);

                foreach (var item in visionRms)
                {
                    filesList.Add(new Tuple<string, string>(
                            System.IO.Path.Combine(gpExportPath, item.recipeFile),
                            System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, item.recipeFile)
                            ));

                    //filesList.Add(new Tuple<string, string>(
                    //        System.IO.Path.Combine(gpExportPath, item.gpInfoFile),
                    //        System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, item.gpInfoFile)
                    //        ));
                }
                foreach (var item in filesList)
                {
                    if (item.Item1 != item.Item2)
                    {
                        if (!CopyFile(item.Item1, item.Item2, true))
                        {
                            return false;
                        }
                        Thread.Sleep(50);
                    }
                }
            }

            if (!_exportImportSvc.ExportFormattedData(recipeName, FolderConstData.PPDIR_FOLDER, WithVisionOption()))
            {
                return false;
            }

            return true;
        }
        
        /// <summary>
        /// Extract all files recipe [Recipe].rcp
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        public bool ExtractFormattedRecipe(string recipeName)
        {
            string handlerRecipeFile = recipeName + ".rcp";
            string handlerRecipeTmpFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, handlerRecipeFile);

            // prepare temp folder
            if (!Directory.Exists(FolderConstData.PPDIR_FOLDER))
            {
                Directory.CreateDirectory(FolderConstData.PPDIR_FOLDER);
            }

            // D:\PPDIR\[Recipe].rcp
            string recipeFormattedFile = recipeName + ".rcp";
            string recipeFormattedFilePath = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, recipeFormattedFile);

            // checking recipe rcp file exist
            if (!File.Exists(recipeFormattedFilePath))
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                string msg = String.Format("Recipe Formatted file does not exist to load recipe data.\n[{0}]!", recipeFormattedFilePath);
                MessageBoxView msgbox = new MessageBoxView(msg);
                msgbox.ShowDialog();
                return false;
            }

            // prepare list of files extracted
            List<string> outputFiles = new List<string> { handlerRecipeTmpFilePath };
            List<Tuple<string, string>> gpWorkFiles = new List<Tuple<string, string>>();
            if (WithVisionOption()
                && _zipIncludeVisionItem)
            {
                _visionCfg.InitParameters(recipeName);
                List<visionRmsFiles> visionRms = _visionCfg.RmsRecipe();

                string gpExportPath = configIni.GetString("GP Vision", "GP RMS Map Drive Path", @"N:\", true);

                foreach (var item in visionRms)
                {
                    var recipeFile = item.recipeFile.Replace(".zip", ".rcp");
                    var gpInfoFile = item.gpInfoFile.Replace(".zip", ".rcp");
                    string VisionRecipe = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, recipeFile);
                    string GpInfo = System.IO.Path.Combine(FolderConstData.PPDIR_FOLDER, gpInfoFile);
                    // prepare gp option component
                    outputFiles.Add(VisionRecipe);
                   // outputFiles.Add(GpInfo);
                    //
                    gpWorkFiles.Add(new Tuple<string, string>(
                            VisionRecipe,
                            System.IO.Path.Combine(gpExportPath, recipeFile)));

                    //gpWorkFiles.Add(new Tuple<string, string>(
                    //        GpInfo,
                    //        System.IO.Path.Combine(gpExportPath, gpInfoFile)));

                }
                _exportImportSvc.GetGPFormattedFile(recipeFormattedFilePath);
            }

            // check all extracted files exist
            foreach (string file1 in outputFiles)
            {
                // check unzip file exist
                if (!File.Exists(file1))
                {
                    string msg = String.Format("Recipe file does not exist after Extract data!\n[{0}]\nPlease Check Formatted Recipe File at PPDIR Folder!\n[{1}]", file1, recipeFormattedFilePath);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                    return false;
                }
            }

            // move GP formattted file to GP share Folder
            foreach (var gpFile in gpWorkFiles)
            {
                if (gpFile.Item1 != gpFile.Item2)
                {
                    if (!CopyFile(gpFile.Item1, gpFile.Item2, true))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        /// <summary>
        /// RemoveDataAtIniFile
        /// </summary>
        /// <param name="sectionname"></param>
        /// <param name="filename"></param>
        private void RemoveDataAtIniFile(string sectionname,string filename)
        {
        }
         #endregion
        #region Private Methods

        /// <summary>
        /// copy file
        /// </summary>
        /// <param name="srcFile"></param>
        /// <param name="destFile"></param>
        /// <returns></returns>
        private bool CopyFile(string srcFile, string destFile, bool overwrite = false, bool promptIfFail = true)
        {
            try
            {
                File.Copy(srcFile, destFile, overwrite);
            }
            catch (IOException copyError)
            {
                //Console.WriteLine(copyError.Message);
                if (promptIfFail)
                {
                    string msg = String.Format("{0}!\nPlease Check File!", copyError.Message);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                }

                return false;
            }

            return true;
        }

        /// <summary>
        /// copy file
        /// </summary>
        /// <param name="srcFile"></param>
        /// <param name="destFile"></param>
        /// <returns></returns>
        private bool MoveFile(string srcFile, string destFile, bool promptIfFail = true)
        {
            try
            {
                File.Move(srcFile, destFile);
            }
            catch (IOException moveError)
            {
                //Console.WriteLine(copyError.Message);
                if (promptIfFail)
                {
                    string msg = String.Format("{0}!\nPlease Check File!", moveError.Message);
                    MessageBoxView msgbox = new MessageBoxView(msg);
                    msgbox.ShowDialog();
                }

                return false;
            }

            return true;
        }
        
        #endregion
        struct visionRmsFiles
        {
            public string recipeFile;
            public string gpInfoFile;

        }

        class VisionConfig
        {
            int _numOfSys;

            List<visionRmsFiles> _rmsRecipe;
            List<string> _sysFolder = new List<string>();

            public VisionConfig(int numOfVisionSys = 1)
            {
                _numOfSys = numOfVisionSys;
            }

            /// <summary>
            /// vision rms file system
            /// for multiPC,
            /// D:\PPDIR\PC1\[Recipe]_GP.zip
            /// D:\PPDIR\PC1\GPINFO.zip
            /// D:\PPDIR\PC2\[Recipe]_GP.zip
            /// D:\PPDIR\PC2\GPINFO.zip
            /// </summary>
            /// <param name="recipeName"></param>
            public void InitParameters(string recipeName)
            {
                _rmsRecipe = new List<visionRmsFiles>();

                if (_numOfSys > 1)
                {
                    for (int sys = 1; sys <= _numOfSys; sys++)
                    {
                        string sysFolder = "PC" + sys;
                        _sysFolder.Add(sysFolder);
                        _rmsRecipe.Add(new visionRmsFiles
                        {
                            recipeFile = sysFolder + "\\" + recipeName + "_GP.zip",
                            gpInfoFile = sysFolder + "\\" + "GPINFO.zip"
                        });
                    }

                }
                else
                {
                    // single PC
                    _rmsRecipe.Add(new visionRmsFiles { recipeFile = recipeName + "_GP.zip", gpInfoFile = "GPINFO.zip" });
                }
            }

            public List<visionRmsFiles> RmsRecipe()
            {
                return _rmsRecipe;
            }

            public List<string> SysFolder()
            {
                return _sysFolder;
            }
        }
    }
}
