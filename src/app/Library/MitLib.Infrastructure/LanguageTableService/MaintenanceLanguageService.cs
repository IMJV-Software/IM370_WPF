// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintenanceLanguageService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The MaintenanceLanguageService.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;

    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;

    /// <summary>
    /// The MaintenanceLanguageService
    /// </summary>
    [Export(typeof(IMachineDataService<MaintenanceLanguageDto>))]
    public class MaintenanceLanguageService : IMachineDataService<MaintenanceLanguageDto>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<MaintenanceLanguageDto> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceLanguageService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public MaintenanceLanguageService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetLanguageConnectionString();
            this.da = new DatabaseAdapter<MaintenanceLanguageDto>();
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
        /// The <see cref="MaintenanceLanguageDto"/>.
        /// </returns>
        public MaintenanceLanguageDto Find(object id)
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
        /// The <see cref="MaintenanceLanguageDto"/>.
        /// </returns>
        public IList<MaintenanceLanguageDto> FindSome(string param, string str, string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue(param, str);
                    var rdr = cmd.ExecuteReader();
                    var list = new List<MaintenanceLanguageDto>();
                    while (rdr != null && rdr.Read())
                    {
                        MaintenanceLanguageDto tc = this.da.GetItem(rdr);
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
        public IList<MaintenanceLanguageDto> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<MaintenanceLanguageDto>();
                        while (rdr != null && rdr.Read())
                        {
                            MaintenanceLanguageDto tc = this.da.GetItem(rdr);
                            list.Add(tc);
                        }

                        return list;
                    }
                }
            }
        }

        // <summary>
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
        /// The update.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int Update(MaintenanceLanguageDto item)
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
        public int AddItem(MaintenanceLanguageDto item)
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
        public int UpdateItem(MaintenanceLanguageDto item, string param, string str)
        {
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public List<ColumnInfo> GetColumnData(MaintenanceLanguageDto item)// dummy data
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
        public int UpdateItem(List<MaintenanceLanguageDto> item, string param, string str)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// GetColumnData
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public List<List<ColumnInfo>> GetColumnData(List<MaintenanceLanguageDto> item)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// AddColumns
        /// </summary>
        /// <param name="columninfo"></param>
        /// <returns></returns>
        public bool AddColumns(List<TableColumnInfo> columninfo)
        {
            throw new System.NotImplementedException();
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