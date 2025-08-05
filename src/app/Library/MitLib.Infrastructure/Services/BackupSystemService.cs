// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BackupSystemSevice.cs" company="">
//
// </copyright>
// <summary>
//   The Backup System Sevice.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Services
{
    using Microsoft.Win32;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Views;
    using MitLib.Utility.IniFiles;
    using MitLib.Utility.ZipUnZipFile;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using Utility;

    /// <summary>
    /// The alarm service.
    /// </summary>
    [Export(typeof(IBackupSystemService))]
    //  [PartCreationPolicy(CreationPolicy.Shared)]
    public class BackupSystemService : IBackupSystemService
    {
        #region Fields

        private bool IsDirectBackupFolder = true;
        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        private Stack<Process> _startedProcesses = new Stack<Process>();

        private const string databasefilePath = @"D:\Machine\Database";
        private const string inifilePath = @"D:\Machine\Ini";
        private const string startupAppPath = @"D:\Machine\BackupData\StartApp\";
        private const string EndAppPath = @"D:\Machine\BackupData\EndApp\";
        private const string databasebackupPath = @"D:\Machine\BackupData\Database";
        private const string inibackupPath = @"D:\Machine\BackupData\ini";

        // Data log files path
        private const string LOT_REPORT_PATH = @"D:\Machine\Report\Lot_";

        private const string PKG_REPORT_PATH = @"D:\Machine\Report\Pkg_";
        private const string MSG_REPORT_PATH = @"D:\Machine\Report\Msg_";

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Backup System Sevice
        /// </summary>
        [ImportingConstructor]
        public BackupSystemService()
        {
        }

        #endregion Constructors and Destructors

        #region Method and function

        /// <summary>
        /// BackupSystemFile command function
        /// </summary>

        public void ManualBackupSystemfile()
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.Filter = "*.zip|*.*";

            if (saveDlg.ShowDialog() == true)
            {
                string backupfilename = saveDlg.FileName.ToLower().Contains(".zip") ? saveDlg.FileName : saveDlg.FileName + ".zip";
                SetDirectBackup(true);
                CreateBackupFile(backupfilename);
                string msg = String.Format("Data File is successfully Backup at [{0}]!", backupfilename);
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
            }
        }

        /// <summary>
        /// BackupSystemFile command function
        /// </summary>
        public bool BackupSystemFile(bool startup)
        {
            string backupFilename = "";

            bool bEnable = configIni.GetBool("Backup File System", "Enable", "1", true);
            if (!bEnable)
            {
                return false;
            }

            string backupFolder = "";
            string curDateTime = DateTime.Now.ToString(DateFormat.TIME_FORMAT);
            if (startup)
            {
                backupFolder = startupAppPath;
                backupFilename = backupFolder + "StartAppBackup" + "_" + curDateTime + ".zip";
            }
            else
            {
                backupFolder = EndAppPath;
                backupFilename = backupFolder + "EndAppBackup" + "_" + curDateTime + ".zip";
            }

            if (!Directory.Exists(backupFolder))
            {
                Directory.CreateDirectory(backupFolder);
            }
            // cleanup folder
            CleanupBackupFolder(startup);

            try
            {
                CreateBackupFile(backupFilename);
                this.Log().Info("Backup System Files Finished");
            }
            catch (Win32Exception e)
            {
                this.Log().ErrorFormat("Fail to do backup zip file!", backupFilename, e);
                MessageBoxView messagebox = new MessageBoxView("Fail to do backup zip file!!");
                messagebox.ShowDialog();

                return false;
            }
            return true;
        }

        /// <summary>
        /// Create Backup File
        /// </summary>
        /// <param name="filename"></param>
        public void CreateBackupFile(string filename)
        {
            Debug.WriteLine("Get file to Zip.");

            ZipUnZipFile zip = new ZipUnZipFile();
            string[] zipfilelist = GetBackupFileName();

            Debug.WriteLine("Already Get file to Zip.");

            if (zipfilelist.Length > 0)
            {
                bool isCompleted = MethodPool.ExecuteSynchronouslyWithTimeLimit(TimeSpan.FromMilliseconds(600), () => zip.CreateZipFile(zipfilelist, filename));
                if (!isCompleted)
                {
                    MessageBoxView msgBox = new MessageBoxView("Backup System Files Timeout");
                    msgBox.ShowDialog();
                }
            }
        }

        /// <summary>
        /// Set Direct Backup
        /// </summary>
        /// <param name="bDirectbackup"></param>
        public void SetDirectBackup(bool bDirectbackup)
        {
            IsDirectBackupFolder = bDirectbackup;
            if (!bDirectbackup)
            {
                CopyFileToBackupFolder();
            }
        }

        /// <summary>
        /// Cleanup Backup Folder
        /// </summary>
        /// <param name="bStartup"></param>
        private void CleanupBackupFolder(bool bStartup)
        {
            string backupFolder = bStartup ? startupAppPath : EndAppPath;

            DirectoryInfo info = new DirectoryInfo(backupFolder);
            FileInfo[] files = info.GetFiles().OrderBy(p => p.CreationTime).ToArray();

            int keepNumOfFiles = configIni.GetInteger("Backup File System", "Numbers Of File To Keep", 5);
            int numFilesToDelete = files.Length - keepNumOfFiles;

            for (int nIndex = 0; nIndex < numFilesToDelete; nIndex++)
            {
                // delete the oldest file first
                File.Delete(files[nIndex].FullName);
            }
        }

        /// <summary>
        /// GetbackupFileName
        /// </summary>
        /// <returns></returns>
        private string[] GetBackupFileName()
        {
            string[] backupFolder = { databasefilePath, inifilePath };
            if (!IsDirectBackupFolder)
            {
                backupFolder[0] = databasebackupPath;  // mdb
                backupFolder[1] = inibackupPath;       // ini
            }

            List<string> fileList = new List<string>();

            string[] arrMdbFiles = System.IO.Directory.GetFiles(backupFolder[0], "*.mdb");
            string[] arrIniFiles = System.IO.Directory.GetFiles(backupFolder[1], "*.ini");

            if (arrMdbFiles != null)
            {
                fileList.AddRange(arrMdbFiles);
            }

            if (arrIniFiles != null)
            {
                fileList.AddRange(arrIniFiles);
            }

            return fileList.ToArray();
        }

        /// <summary>
        /// CopyFileToBackupFolder
        /// </summary>
        private void CopyFileToBackupFolder()
        {
            try
            {
                // copy data base
                Copy(databasefilePath, databasebackupPath);
                //copy ini file
                Copy(inifilePath, inibackupPath);
            }
            catch (IOException ioex)
            {
                this.Log().Error("CopyFileToBackupFolder() : " + ioex.Message);
            }
}

        /// <summary>
        /// Copy directory
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        private void Copy(string sourceDirectory, string targetDirectory)
        {
            DirectoryInfo diSource = new DirectoryInfo(sourceDirectory);
            DirectoryInfo diTarget = new DirectoryInfo(targetDirectory);

            CopyAll(diSource, diTarget);
        }

        /// <summary>
        /// Copy All
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        private void CopyAll(DirectoryInfo source, DirectoryInfo target)
        {
            Directory.CreateDirectory(target.FullName);

            // Copy each file into the new directory.
            foreach (FileInfo fi in source.GetFiles())
            {
                if (fi.Name != "users.mdb")
                {
                    Console.WriteLine(@"Copying {0}\{1}", target.FullName, fi.Name);
                    try
                    {
                        string destfile = Path.Combine(target.FullName, fi.Name);
                        fi.CopyTo(destfile, true);
                        File.SetAttributes(destfile, FileAttributes.Normal);

                    }
                    catch (IOException ioex)
                    {
                        this.Log().Error("CopyFileToBackupFolder() : " + ioex.Message);
                    }
                }
            }

            // Copy each subdirectory using recursion.
            foreach (DirectoryInfo diSourceSubDir in source.GetDirectories())
            {
                DirectoryInfo nextTargetSubDir =
                    target.CreateSubdirectory(diSourceSubDir.Name);
                CopyAll(diSourceSubDir, nextTargetSubDir);
            }
        }

        #endregion Method and function
    }
}