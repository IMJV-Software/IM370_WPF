// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GenericDatabase.cs" company="MIT">
//
// </copyright>
// <summary>
//   The GenericDatabase Service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Utilities
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.Data.OleDb;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System;
    using System.Text;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Utility.IniFiles;
    using System.Data;
    using System.ComponentModel.Composition;
    using Microsoft.Practices.Prism.Events;

    /// <summary>
    /// The GenericDatabase Database.
    /// </summary>
    //[Export(typeof(GenericDatabase<GenericDatabase>))]
    public class GenericDatabase
    {
        #region Fields

        /// <summary>
        /// the connection
        /// </summary>
        OleDbConnection connection = new OleDbConnection();

        /// <summary>
        /// the command
        /// </summary>
        OleDbCommand command = new OleDbCommand();

        /// <summary>
        /// dataReader
        /// </summary>
        OleDbDataReader dataReader;

        /// <summary>
        /// the connectionStringProvider
        /// </summary>
        private string connectionStringProvider = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source= ";

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDatabase"/> class
        /// </summary>
        public GenericDatabase()
        {
            //
        }

        #endregion Constructors and Destructors

        #region Public Methods

        /// <summary>
        /// OpenDatabase
        /// </summary>
        /// <param name="strfilepath"></param>
        public void OpenDatabase(string filePath)
        {
            string connectionString = String.Format("{0} {1}", connectionStringProvider, filePath);
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            connection.ConnectionString = connectionString;
            connection.Open();
        }

        /// <summary>
        /// Function to get all the info
        /// Except PrimaryKey != "Default"
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <returns></returns>
        public DataTable GetAll(string filePath, string tableName)
        {
            DataTable schemaTable = new DataTable();

            try
            {
                string cmdText = String.Format("SELECT DISTINCT * FROM [{0}] IN '{1}';", tableName, filePath);
                using (OleDbCommand cmd = new OleDbCommand(cmdText, connection))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(schemaTable);
                }

            }
            catch (Exception)
            {
                schemaTable = null;
            }

            return schemaTable;
        }

        /// <summary>
        /// Function to get all the info by primary key value
        /// eg; where [Package Name] = 'DryRun'
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="primaryValue"></param>
        /// <returns></returns>
        public DataTable GetAll(string filePath, string tableName, string primaryKey, object primaryValue)
        {
            DataTable schemaTable = new DataTable();
            try
            {
                string cmdText = String.Format("SELECT * FROM [{0}] IN '{1}' WHERE [{2}] = '{3}';", tableName, filePath, primaryKey, primaryValue);
                using (OleDbCommand cmd = new OleDbCommand(cmdText, connection))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(schemaTable);
                }
            }
            catch (Exception)
            {
                schemaTable = null;
            }
            return schemaTable;
        }

        /// <summary>
        /// Function to get all the info by primary key value
        /// eg; where [Package Name] = 'DryRun'
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="primaryValue"></param>
        /// <returns></returns>
        public DataTable FindAll(string tableName)
        {
            DataTable schemaTable = new DataTable();
            try
            {
                string cmdText = String.Format("SELECT * FROM [{0}];", tableName);
                using (OleDbCommand cmd = new OleDbCommand(cmdText, connection))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(schemaTable);
                }
            }
            catch (Exception)
            {
                schemaTable = null;
            }

            return schemaTable;
        }

        /// <summary>
        /// Function to get first record
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <returns></returns>
        public List<string> FindSome(string tableName, string primaryKey)
        {
            List<string> dataList = new List<string>();
            try
            {
                string readerValue = "";
                string cmdText = String.Format("SELECT DISTINCT [{0}] FROM [{1}];", primaryKey, tableName);

                command.Connection = connection;
                command.CommandText = cmdText;
                dataReader = command.ExecuteReader();
                while (dataReader.Read())
                {
                    readerValue = String.Format("{0}", dataReader[primaryKey]);
                    dataList.Add(readerValue);
                }
                dataReader.Close();

            }
            catch (Exception)
            {
                //
            }
            return dataList;
        }

        /// <summary>
        /// Function to get some info
        /// Except PrimaryKey != "Default"
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <returns></returns>
        public DataTable GetSome(string filePath, string tableName, string primaryKey)
        {
            DataTable schemaTable = new DataTable();
            try
            {
                string cmdText = String.Format("SELECT DISTINCT [{0}] FROM [{1}] IN '{2}';", primaryKey, tableName, filePath);
                using (OleDbCommand cmd = new OleDbCommand(cmdText, connection))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(schemaTable);
                }

            }
            catch (Exception)
            {
                schemaTable = null;
            }
            return schemaTable;
        }

        /// <summary>
        /// Function to check
        /// by primary key and secondary key
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="primaryData"></param>
        /// <param name="secondaryKey"></param>
        /// <param name="secondData"></param>
        /// <returns></returns>
        public bool FindData(string tableName, string primaryKey, object primaryData, string secondaryKey, object secondData)
        {
            bool bOverwrite = false;
            string cmdText = String.Format("SELECT DISTINCT [{0}] FROM [{1}] WHERE [{2}] = '{3}' AND [{4}] = '{5}';", primaryKey, tableName, primaryKey, primaryData, secondaryKey, secondData);

            command.Connection = connection;
            command.CommandText = cmdText;

            dataReader = command.ExecuteReader();
            if (dataReader.Read())
            {
                bOverwrite = true;
            }
            dataReader.Close();

            return bOverwrite;
        }

        /// <summary>
        /// Function to update the table 
        /// By primary key
        /// eg; where [Package Name] = 'DryRun'
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="colData"></param>
        /// <param name="colValue"></param>
        public void Update(string tableName, string updateFields, string primaryKey, object primaryValue)
        {
            string cmdText = String.Format("UPDATE [{0}] SET {1} WHERE [{2}] = '{3}';", tableName, updateFields, primaryKey, primaryValue);

            OleDbCommand command = new OleDbCommand(cmdText, connection);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Function to update the table 
        /// By primary key and secondary key
        /// eg; where [Package Name] = 'DryRun' and [Position Name] ='Ejector Up Pos'
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="primaryKey"></param>
        /// <param name="secondKey"></param>
        /// <param name="primaryKeyValue"></param>
        /// <param name="secondKeyValue"></param>
        /// <param name="updateFields"></param>
        public void Update(string tableName, string updateFields, string primaryKey, object primaryValue, string secondKey, object secondValue)
        {
            string cmdText = String.Format("UPDATE [{0}] SET {1} WHERE [{2}] = '{3}' AND [{4}] = '{5}';", tableName, updateFields, primaryKey, primaryValue, secondKey, secondValue);

            OleDbCommand command = new OleDbCommand(cmdText, connection);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// CloseDatabase
        /// </summary>
        public void CloseDatabase()
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        #endregion Private Methods

    }
}