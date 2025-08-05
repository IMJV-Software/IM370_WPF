// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ExportImportService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ExportImportService
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using ADODB;
    using ADOX;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RecipeDatas;
    using MitLib.Infrastructure.RecipeHandlers;
    using MitLib.Infrastructure.Views;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data;
    using System.Data.OleDb;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using MitLib.Infrastructure.Utilities;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using System.Text.RegularExpressions;
    using System.Reflection;
    using MitLib.Infrastructure.Logging;

    /// <summary>
    /// Defines the <see cref="ExportImportService" />
    /// </summary>
    [Export(typeof(IExportImportService))]
    public class ExportImportService : IExportImportService
    {
        #region Constructor & Destructor

        /// <summary>
        /// Export Import service
        /// </summary>
        /// <param name="INIPath"></param>
        [ImportingConstructor]
        public ExportImportService(IEventAggregator _eventAggregator,IMachineDataService<MotorPositionDto> _pkgmotorposservice, IMachineDataService<MotorSpeedDto> _pkgmotorspeedservice/*, IMachineDataService<PackageInfoDto> service*/,
            IRecipeHandler _recipeHandler, IPackageHandler _packageHandler)
        {
            //this.recipeservice = _recipeservice; //Jannex
            this.pkgmotorposservice = _pkgmotorposservice;
            this.pkgmotorspeedservice = _pkgmotorspeedservice;
            //this.service = service;
            packageHandler = _packageHandler;
            this.eventAggregator = _eventAggregator;
            recipeHandler = _recipeHandler;

            //eventAggregator.GetEvent<RecipeLoadedEvent>().Subscribe(OnRecipeLoaded, ThreadOption.UIThread);
        }

        #endregion Constructor & Destructor

        #region Fields & Constant

        #region Private Fields

        /// <summary>
        /// Recipe Management service
        /// </summary>
        private readonly IRecipeHandler recipeHandler;

        /// <summary>
        /// Pkg Position service
        /// </summary>
        private readonly IMachineDataService<MotorPositionDto> pkgmotorposservice;

        /// <summary>
        /// Pkg motor speed service
        /// </summary>
        private readonly IMachineDataService<MotorSpeedDto> pkgmotorspeedservice;

        /// <summary>
        /// genericDatabase
        /// </summary>
        private GenericDatabase genericDatabase = new GenericDatabase();

        /// <summary>
        ///     Gets or sets the event aggregator.
        /// </summary>
        private readonly IEventAggregator eventAggregator;

        /// <summary>
        /// Package Handler
        /// </summary>
        private readonly IPackageHandler packageHandler;

        #endregion Private Fields

        #region Constant

        private const string SOURCE_PKG_DATA = @"D:\Machine\Database\MitPkg.mdb";

        private const string COPYBACKUP = @"D:\Machine\Database\MitPkg_Backup.mdb";

        private const string RECIPEMANAGEMENT = "RecipeManagement";

        private const string PACKAGEINFO = "PackageInfo";

        private const string MOTORPOSITION = "MotorPosition";

        private const string MOTORSPEED = "MotorSpeed";

        #endregion Constant

        #endregion Fields & Constant

        #region Private Methods
        /// <summary>
        /// copy file
        /// </summary>
        /// <param name="srcFile"></param>
        /// <param name="destFile"></param>
        /// <returns></returns>
        private bool CopyFile(string srcFile, string destFile, bool overwrite = false, bool promptIfFail = false)
        {
            try
            {
                File.Copy(srcFile, destFile, overwrite);
            }
            catch (IOException copyError)
            {
                this.Log().Error("CopyFile() : " + copyError.Message);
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
        /// Update Export file data
        /// </summary>
        /// <param name="packagelist"></param>
        /// <param name="optionlist">The optionlist<see cref="List{string}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        private bool UpdateExportFileData(List<string> packagelist, List<string> optionlist)
        {
            bool IsDeviceInfo = false;
            bool IsMotorPosition = false;
            bool IsMotorSpeed = false;

            if (packagelist == null)
            {
                return false;
            }

            foreach (string opt in optionlist)
            {
                if (opt == MOTORSPEED)
                {
                    IsMotorSpeed = true;
                }
                else if (opt == MOTORPOSITION)
                {
                    IsMotorPosition = true;
                }
                else if ((opt == PACKAGEINFO) || (opt == RECIPEMANAGEMENT))
                {
                    IsDeviceInfo = true;
                }
            }

            if (IsDeviceInfo)
            {
                var packagecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
                var packages = packageHandler.GetAllPackage();
                foreach (PackageData package in packages)
                {
                    if (!packagelist.Contains(package.Name))
                    {
                        packageHandler.RemovePackage(package.Name);
                    }
                }
                    var recipedata = recipeHandler.GetAllRecipe().ToList();
                    foreach (RecipeData recipeItem in recipedata)
                    {
                        if (!packagelist.Contains(recipeItem.PackageName))
                        {
                            recipeHandler.RemoveRecipe(recipeItem.RecipeName);
                        }
                    }
            }
            if (IsMotorPosition)
            {
                var mplist = this.pkgmotorposservice.FindAll();
                if (mplist.Count <= 0)
                {
                    return false;
                }
                var templist = this.pkgmotorposservice.FindSome("Position Name", mplist[0].PositionName);
                foreach (MotorPositionDto mp in templist)
                {
                    bool bfound = false;
                    foreach (string packagename in packagelist)
                    {
                        if (mp.PackageName == packagename)
                        {
                            bfound = true;
                        }
                    }
                    if (!bfound)
                    {
                        this.pkgmotorposservice.Delete("Package Name", mp.PackageName);
                    }
                }
            }
            if (IsMotorSpeed)
            {
                var mslist = this.pkgmotorspeedservice.FindAll();
                if (mslist.Count <= 0)
                {
                    return false;
                }
                var templist = this.pkgmotorspeedservice.FindSome("Motor Name", mslist[0].MotorName);

                foreach (MotorSpeedDto ms in templist)
                {
                    bool bfound = false;
                    foreach (string packagename in packagelist)
                    {
                        if (ms.PackageName == packagename)
                        {
                            bfound = true;
                        }
                    }
                    if (!bfound)
                    {
                        this.pkgmotorspeedservice.Delete("Package Name", ms.PackageName);
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// create database file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>The <see cref="bool"/></returns>
        private bool CreateAccessFile(string filename)
        {
            if (File.Exists(filename))
            {
                File.Delete(filename);
            }
            try
            {
                ADOX.Catalog cat = new ADOX.Catalog();
                string str = "provider=Microsoft.Jet.OleDb.4.0;Data Source=" + filename;
                cat.Create(str);
                ADODB.Connection con = cat.ActiveConnection as ADODB.Connection;
                if (con != null)
                    con.Close();

                cat = null;
                return true;
            }
            catch (Exception e)
            {
                this.Log().ErrorFormat("Exception: ", e.Message);
                return false;
            }
        }

        /// <summary>
        /// Open database
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private Catalog OpenDatabase(string filename)
        {
            string _ConnectionString = String.Format("Provider=Microsoft.Jet.OLEDB.4.0;" + @"data source={0}", filename);

            Catalog catalog = new Catalog();
            Connection connection = new Connection();

            try
            {
                connection.Open(_ConnectionString);
                catalog.ActiveConnection = connection;
            }
            catch (Exception)
            {
                catalog.Create(_ConnectionString);
            }
            return catalog;
        }

        /// <summary>
        /// Create in new table
        /// </summary>
        /// <param name="filename">The filename<see cref="string"/></param>
        /// <param name="tablename"></param>
        private void CreateInNewTable(string filename, string tablename)
        {
            // First create an new database if necessary
            Catalog cat = OpenDatabase(filename);

            // Create a new table "Publisher" using ADOX ...
            Table table = new Table();
            table.Name = tablename;
            cat.Tables.Append(table);
        }

        /// <summary>
        /// The InsertTable
        /// </summary>
        /// <param name="path_from">The path_from<see cref="string"/></param>
        /// <param name="path_to">The path_to<see cref="string"/></param>
        /// <param name="_tables">The _tables<see cref="List{string}"/></param>
        private void InsertTable(string path_from, string path_to, List<string> _tables)
        {
            string conString = ("Provider=Microsoft.JET.OLEDB.4.0;data source="
                                            + path_to + ";Persist Security Info=False;");
            OleDbConnection dbconn = new OleDbConnection(conString);
            dbconn.Open();
            OleDbCommand dbcommand = new OleDbCommand();

            genericDatabase.OpenDatabase(path_from);
            _tables.ForEach(delegate (String name)
            {
                //to check empty table or not
                DataTable dtTable = genericDatabase.FindAll(name);
                if (dtTable != null && dtTable.Rows.Count > 0)
                {
                        string selQuery = "SELECT f.* INTO " + name + " FROM " + name
                                                               + " AS f IN '" + path_from + "';";

                        dbcommand.CommandText = selQuery;
                        dbcommand.CommandType = CommandType.Text;
                        dbcommand.Connection = dbconn;
                        int result = dbcommand.ExecuteNonQuery();
                    }
            });
            genericDatabase.CloseDatabase();

            dbconn.Close();
            Thread.Sleep(100);
            if (dbconn.State == ConnectionState.Open)
            {
                dbconn.Close();
            }
        }

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// The GetPackageList
        /// </summary>
        /// <param name="recipename">The recipename<see cref="string"/></param>
        /// <returns>The <see cref="List{string}"/></returns>
        public List<string> GetPackageList(string recipename)
        {
            List<string> packagelist = new List<string>();
            var recipecolumnname = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;

            var recipe = (RecipeData)recipeHandler.GetRecipe(recipecolumnname, recipename);
            if (recipe != null)
                packagelist.Add(recipe.PackageName);

            return packagelist;
            //List<string> packagelist = new List<string>();
            //var recipelist = recipeservice.FindAll();
            //List<RecipeManagementDto> recipeinfolist = new List<RecipeManagementDto>();
            //recipelist.ToList().ForEach(recipeinfolist.Add);
            //int i = recipeinfolist.FindIndex(x => x.RecipeName == recipename);
            //if (i >= 0)
            //{
            //    packagelist.Add(recipeinfolist[i].PackageName);
            //}
            //return packagelist;
        }

        /// <summary>
        /// Get the type of option
        /// </summary>
        /// <param name="iType">The iType<see cref="int"/></param>
        /// <returns></returns>
        public List<string> GetOptionList(int iType)
        {
            List<string> optiondata = new List<string>();
            if (iType == (int)OPTION_TYPE.ALL_DATA)
            {
                optiondata.Add(PACKAGEINFO);
                optiondata.Add(RECIPEMANAGEMENT);
                optiondata.Add(MOTORPOSITION);
                optiondata.Add(MOTORSPEED);
            }
            else if (iType == (int)OPTION_TYPE.DEVICE_DATA)
            {
                optiondata.Add(PACKAGEINFO);
                optiondata.Add(RECIPEMANAGEMENT);
            }
            else
            {
                optiondata.Add(PACKAGEINFO);
                optiondata.Add(RECIPEMANAGEMENT);
                optiondata.Add(MOTORPOSITION);
            }
            return optiondata;
        }

        /// <summary>
        /// Export package data command
        /// </summary>
        /// <param name="filename">The filename<see cref="string"/></param>
        /// <param name="optionlist">The optionlist<see cref="List{string}"/></param>
        /// <param name="packagelist">The packagelist<see cref="List{string}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool ExportData(string filename, List<string> optionlist, List<string> packagelist)
        {
            if (packagelist.Count <= 0)
            {
                return false;
            }

            if (optionlist.Count <= 0)
            {
                return false;
            }
            if (filename == "")
            {
                return false;
            }

            if (!CopyFile(SOURCE_PKG_DATA, COPYBACKUP, true))
            {
                return false;
            }

            if (!UpdateExportFileData(packagelist, optionlist))
            {
                CopyFile(COPYBACKUP, SOURCE_PKG_DATA, true);
                return false;
            }

            string des = filename;

            if (!CreateAccessFile(des))
            {
                CopyFile(COPYBACKUP, SOURCE_PKG_DATA, true);
                return false;
            }

            InsertTable(SOURCE_PKG_DATA, des, optionlist);

            // copy back origin file
            if (!CopyFile(COPYBACKUP, SOURCE_PKG_DATA, true))
            {
                return false;
            }
            // delete backup file
            File.Delete(COPYBACKUP);
            return true;
        }

        /// <summary>
        /// update import data
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="optionList">The optionlist<see cref="List{string}"/></param>
        /// <param name="recipeOnly">The recipeonly<see cref="bool"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool ImportData(string fileName, List<string> optionList, bool recipeOnly)
        {
            DataTable pkgImpTable = new DataTable();
            DataTable recipeImpTable = new DataTable();
            DataTable motorPosImpTable = new DataTable();
            DataTable motorSpeedImpTable = new DataTable();

            List<MotorPositionDto> motorPosOrgList = new List<MotorPositionDto>();
            List<MotorSpeedDto> motorSpeedOrgList = new List<MotorSpeedDto>();
            List<string> pkgList = new List<string>();

            var pkgColName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var recipeColName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;

            //Create backup database first
            if (!CopyFile(SOURCE_PKG_DATA, COPYBACKUP, true))
            {
                return false;
            }

            try
            {
                //Open Connection
                genericDatabase.OpenDatabase(SOURCE_PKG_DATA);

                //get data from import database
                //get data from destination database
                foreach (string option in optionList)
                {
                    if (option == PACKAGEINFO)
                    {
                        pkgImpTable = genericDatabase.GetAll(fileName, option);
                    }

                    else if (option == RECIPEMANAGEMENT)
                    {
                        recipeImpTable = genericDatabase.GetAll(fileName, option);
                    }

                    else if (option == MOTORPOSITION)
                    {
                        motorPosImpTable = genericDatabase.GetSome(fileName, option, pkgColName);
                        motorPosOrgList = new List<MotorPositionDto>(this.pkgmotorposservice.FindAll());
                    }

                    else if (option == MOTORSPEED)
                    {
                        motorSpeedImpTable = genericDatabase.GetSome(fileName, option, pkgColName);
                        motorSpeedOrgList = new List<MotorSpeedDto>(this.pkgmotorspeedservice.FindAll());
                    }
                }

                // Import
                // PackageInfo
                if (pkgImpTable != null)
                {
                    foreach (DataRow pkgImpRow in pkgImpTable.Rows)
                    {
                        string newPkgName = String.Format("{0}", pkgImpRow[pkgColName]);
                        var databasePackage = packageHandler.GetPackageWithPackageInfo(pkgColName, newPkgName);

                        if (databasePackage == null)
                        {
                            AddPackage(pkgColName, newPkgName);
                        }
                    }
                    Update(fileName, PACKAGEINFO, pkgImpTable, pkgColName);
                }

                // RecipeManagement
                if (recipeImpTable != null)
                {
                    pkgList = genericDatabase.FindSome(PACKAGEINFO, pkgColName);
                    foreach (DataRow recipeImpRow in recipeImpTable.Rows)
                    {
                        string newRecipeName = String.Format("{0}", recipeImpRow[recipeColName]);
                        string recipPkgName = String.Format("{0}", recipeImpRow[pkgColName]);

                        var databaseRecipe = recipeHandler.GetRecipe(recipeColName, newRecipeName);
                        if (databaseRecipe == null)
                        {
                            AddRecipe(recipeColName, newRecipeName, pkgColName, recipPkgName);
                        }
                        }
                    UpdateRecipe(fileName, recipeImpTable, recipeColName, pkgColName, pkgList);
                    }

                // MotorPosition
                if (motorPosImpTable != null)
                {
                    //Insert for new one
                    foreach (DataRow motorPosImpRow in motorPosImpTable.Rows)
                    {
                        string newPkgName = String.Format("{0}", motorPosImpRow[pkgColName]);
                        int i = motorPosOrgList.FindIndex(x => x.PackageName == newPkgName);

                        if (i < 0)
                        {
                            AddMotorPosition(pkgColName, newPkgName);
                        }
                    }

                    // Update for existing one
                    // Separate here because add function service and update query can't do togther.
                    // Query can't be processed
                    foreach (DataRow motorPosImpRow in motorPosImpTable.Rows)
                    {
                        DataTable motorPosUpdTable = genericDatabase.GetAll(fileName, MOTORPOSITION, pkgColName, motorPosImpRow[pkgColName]);
                        Update(fileName, MOTORPOSITION, motorPosUpdTable, pkgColName, "Position Name");
                    }
                }

                // MotorSpeed
                if (motorSpeedImpTable != null)
                {
                    //Insert for new one
                    foreach (DataRow motorSpeedImpRow in motorSpeedImpTable.Rows)
                    {
                        string newPkgName = String.Format("{0}", motorSpeedImpRow[pkgColName]);
                        int i = motorSpeedOrgList.FindIndex(x => x.PackageName == newPkgName);

                        if (i < 0)
                        {
                            AddMotorSpeed(pkgColName, newPkgName);
                        }
                    }

                    // Update for existing one
                    // Separate here because add function service and update query can't do togther.
                    // Query can't be processed
                    foreach (DataRow motorSpeedImpRow in motorSpeedImpTable.Rows)
                    {
                        DataTable motorSpeedUpdTable = genericDatabase.GetAll(fileName, MOTORSPEED, pkgColName, motorSpeedImpRow[pkgColName]);
                        Update(fileName, MOTORSPEED, motorSpeedUpdTable, pkgColName, "Motor Name");
                    }
                }

                //Close Connection
                genericDatabase.CloseDatabase();
            }
            catch (Exception ex)
            {
                MessageBoxView msgBox = new MessageBoxView(ex.Message);
                msgBox.ShowDialog();

                //Close Connection
                genericDatabase.CloseDatabase();

                //put back the original
                CopyFile(COPYBACKUP, SOURCE_PKG_DATA, true);
                return false;
            }

            return true;
        }
        /// <summary>
        /// ExportFormattedData
        /// </summary>
        /// <param name="recipename"></param>
        /// <param name="Filepath"></param>
        /// <returns></returns>
        public bool ExportFormattedData(string recipename, string filepath,bool bVisionOption = false)
        {
            string filename = String.Format("{0}\\{1}.ini", filepath, recipename);
            IniFile recipeIni = new IniFile(filename);
            string packagename = GetPackageName(recipename);

            WriteRecipeInfo(recipeIni, recipename);
            WritePackageInfo(recipeIni, packagename);
            WriteMotorPosition(recipeIni, packagename);

            if (bVisionOption)
            {
                WriteGPFormattedDataToFile(filename);
            }

            string destinafile = filename.Replace(".ini",".rcp");

            File.Copy(filename, destinafile,true);
            File.Delete(filename);
            return true;
        }
        /// <summary>
        /// GetGPFormattedFile
        /// </summary>
        /// <param name="recipename"></param>
        /// <param name="gpFileName"></param>
        /// <returns></returns>
        public bool GetGPFormattedFile(string recipename)
        {
            string filename = recipename.Replace(".rcp", "_GP.ini"); ;
            string gpFileName = recipename.Replace(".rcp", "_GP.rcp");
            File.Copy(recipename, filename, true);

            IniFile inifile = new IniFile(filename);

            inifile.DeletePrivateProfileSection(IniConstData.RECIPE_INFO_SECTION_NAME);
            inifile.DeletePrivateProfileSection(IniConstData.PKG_INFO_SECTION_NAME);
            inifile.DeletePrivateProfileSection(IniConstData.MOTOR_POS_SECTION_NAME);

            File.Copy(filename, gpFileName, true);
            File.Delete(filename);
            return true;
        }
        /// <summary>
        /// ImportFormattedData
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="Filepath"></param>
        /// <returns></returns>
        public bool ImportFormattedData(string filename , bool bLoadDeviceInfoOnly = true)
        {
            string recipename = Path.GetFileNameWithoutExtension(filename);

            string destinafile = filename.Replace(".rcp", ".ini");
            File.Copy(filename, destinafile,true);

            IniFile dataini = new IniFile(destinafile);

            // read recipe name
            var recipeDict = ReadSectionFromFile(dataini, "Recipe Info");
            var pkgDict = ReadSectionFromFile(dataini, "Package Info");
            var posDict = ReadSectionFromFile(dataini, "Motor Pos");

            string packagename = "";
            if (pkgDict != null)
            {
                object value;
                bool hasValue = pkgDict.TryGetValue("Package Name", out value);
                 if (hasValue)
                 {
                     packagename = value.ToString();
                 }
            }

            if (!String.IsNullOrEmpty(packagename) && (pkgDict != null))
            {
                //import Package 
                UpdatePackageToDatabase(packagename, pkgDict);
            }
           // if (!bLoadDeviceInfoOnly)// need to put back
            {
                //import Motor position
                if (!String.IsNullOrEmpty(packagename) && (posDict!= null))
                {

                    UpdateMotorPosition(packagename, posDict);
                }
            }

            // import Recipe Data
            if (recipeDict != null)
            {
                UpdateRecipeToDatabase(recipename, recipeDict);
            }
            File.Delete(destinafile);

            return true;
        }

         #endregion Public Methods

        #region private Methods

        /// <summary>
        /// AddRecipe
        /// Function to Copy First Line an Reference and Rename Recipe Name
        /// </summary>
        /// <param name="recipeColName"></param>
        /// <param name="newRecipeName"></param>
        private void AddRecipe(string recipeColName, string newRecipeName, string pkgColName, string pkgName)
        {
            if (String.IsNullOrEmpty(newRecipeName))
            {
                return;
            }

            var packagename = packageHandler.GetPackageWithPackageInfo(pkgColName, pkgName);
            if (packagename != null)
            {
                //Recipe Table can be empty. Create as default record
                RecipeData recipeData = new RecipeData();
                recipeData.RecipeName = newRecipeName;
                recipeData.PackageName = pkgName;

                foreach (PropertyInfo propertyInfo in recipeData.GetType().GetProperties())
                {
                    object value = propertyInfo.GetValue(recipeData, null);
                    if (value == null)
                    {
                        propertyInfo.SetValue(recipeData, "0", null);
                    }
                }
                recipeHandler.AddRecipe(recipeData);
            }
        }

        /// <summary>
        /// UpdateRecipe
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="newRecipeName"></param>
        /// <param name="pkgName"></param>
        private void UpdateRecipe(string fileName, DataTable recipeImpTable, string recipeColName, string pkgColName, List<string> pkgList)
        {
            foreach (DataRow recipeImpRow in recipeImpTable.Rows)
            {
                string newRecipeName = String.Format("{0}", recipeImpRow[recipeColName]);
                string recipPkgName = String.Format("{0}", recipeImpRow[pkgColName]);

                if (!pkgList.Contains(recipPkgName))
            {
                    continue;
            }

                bool bOverwrite = genericDatabase.FindData(RECIPEMANAGEMENT, recipeColName, newRecipeName, pkgColName, recipPkgName);
                if (!bOverwrite)
            {
                //For existing recipe name with new package name, but package name is inside the package table
                    string msg = String.Format("Do you want to overwrite Recipe-{0} with new Package Name {1}?", newRecipeName, recipPkgName);
                ConfirmMessageBoxView confirmmessagebox = new ConfirmMessageBoxView(msg);
                confirmmessagebox.ShowDialog();
                if (confirmmessagebox.DialogResult == true)
                {
                    bOverwrite = true;
                }
            }
            if (bOverwrite)
            {
                    DataTable recipeUpdTable = genericDatabase.GetAll(fileName, RECIPEMANAGEMENT, recipeColName, recipeImpRow[recipeColName]);
                Update(fileName, RECIPEMANAGEMENT, recipeUpdTable, recipeColName);
            }
        }
        }

        /// <summary>
        /// AddPackage
        /// Function to Copy Default Data and Rename Package Name
        /// </summary>
        /// <param name="pkgColName"></param>
        /// <param name="newPkgName"></param>
        private void AddPackage(string pkgColName, string newPkgName)
        {
            if (String.IsNullOrEmpty(newPkgName))
            {
                return;
            }

            PackageData pkgData = new PackageData();
            pkgData = (PackageData)packageHandler.GetPackageWithPackageInfo(pkgColName, "Default");
            pkgData.PackageInfo.PackageName = newPkgName;
            foreach (PropertyInfo propertyInfo in pkgData.PackageInfo.GetType().GetProperties())
            {
                object value = propertyInfo.GetValue(pkgData.PackageInfo, null);
                if (value == null)
                {
                    propertyInfo.SetValue(pkgData.PackageInfo, "0", null);
                }
            }
            packageHandler.AddPackage(pkgData);
        }

        /// <summary>
        /// AddMotorPosition
        /// Function to Copy Default Data and Rename Package Name
        /// </summary>
        /// <param name="pkgColName"></param>
        /// <param name="newPkgName"></param>
        private void AddMotorPosition(string pkgColName, string newPkgName)
        {
            if (String.IsNullOrEmpty(newPkgName))
            {
                return;
            }

            IList<MotorPositionDto> motorPosDtoList = pkgmotorposservice.FindSome(pkgColName, "Default");
            foreach (MotorPositionDto motorPosDto in motorPosDtoList)
            {
                motorPosDto.PackageName = newPkgName;
                foreach (PropertyInfo propertyInfo in motorPosDto.GetType().GetProperties())
                {
                    object value = propertyInfo.GetValue(motorPosDto, null);
                    if (value == null)
                    {
                        propertyInfo.SetValue(motorPosDto, "0", null);
                    }
                }
                pkgmotorposservice.AddItem(motorPosDto);
            }
        }

        /// <summary>
        /// AddMotorSpeed
        /// Function to Copy Default Data and Rename Package Name
        /// </summary>
        /// <param name="pkgColName"></param>
        /// <param name="newPkgName"></param>
        private void AddMotorSpeed(string pkgColName, string newPkgName)
        {
            if (String.IsNullOrEmpty(newPkgName))
            {
                return;
            }

            IList<MotorSpeedDto> motorSpeedDtoList = pkgmotorspeedservice.FindSome(pkgColName, "Default");
            foreach (MotorSpeedDto motorSpeedDto in motorSpeedDtoList)
            {
                motorSpeedDto.PackageName = newPkgName;
                pkgmotorspeedservice.AddItem(motorSpeedDto);
            }
        }
        /// <summary>
        /// Update
        /// Function to update individual row columns
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="mtrTable"></param>
        /// <param name="pkgColName"></param>
        /// <param name="bprimaryTable"></param>
        private void Update(string fileName, string tableName, DataTable impTable, string primaryKey, string secondKey = "")
        {
            foreach (DataRow impRow in impTable.Rows)
            {
                string updateFileds = "";
                foreach (DataColumn impCol in impTable.Columns)
                {
                    string colValue = GetConvertValue(impRow[impCol.ColumnName]);
                    if (String.IsNullOrEmpty(colValue))
                    {
                        continue;
                    }
                    updateFileds = String.Format("[{0}] = '{1}'", impCol.ColumnName, colValue);

                    if (secondKey == "")
                        genericDatabase.Update(tableName, updateFileds, primaryKey, impRow[primaryKey]);
                    else
                        genericDatabase.Update(tableName, updateFileds, primaryKey, impRow[primaryKey], secondKey, impRow[secondKey]);
                }
            }
        }
        /// <summary>
        /// GetConvertValue
        /// Function to convert the value for "YESNO" DataType
        /// When select from database, show DataType as "System.Boolean"
        /// "True" / "False"
        /// Convert into "1" / "0"
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private string GetConvertValue(object value)
        {
            string dataType = String.Format("{0}", value.GetType());
            string colValue = String.Format("{0}", value);

            if (dataType == "System.Boolean")
            {
                colValue = colValue == "True" ? "1" : "0";
            }

            return colValue;
        }
        /// <summary>
        /// WriteGPDataToFile
        /// </summary>
        /// <param name="recipeIni"></param>
        /// <param name="recipename"></param>
        private void WriteGPFormattedDataToFile(string recipefilename)
        {
            string stringToPrint = "";
            string gpfilename = recipefilename.Replace(".ini", "_GP.rcp");
            if (!File.Exists(recipefilename))
            {
                return;
            }
            if (!File.Exists(gpfilename))
            {
                return;
            }
            using (FileStream stream = new FileStream(gpfilename, FileMode.Open))
            using (StreamReader reader = new StreamReader(stream))
            {
                stringToPrint = reader.ReadToEnd();
            }

            using (FileStream aFile = new FileStream(recipefilename, FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(aFile))
            {
                sw.Write(stringToPrint);
            }
        }
        /// <summary>
        /// WriteMotorPosition WritePackageInfo
        /// </summary>
        /// <param name="inifile"></param>
        /// <param name="packageName"></param>
        private void WriteMotorPosition(IniFile inifile, string packageName)
        {
            var posList = pkgmotorposservice.FindSome("Package Name", packageName);
            foreach (MotorPositionDto pos in posList)
            {
                inifile.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, pos.PositionName + " Calculated Value", pos.CalculatedValue.ToString());
                inifile.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, pos.PositionName + " Offset Value", pos.OffsetValue.ToString());
                inifile.IniWriteValue(IniConstData.MOTOR_POS_SECTION_NAME, pos.PositionName + " Speed Cut Off Value", pos.SpeedCutOffValue.ToString());
            }
        }
        /// <summary>
        /// WriteRecipeInfo for formatted recipe
        /// </summary>
        /// <param name="inifile"></param>
        /// <param name="recipeName"></param>
        private void WriteRecipeInfo(IniFile inifile, string recipeName)
        {
            if (String.IsNullOrEmpty(recipeName))
            {
                return;
            }

            var recipeColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
            var recipe = (RecipeData)recipeHandler.GetRecipe(recipeColumnName, recipeName);

            foreach (var PI in typeof(RecipeData).GetProperties())
            {
                var columnAtt = (ColumnAttribute)Attribute.GetCustomAttribute(PI, typeof(ColumnAttribute));
                var value = PI.GetValue(recipe, null);
                if (columnAtt != null)
                {
                    if (value == null)
                    {
                        var name = PI.PropertyType.FullName;
                        if (name == "System.String")
                        {
                            value = "No";
                        }
                        else
                        {
                            value = 0;
                        }
                    }
                    inifile.IniWriteValue(IniConstData.RECIPE_INFO_SECTION_NAME, columnAtt.Name, value.ToString());
                }
            }

        }

        /// <summary>
        /// WritePackageInfo for formatted recipe
        /// </summary>
        private void WritePackageInfo(IniFile inifile, string packageName)
        {
            if (String.IsNullOrEmpty(packageName))
            {
                return;
            }

            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var package = (PackageData)packageHandler.GetPackageWithPackageInfo(packageColumnName, packageName);
            var packgeInfo = package.PackageInfo;
            var props = packgeInfo.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            var columnProps = props.Where(x => ((ColumnAttribute)Attribute.GetCustomAttribute(x, typeof(ColumnAttribute))) != null);
            foreach (var columnProp in columnProps)
            {
                var colAtt = (ColumnAttribute)Attribute.GetCustomAttribute(columnProp, typeof(ColumnAttribute));
                string colVal = "";
                var colValObj = columnProp.GetValue(packgeInfo, null);
                if (colValObj != null)
                    colVal = colValObj.ToString();

                inifile.IniWriteValue(IniConstData.PKG_INFO_SECTION_NAME, colAtt.Name, colVal);
            }

        }
        /// <summary>
        /// GetPackageName
        /// </summary>
        /// <param name="recipename"></param>
        /// <returns></returns>
        private string GetPackageName(string recipename)
        {
            var recipeColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
            var recipe = (RecipeData)recipeHandler.GetRecipe(recipeColumnName, recipename);
            if (recipe == null)
            {
                return "";
            }
            return recipe.PackageName;
        }
        /// <summary>
        /// ReadSectionFromFile
        /// </summary>
        /// <param name="inifile"></param>
        /// <param name="sectionname"></param>
        /// <returns></returns>
        private Dictionary<string, object> ReadSectionFromFile(IniFile inifile,string sectionname)
        {
            Dictionary<string, object> datadict = new Dictionary<string, object>();
            // Reading data from recipe.ini
            string[] split;
            string[] strDataArray = inifile.ReadSection(sectionname);
            if (strDataArray.Length > 0)
            {
                for (int m = 0; m < strDataArray.Length; m++)
                {
                    List<string> strList = new List<string>();

                    bool bKeyValue = IsKeyValuePair(strDataArray[m]);
                    if (bKeyValue)
                    {
                        // valid (key = value) pair
                        split = strDataArray[m].Split('=');
                        datadict.Add(split[0], split[1]);
                    }
                }
            }
            return datadict;
        }
        /// <summary>
        /// UpdateDatbase
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        /// <param name="dictdata"></param>
        /// <param name="primaryKey"></param>
        /// <param name="primaryKeyvalue"></param>
        /// <param name="secondKey"></param>
        /// <param name="secondKeyvalue"></param>
        private void UpdateDatabase(string tableName, Dictionary<string,object> dictdata, string primaryKey,string primaryKeyvalue, string secondKey = "",string secondKeyvalue = "",bool bopendatabase = true)
        {
            //Open Connection
            if (bopendatabase)
            {
                genericDatabase.OpenDatabase(SOURCE_PKG_DATA);
                UpdateDatabaseOnly(tableName, dictdata, primaryKey, primaryKeyvalue, secondKey, secondKeyvalue);
                genericDatabase.CloseDatabase();
            }
            else
            {
                UpdateDatabaseOnly(tableName, dictdata, primaryKey, primaryKeyvalue, secondKey, secondKeyvalue);
            }
        }
        /// <summary>
        /// UpdateDatabaseOnly
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="dictdata"></param>
        /// <param name="primaryKey"></param>
        /// <param name="primaryKeyvalue"></param>
        /// <param name="secondKey"></param>
        /// <param name="secondKeyvalue"></param>
        private void UpdateDatabaseOnly(string tableName, Dictionary<string, object> dictdata, string primaryKey, string primaryKeyvalue, string secondKey = "", string secondKeyvalue = "")
        {
            foreach (var data in dictdata)
            {
                string colname = data.Key;
                object colvalue = data.Value;
                string updateFileds = String.Format("[{0}] = '{1}'", colname, colvalue);
                if (String.IsNullOrEmpty(secondKey))
                    genericDatabase.Update(tableName, updateFileds, primaryKey, primaryKeyvalue);
                else
                    genericDatabase.Update(tableName, updateFileds, primaryKey, secondKey, secondKey, secondKeyvalue);
            }
        }
        /// <summary>
        /// UpdateMotorPosition
        /// </summary>
        /// <param name="packagename"></param>
        /// <param name="dicdData"></param>
        private void UpdateMotorPosition(string packagename, Dictionary<string, object> dicdData)
        {
            Dictionary<string, Dictionary<string, object>> datadictory = new Dictionary<string, Dictionary<string, object>>();
            Dictionary<string, object> posfield = new Dictionary<string, object>();
            string preposdata = "";
            string posname = "";
            bool bfirsttime = true;
            string CalculatedValue = "Calculated Value";
            string offsetname = "Offset Value";
            string SpeedCutOffValue = "Speed Cut Off Value";
            foreach (var data in dicdData)
            {
                string posdatakey = data.Key;
                object posvalue = data.Value;
                

                if (posdatakey.Contains(CalculatedValue))
                {
                    posname = posdatakey.Replace(CalculatedValue, "");
                }
                else if (posdatakey.Contains(offsetname))
                {
                    posname = posdatakey.Replace(offsetname, "");
                }
                else
                {
                    posname = posdatakey.Replace(SpeedCutOffValue, "");
                }
                if (bfirsttime)
                {
                    bfirsttime = false;
                    preposdata = posname;
                }
                if (posname != preposdata)
                {
                    datadictory.Add(preposdata, posfield);
                    preposdata = posname;
                    posfield = new Dictionary<string, object>();
                }
                string fieldname = SpeedCutOffValue;
                if (posdatakey.Contains(CalculatedValue))
                {
                    fieldname = CalculatedValue;
                }
                else if (posdatakey.Contains(offsetname))
                {
                    fieldname = offsetname;
                }
                posfield.Add(fieldname, posvalue);
            }
            datadictory.Add(preposdata, posfield);// for last one
            genericDatabase.OpenDatabase(SOURCE_PKG_DATA);
            foreach (var data in datadictory)
            {
                MotorPositionDto mtrdata = new MotorPositionDto();
                mtrdata.PackageName = packagename;
                mtrdata.PositionName = data.Key.ToString();
                object datavalue;
                bool hasValue = data.Value.TryGetValue(CalculatedValue, out datavalue);
                if (hasValue)
                {
                    if(!String.IsNullOrEmpty(datavalue.ToString()))
                    {
                        mtrdata.CalculatedValue = Convert.ToDouble(datavalue);
                    }
                }
                hasValue = data.Value.TryGetValue(offsetname, out datavalue);
                if (hasValue)
                {
                    if (!String.IsNullOrEmpty(datavalue.ToString()))
                    {
                        mtrdata.OffsetValue = Convert.ToDouble(datavalue);
                    }
                }
                hasValue = data.Value.TryGetValue(SpeedCutOffValue, out datavalue);
                if (hasValue)
                {
                    if (!String.IsNullOrEmpty(datavalue.ToString()))
                    {
                        mtrdata.SpeedCutOffValue = Convert.ToDouble(datavalue);
                    }
                }
                this.pkgmotorposservice.UpdateItem(mtrdata, "Position Name", "PositionName");
              //  UpdateDatabase("MotorPosition", data.Value, "Package Name", packagename, "Position Name", data.Key, false);
            }
            genericDatabase.CloseDatabase();

        }
        /// <summary>
        /// UpdateRecipeToDatabase
        /// </summary>
        /// <param name="recipeName"></param>
        /// <param name="recipedatalist"></param>
        private void UpdateRecipeToDatabase(string recipeName,Dictionary<string,Object> recipedatalist)
        {
            string recipeColumnName = "";
            var temprecipe = GetRecipeFromDatabase(recipeName);
            recipeHandler.LoadRecipe(recipeName);// Remark:if Need to load recipe only, call this function
            // update recipe data
            foreach (PropertyInfo property in temprecipe.GetType().GetProperties())
            {
                object value = property.GetValue(temprecipe, null);
                try
                {
                    recipeColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty(property.Name), typeof(ColumnAttribute))).Name;
                }
                catch
                {
                    continue;// no field name in table
                }
                object valuedata;
                bool hasValue = recipedatalist.TryGetValue(recipeColumnName, out valuedata);
                if (hasValue)
                {
                    if (!String.IsNullOrEmpty((string)valuedata))
                    {
                        object tempvalue = ConvertCorrectValueType(property.PropertyType, valuedata);
                        property.SetValue(temprecipe, tempvalue, null);
                    }
                }
            }
            recipeHandler.UpdateRecipe(temprecipe);
        }
        /// <summary>
        /// UpdatePackageToDatabase
        /// </summary>
        /// <param name="packageName"></param>
        /// <param name="packagedatalist"></param>
        private void UpdatePackageToDatabase(string packagename, Dictionary<string, Object> packagedatalist)
        {
            string packageColumnName = "";
             var temppkgdata = GetPackageFromDatabase(packagename);
            // update package data
            foreach (PropertyInfo property in temppkgdata.PackageInfo.GetType().GetProperties())
            {
                object value = property.GetValue(temppkgdata.PackageInfo, null);
                try
                {
                    packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty(property.Name), typeof(ColumnAttribute))).Name;
                }
                catch
                {
                    continue;// no field name in table
                }
                object valuedata;
                bool hasValue = packagedatalist.TryGetValue(packageColumnName, out valuedata);
                if (hasValue)
                {
                    if (!String.IsNullOrEmpty((string)valuedata))
                    {
                        object tempvalue = ConvertCorrectValueType(property.PropertyType, valuedata);
                        property.SetValue(temppkgdata.PackageInfo, tempvalue, null);
                    }
                }
            }
            packageHandler.UpdatePackage(temppkgdata);
        }
        /// <summary>
        /// ConvertCorrectValueType
        /// </summary>
        /// <returns></returns>
        private object ConvertCorrectValueType(Type t, object updatevalue)
        {
            var fullname = t.FullName;
            object retvalue;
            if (t.Equals(typeof(System.Int32)))
            {
                retvalue = Convert.ToInt32(updatevalue);
            }
            else if (t.Equals(typeof(System.Int16)))
            {
                retvalue = Convert.ToInt16(updatevalue);
            }
            else if (t.Equals(typeof(System.Double)))
            {
                retvalue = Convert.ToDouble(updatevalue);
            }
            else if (t.Equals(typeof(System.Byte)))
            {
                retvalue = Convert.ToByte(updatevalue);
            }
            else if (t.Equals(typeof(System.Int64)))
            {
                retvalue = Convert.ToInt64(updatevalue);
            }
            else if (t.Equals(typeof(System.Decimal)))
            {
                retvalue = Convert.ToDecimal(updatevalue);
            }
            else if (t.Equals(typeof(System.Boolean)))
            {
                retvalue = Convert.ToBoolean(updatevalue);
            }
            else
            {
                retvalue = Convert.ToString(updatevalue);
            }
            return retvalue;
        }
        /// <summary>
        /// GetPackageFromDatabase
        /// </summary>
        /// <param name="packagename"></param>
        /// <returns></returns>
        private PackageData GetPackageFromDatabase(string packagename)
        {
            PackageData temppkgdata = new PackageData();
            var packageColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo).GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var package = (PackageData)packageHandler.GetPackageWithPackageInfo(packageColumnName, packagename);
            var ColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(PackageInfo)
                                            .GetProperty("PackageName"), typeof(ColumnAttribute))).Name;
            var somePackages = packageHandler.GetSomePackage(ColumnName, "Default");
            if (package == null)
            {
                foreach (var item in somePackages)
                {
                    temppkgdata = (PackageData)item;
                    //Note:check for null data and fill in default value and add into database
                    foreach (PropertyInfo property in temppkgdata.GetType().GetProperties())
                    {
                        object value = property.GetValue(temppkgdata, null);
                        if (value == null)
                        {
                            string valuedata = "0";
                            object tempvalue = ConvertCorrectValueType(property.PropertyType, valuedata);
                            property.SetValue(temppkgdata, tempvalue, null);
                        }
                    }
                    temppkgdata.PackageInfo.PackageName = packagename;
                    packageHandler.AddPackage(temppkgdata);
                    break;
                }
            }
            else
            {
                temppkgdata = package.DeepCopy();
            }
            return temppkgdata;
        }
        /// <summary>
        /// GetRecipeFromDatabase
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        private RecipeData GetRecipeFromDatabase(string recipeName)
        {
            RecipeData temprecipe = new RecipeData();
            var recipeColumnName = ((ColumnAttribute)Attribute.GetCustomAttribute(typeof(RecipeData).GetProperty("RecipeName"), typeof(ColumnAttribute))).Name;
            var recipe = (RecipeData)recipeHandler.GetRecipe(recipeColumnName, recipeName);
            if (recipe == null)// add default recipedata
            {
                foreach (PropertyInfo property in temprecipe.GetType().GetProperties())
                {
                    object value = property.GetValue(temprecipe, null);
                    if (value == null)
                    {
                        string valuedata = "0";
                        object tempvalue = ConvertCorrectValueType(property.PropertyType, valuedata);
                        property.SetValue(temprecipe, tempvalue, null);
                    }
                }
                temprecipe.RecipeName = recipeName;
                recipeHandler.AddRecipe(temprecipe);
                //recipeHandler.LoadRecipe(recipeName);
            }
            else// copy existing recipe data
            {
                temprecipe = recipe.DeepCopy();
            }
            return temprecipe;
        }
        /// <summary>
        /// IsKeyValuePair
        /// </summary>
        /// <param name="strLine"></param>
        /// <returns></returns>
        private bool IsKeyValuePair(string strLine)
        {
            Regex regex = new Regex("^([^/\\=;\r\n]+)=([^;\r\n]*)");
            bool bKeyValue = regex.IsMatch(strLine);

            return bKeyValue;
        }
        #endregion private Methods

        public enum OPTION_TYPE
        {
            ALL_DATA,
            DEVICE_DATA,
            DEVICE_POSITION_DATA
        }
    }
}

