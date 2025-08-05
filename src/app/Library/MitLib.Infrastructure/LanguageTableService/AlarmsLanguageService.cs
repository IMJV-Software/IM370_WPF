// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmsLanguageService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The AlarmsLanguageService.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;

    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Behavior;

    /// <summary>
    /// The Module Service service.
    /// </summary>
    [Export(typeof(IMachineDataService<AlarmsLanguageDto>))]
    public class AlarmsLanguageService : IMachineDataService<AlarmsLanguageDto>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<AlarmsLanguageDto> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="IOOutputServiceService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public AlarmsLanguageService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetLanguageConnectionString();
            this.da = new DatabaseAdapter<AlarmsLanguageDto>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The find.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="AlarmsLanguageDto"/>.
        /// </returns>
        public AlarmsLanguageDto Find(object id)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue("@ID", id);
                    var rdr = cmd.ExecuteReader();

                    if (rdr == null || !rdr.Read())
                    {
                        return null;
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
        /// The <see cref="AlarmsLanguageDto"/>.
        /// </returns>
        public IList<AlarmsLanguageDto> FindSome(string param, string str, string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue(param, str);
                    var rdr = cmd.ExecuteReader();
                    var list = new List<AlarmsLanguageDto>();
                    while (rdr != null && rdr.Read())
                    {
                        AlarmsLanguageDto tc = this.da.GetItem(rdr);
                        list.Add(tc);
                    }

                    return list;
                }
            }
        }

        /// <summary>
        /// FindColumn
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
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

        /// <summary>
        /// GetColumn
        /// </summary>
        /// <typeparam name="Tres"></typeparam>
        /// <param name="columnName"></param>
        /// <returns></returns>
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

        /// <summary>
        /// The find all.
        /// </summary>
        /// <returns>
        /// The <see cref="IList"/>.
        /// </returns>
        public IList<AlarmsLanguageDto> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<AlarmsLanguageDto>();
                        while (rdr != null && rdr.Read())
                        {
                            AlarmsLanguageDto tc = this.da.GetItem(rdr);
                            list.Add(tc);
                        }

                        return list;
                    }
                }
            }
        }

        /// <summary>
        /// The update.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int Update(AlarmsLanguageDto item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                    cmd.CommandText = this.da.UpdateString;
                    this.da.AddParameters(cmd, item);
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
        public int Delete(string param, string str)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = param;
                    cmd.Parameters.AddWithValue(param, str);
                    cmd.CommandText = this.da.DeleteString;
                    return cmd.ExecuteNonQuery();
                }
            }

        }

        /// <summary>
        /// Add new data to data base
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

        /// <summary>
        /// AddItem
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public int AddItem(AlarmsLanguageDto item)
        {
            return 0;
        }

        /// <summary>
        /// UpdateItem
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateItem(AlarmsLanguageDto item, string param, string str)
        {
            return 0;
        }

        /// <summary>
        /// GetColumnData
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public List<ColumnInfo> GetColumnData(AlarmsLanguageDto item)// dummy data
        {
            List<ColumnInfo> collist = new List<ColumnInfo>();

            return collist;
        }

        /// <summary>
        /// Update one column data only
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateData(string Priaram, object Privalue,string param, object obj)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = Priaram;
                    this.da.PrimaryKeyValue = Privalue;
                    cmd.CommandText = this.da.GetUpdateRowString(param);
                    this.da.AddParameterValue(cmd, param, obj);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// UpdateItem
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateItem(List<AlarmsLanguageDto> item, string param, string str)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// GetColumnData
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderByColumn"></param>
        /// <returns></returns>
        public List<List<ColumnInfo>> GetColumnData(List<AlarmsLanguageDto> item, string orderByColumn = "")
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Add in field to database
        /// </summary>
        /// <param name="columninfo"></param>
        /// <returns></returns>
        public bool AddColumns(List<TableColumnInfo> columninfo)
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

        /// <summary>
        /// Initialize
        /// </summary>
        /// <param name="connectionStringProvider"></param>
        public void Initialize(IConnectionStringProvider connectionStringProvider)
        {
            throw new System.NotImplementedException();
        }
        #endregion Public Methods and Operators
    }
}