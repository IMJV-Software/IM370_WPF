// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ExportImportData.cs" company="MIT">
//
// </copyright>
// <summary>
//   The zip file.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.ExportImportData
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Runtime.InteropServices;
    using ADOX;
    using ADODB;
    using System.Data;
    using System.Data.OleDb;
    using System.Data.SqlClient;
    using System.IO;
    using MitLib.Infrastructure.Data;

    public class ExportImportData
    {
        #region Private Field
        private const string SOURCE_PKG_DATA = @"D:\Machine\Database\MitPkg.mdb";
        private const string COPYBACKUP = @"D:\Machine\Database\MitPkg_Backup.mdb";
        private const string RECIPEMANAGEMENT = "RecipeManagement";
        private const string PACKAGEINFO = "PackageInfo";
        private const string MOTORPOSITION = "MotorPosition";
        private const string MOTORSPEED = "MotorSpeed";
        #endregion

        #region Constructor
        /// <summary>
        /// Export Import Data
        /// </summary>
        /// <param name="INIPath"></param>
        public ExportImportData()
        {
        }
        #endregion

        #region public Database Methods
        /// <summary>
        /// Export package data command
        /// </summary>
        public bool ExportData(string filename, List<string> optionlist, List<string>  packagelist)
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

            File.Copy(SOURCE_PKG_DATA, COPYBACKUP, true);

            if (!UpdateExportFileData(packagelist, optionlist))
            {
                return false;
            }

            string des = filename;

            CreateAccessFile(filename);

            insertTables(SOURCE_PKG_DATA, des, optionlist);

            // copy back origin file
            File.Copy(COPYBACKUP, SOURCE_PKG_DATA, true);
            // delete backup file
            File.Delete(COPYBACKUP);
            
        }

        #endregion

        #region private Database Methods
        /// <summary>
        /// Update Export file data
        /// </summary>
        /// <param name="packagelist"></param>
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
                var plist = service.FindAll();
                foreach (PackageInfoDto pkg in plist)
                {
                    bool bfound = false;
                    foreach (string packagename in packagelist)
                    {
                        if (pkg.PackageName == packagename)
                        {
                            bfound = true;
                        }
                    }
                    if (!bfound)
                    {
                        this.service.Delete("Package Name", pkg.PackageName);
                    }
                }
                var rlist = this.recipeservice.FindAll();
                foreach (RecipeManagementDto recip in rlist)
                {
                    bool bfound = false;
                    foreach (string packagename in packagelist)
                    {
                        if (recip.PackageName == packagename)
                        {
                            bfound = true;
                        }
                    }
                    if (!bfound)
                    {
                        this.recipeservice.Delete("Package Name", recip.PackageName);
                    }
                }
            }
            if (IsMotorPosition)
            {
                var mplist = this.pkgmotorposservice.FindAll();
                if (mplist.Count <= 0)
                {
                    return;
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
                    return;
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
        }
        // create database file
        private void CreateAccessFile(string filename)
        {
            ADOX.Catalog cat = new ADOX.Catalog();
            string str = "provider=Microsoft.Jet.OleDb.4.0;Data Source=" + filename;
            cat.Create(str);
            cat = null;
        }


        /// <summary>
        ///  Open database
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private Catalog OpenDatabase(string filename)
        {
            string _ConnectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0;" + @"data source={0}", filename);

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
        ///  Create in new table
        /// </summary>
        /// <param name="cat"></param>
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

        private void insertTables(string path_from, string path_to, List<string> _tables)
        {
            string conString = ("Provider=Microsoft.JET.OLEDB.4.0;data source="
                                            + path_to + ";Persist Security Info=False;");
            OleDbConnection dbconn = new OleDbConnection(conString);
            dbconn.Open();
            OleDbCommand dbcommand = new OleDbCommand();

            _tables.ForEach(delegate(String name)
            {
                string selQuery = "SELECT f.* INTO " + name + " FROM " + name
                                                       + " AS f IN '" + path_from + "';";

                dbcommand.CommandText = selQuery;
                dbcommand.CommandType = CommandType.Text;
                dbcommand.Connection = dbconn;
                int result = dbcommand.ExecuteNonQuery();
            });

            dbconn.Close();
        }
        #endregion
    }
}