#region Unused Code

///// <summary>
/////     The _service.
///// </summary>
//private readonly IMachineDataService<PackageInfoDto> service;

//private Tuple<string, string> m_sLoadedRecPkgName;

///// <summary>
///// The OnRecipeLoaded
///// </summary>
///// <param name="recipePkgName">The recipePkgName<see cref="Tuple{string, string}"/></param>
//private void OnRecipeLoaded(Tuple<string, string> recipePkgName)
//{
//    m_sLoadedRecPkgName = recipePkgName;
//}

///// <summary>
///// update import data
///// </summary>
///// <param name="filename"></param>
///// <param name="optionlist">The optionlist<see cref="List{string}"/></param>
///// <param name="recipeonly">The recipeonly<see cref="bool"/></param>
///// <returns>The <see cref="bool"/></returns>
//public bool ImportData(string filename, List<string> optionlist, bool recipeonly)
//{
//    bool IsDeviceInfo = false;
//    bool IsMotorPosition = false;
//    bool IsMotorSpeed = false;
//    string importrecipename = Path.GetFileNameWithoutExtension(filename);
//    int ret = 0;
//    List<string> recipeName = new List<string>();

//    File.Copy(SOURCE_PKG_DATA, COPYBACKUP, true);
//    //// copy inport data to mitpkg.mdb
//    File.Copy(filename, SOURCE_PKG_DATA, true);

