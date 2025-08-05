// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeManagementService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Recipe Management Service service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;
    using System.Linq;
    using System.Text.RegularExpressions;
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The Recipe Management Service service.
    /// </summary>
    //[Export(typeof(IMachineDataService<T>))]
    //[Export("RecipeManagementService")]
    public class RecipeManagementService<T> : IMachineDataService<T>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<T> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipeManagementService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public RecipeManagementService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetPkgConnectionString();
            this.da = new DatabaseAdapter<T>();
        }

        public RecipeManagementService()
        {
            this.da = new DatabaseAdapter<T>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// Add new data to database
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int AddItem(T item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                int affectedRowCount = -1;
                this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                string[] commandtexts = this.da.GetAddRowString();
                connection.Open();

                foreach (var commandtext in commandtexts)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = commandtext;
                        CommandAddParameters(cmd, item);
                        affectedRowCount = cmd.ExecuteNonQuery();
                    }

                    if (affectedRowCount != 1)
                        return -1;
                }

                return affectedRowCount;

                //using (var cmd = connection.CreateCommand())
                //{
                //    cmd.CommandText = this.da.GetAddRowString();
                //    this.da.AddParameters(cmd, item);
                //    return cmd.ExecuteNonQuery();
                //}
            }
        }

        /// <summary>
        /// Update single row
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int Update(T item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                int affectedRowCount = -1;
                this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                string[] commandtexts = this.da.GetUpdateRowString();

                connection.Open();
                foreach (var commandtext in commandtexts)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = commandtext;
                        CommandAddParameters(cmd, item);
                        affectedRowCount = cmd.ExecuteNonQuery();
                    }

                    if (affectedRowCount != 1)
                        return -1;
                }

                return affectedRowCount;

                //connection.Open();
                //using (var cmd = connection.CreateCommand())
                //{
                //    this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                //    //cmd.CommandText = this.da.UpdateString;
                //    cmd.CommandText = this.da.GetUpdateRowString();
                //    //this.da.AddParameters(cmd, item);
                //    CommandAddParameters(cmd, item);
                //    return cmd.ExecuteNonQuery();
                //}
            }
        }

        /// <summary>
        /// Update single row columns
        /// </summary>
        /// <param name="item"></param>
        /// <param name="columnNames"></param>
        /// <returns></returns>
        public int Update(T item, params string[] columnNames)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                    cmd.CommandText = this.da.GetUpdateRowString(columnNames);
                    //this.da.AddParameters(cmd, item);
                    CommandAddParameters(cmd, item);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Delete data from data base
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int Delete(string primaryKeyName, string value)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = primaryKeyName;
                    cmd.CommandText = this.da.GetDeleteString();
                    cmd.Parameters.AddWithValue(primaryKeyName, value);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Tres> GetColumn<Tres>(string columnName)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.GetSelectColumnString(columnName);
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var results = new List<Tres>();
                        while (rdr != null && rdr.Read())
                        {
                            results.Add((Tres)rdr.GetValue(0));
                        }

                        return results;
                    }
                }
            }
        }

        public void Initialize(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetPkgConnectionString();
        }

        /// <summary>
        /// The find.
        /// </summary>
        /// <param name="recipeName">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public T Find(object recipeName)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue("@Recipe Name", recipeName);
                    var rdr = cmd.ExecuteReader();

                    if (rdr == null || !rdr.Read())
                    {
                        return default(T);
                    }

                    var tc = this.da.GetItem(rdr);
                    rdr.Close();
                    connection.Close();
                    return tc;
                }
            }
        }

        /// <summary>
        /// The find.
        /// </summary>
        /// <param name="str">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public IList<T> FindSome(string param, string str, string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = param;
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue(param, str);
                    var rdr = cmd.ExecuteReader();
                    var list = new List<T>();
                    while (rdr != null && rdr.Read())
                    {
                        T tc = this.da.GetItem(rdr);
                        list.Add(tc);
                    }

                    return list;
                }
            }
        }

        /// <summary>
        /// The find all.
        /// </summary>
        /// <returns>
        /// The <see cref="IList"/>.
        /// </returns>
        public IList<T> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<T>();
                        while (rdr != null && rdr.Read())
                        {
                            T tc = this.da.GetItem(rdr);
                            list.Add(tc);
                        }

                        return list;
                    }
                }
            }
        }

        /// <summary>
        /// Add new data to data base //Not In Used
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int Add(string param, string str)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = param;
                    this.da.PrimaryKeyValue = "";
                    cmd.Parameters.AddWithValue(param, str);
                    cmd.CommandText = this.da.AddString;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateItem(T item, string param, string str)
        {
            return 0;
        }

        /// <summary>
        /// Get Column Data in Table //Wrong functionality??
        /// </summary>
        /// <returns></returns>
        public List<ColumnInfo> GetColumnData(T item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.AddItemString;
                    return this.da.GetParameters(cmd, item);
                }
            }
        }

        /// <summary>
        /// Update one column data only
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateData(string Priaram, object Privalue, string param, object obj)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = Priaram;
                    this.da.PrimaryKeyValue = Privalue;
                    //cmd.CommandText = this.da.GetUpdateString(param);//Jannex
                    cmd.CommandText = this.da.GetUpdateRowString(param);
                    this.da.AddParameterValue(cmd, param, obj);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateItem(List<T> item, string param, string str)
        {
            return 0;
        }

        public IList<object> FindColumn(string columnName)
        {
            using (var connection = new OleDbConnection(connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    da.ColumnName = columnName;
                    cmd.CommandText = da.SelectColumn;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<object>();
                        while (rdr != null && rdr.Read())
                        {
                            object obj = da.GetColumnItem(rdr);
                            list.Add(obj);
                        }
                        return list;
                    }
                }
            }
        }

        #endregion Public Methods and Operators

        /// <summary>
        /// The add parameters.
        /// </summary>
        /// <param name="cmd">
        /// The cmd.
        /// </param>
        /// <param name="obj">
        /// The obj.
        /// </param>
        private void CommandAddParameters(OleDbCommand cmd, T obj)
        {
            var regex = new Regex(@"@(\w+)");
            Match match = regex.Match(cmd.CommandText);
            while (match.Success)
            {
                string parName = match.Groups[1].Value;
                match = match.NextMatch();

                var props = obj.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                var prop = props.FirstOrDefault(x => x.Name == parName);
                object value = null;
                if (prop != null)
                    value = prop.GetValue(obj, null) ?? null;

                if (value != null)
                    cmd.Parameters.AddWithValue("@" + parName, value);

                // once found, break the foreach to proceed with next data
                //break;
            }
        }

        /// <summary>
        /// AutoAddColumnToDataBase
        /// </summary>
        public void AutoAddColumnToDataBase()
        {
            List<TableColumnInfo> datalist = new List<TableColumnInfo>();
            datalist.Add(new TableColumnInfo("IR Inspection", DataTypesEnum.TEXT,"No"));
            bool ret = this.AddColumns(datalist);
        }
        private bool AddColumns(List<TableColumnInfo> columninfo)
        {
            if (columninfo == null)
            {
                return false;
            }
            if (columninfo.Count == 0)
            {
                return false;
            }

            string strdata = "";
            string datatypestring = "";

            EnumMapper<DataTypesEnum> datatypeMapper = new EnumMapper<DataTypesEnum>();
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        ////Retrieve column schema into a DataTable.
                        var schemaTable = rdr.GetSchemaTable();

                        if (!da.IsNeedToUpdateTableColumns(schemaTable))
                        {
                            return false;
                        }

                    }
                }
                var columnnameFromTable = da.GetColumnNameFromTable();
                foreach (TableColumnInfo datainfo in columninfo)
                {
                    int index = columnnameFromTable.FindIndex(x => x == datainfo.columnname);
                    if (index >= 0)
                    {
                        continue;
                    }
                    datatypestring = datatypeMapper.StringValue(datainfo.datatype);
                    strdata = string.Format("alter table [{0}] add [{1}] {2} default {3} NOT NULL", da.TableName, datainfo.columnname, datatypestring, datainfo.defaultvalue);
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = strdata;
                        int ret = cmd.ExecuteNonQuery();
                        if (ret < 0)
                            return false;
                    }
                }
                connection.Close();
            }
            return true;
        }
    }
}