//    //check import recipe name to avoid overwriting loaded recipe data
//    recipeName = recipeservice.FindColumn("Recipe Name").Cast<string>().ToList();
//    if (recipeName.Contains(m_sLoadedRecPkgName.Item1) && RunTimeData.IsLotOpened())
//    {
//        MessageBoxView msgBox = new MessageBoxView(string.Format("Import file includes [{0}] package. Can not modify current loaded package!", m_sLoadedRecPkgName.Item2));
//        msgBox.ShowDialog();

//        // copy backup data to mitpkg.mdb
//        File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//        return false;
//    }

//    IList<PackageInfoDto> pkginfoList = new List<PackageInfoDto>();
//    IList<RecipeManagementDto> recipeList = new List<RecipeManagementDto>();
//    IList<MotorPositionDto> motorposList = new List<MotorPositionDto>();
//    IList<MotorSpeedDto> motorspeedList = new List<MotorSpeedDto>();

//    foreach (string opt in optionlist)
//    {
//        if (opt == MOTORSPEED)
//        {
//            IsMotorSpeed = true;
//        }
//        else if (opt == MOTORPOSITION)
//        {
//            IsMotorPosition = true;
//        }
//        else if ((opt == PACKAGEINFO) || (opt == RECIPEMANAGEMENT))
//        {
//            IsDeviceInfo = true;
//        }
//    }
//    if (IsDeviceInfo)
//    {
//        pkginfoList = service.FindAll();
//        recipeList = this.recipeservice.FindAll();//Jannex

//    }
//    if (IsMotorPosition)
//    {
//        motorposList = this.pkgmotorposservice.FindAll();
//    }
//    if (IsMotorSpeed)
//    {
//        motorspeedList = this.pkgmotorspeedservice.FindAll();
//    }

//    // copy backup data to mitpkg.mdb
//    File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);

//    // package add or update
//    var orgpkginfo = this.service.FindAll();
//    List<PackageInfoDto> orgpkginfolist = new List<PackageInfoDto>();
//    orgpkginfo.ToList().ForEach(orgpkginfolist.Add);
//    bool isAddPkg = false;
//    foreach (PackageInfoDto pkginfo in pkginfoList)
//    {
//        int i = orgpkginfolist.FindIndex(x => x.PackageName == pkginfo.PackageName);
//        if (i < 0)
//        {
//            ret = this.service.AddItem(pkginfo);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//            isAddPkg = true;
//        }
//        else
//        {
//            ret = this.service.Update(pkginfo);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//            //update running package
//            this.eventAggregator.GetEvent<PackageParameterUpdateEvent>().Publish(pkginfo);
//        }
//    }
//    if (isAddPkg)
//    {
//        //update packageMgmt pkgName list
//        eventAggregator.GetEvent<PackageCollectionUpdateEvent>().Publish("");
//    }
//    // recipe add or update
//    var orgrecipe = this.recipeservice.FindAll();
//    List<RecipeManagementDto> orgrecipelist = new List<RecipeManagementDto>();
//    orgrecipe.ToList().ForEach(orgrecipelist.Add);
//    foreach (RecipeManagementDto recipe in recipeList)
//    {
//        if (recipeonly)
//        {
//            if (importrecipename != recipe.RecipeName)
//            {
//                continue;
//            }
//        }
//        int i = orgrecipelist.FindIndex(x => x.RecipeName == recipe.RecipeName);
//        if (i < 0)
//        {
//            ret = this.recipeservice.AddItem(recipe);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//            this.eventAggregator.GetEvent<SecsGemRecipeRequestEvent>().Publish(new Tuple<string, RecipeStatus>(recipe.RecipeName, RecipeStatus.Add));

//        }
//        else
//        {
//            ret = this.recipeservice.Update(recipe);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//        }
//    }
//    // motor position add or uppdate
//    var orgmotorpos = this.pkgmotorposservice.FindAll();
//    List<MotorPositionDto> orgmotorposlist = new List<MotorPositionDto>();
//    orgmotorpos.ToList().ForEach(orgmotorposlist.Add);
//    foreach (MotorPositionDto mtrpos in motorposList)
//    {
//        int i = orgmotorposlist.FindIndex(x => x.PackageName == mtrpos.PackageName);
//        if (i < 0)
//        {
//            ret = this.pkgmotorposservice.AddItem(mtrpos);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//        }
//        else
//        {
//            ret = this.pkgmotorposservice.UpdateItem(mtrpos, "Position Name", "PositionName");
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//        }
//    }

//    // motor speed add or uppdate
//    var orgmotorspeed = this.pkgmotorspeedservice.FindAll();
//    List<MotorSpeedDto> orgmotorspeedlist = new List<MotorSpeedDto>();
//    orgmotorspeed.ToList().ForEach(orgmotorspeedlist.Add);
//    foreach (MotorSpeedDto mtrspeed in motorspeedList)
//    {
//        int i = orgmotorspeedlist.FindIndex(x => x.PackageName == mtrspeed.PackageName);
//        if (i < 0)
//        {
//            ret = this.pkgmotorspeedservice.AddItem(mtrspeed);
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//        }
//        else
//        {
//            ret = this.pkgmotorspeedservice.UpdateItem(mtrspeed, "Motor Name", "MotorName");
//            if (ret == 0)
//            {
//                File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
//                return false;
//            }
//        }
//    }
//    this.eventAggregator.GetEvent<RecipePageUpdateEvent>().Publish(new Tuple<string, RecipeStatus>(importrecipename, RecipeStatus.Import));

//    return true;
//}

#endregion Unused Code