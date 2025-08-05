// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ToolLifeService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ToolLifeService.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem.Services
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;

    /// <summary>
    /// The ToolLifeService.
    /// </summary>
    [Export(typeof(IMachineDataService<ToolLifeDto>))]
    public class ToolLifeService : IMachineDataService<ToolLifeDto>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<ToolLifeDto> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageInfoService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public ToolLifeService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetMcConnectionString();
            this.da = new DatabaseAdapter<ToolLifeDto>();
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
        /// The <see cref="ToolLifeDto"/>.
        /// </returns>
        public ToolLifeDto Find(object id)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue("@Id", id);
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
        /// The <see cref="ToolLifeDto"/>.
        /// </returns>
        public IList<ToolLifeDto> FindSome(string param, string str, string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue(param, str);
                    var rdr = cmd.ExecuteReader();
                    var list = new List<ToolLifeDto>();
                    while (rdr != null && rdr.Read())
                    {
                        ToolLifeDto tc = this.da.GetItem(rdr);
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
        public IList<ToolLifeDto> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<ToolLifeDto>();
                        while (rdr != null && rdr.Read())
                        {
                            ToolLifeDto tc = this.da.GetItem(rdr);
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

        public int Update(ToolLifeDto item)
        {
            int ret = 1;
            List<string> collist = new List<string>();
            collist = this.da.GetColumnName();
            if (collist.Count >= 100)
            {
                foreach (string colname in collist)
                {
                    using (var connection = new OleDbConnection(this.connectionString))
                    {
                        connection.Open();
                        using (var cmd = connection.CreateCommand())
                        {
                            this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                            //cmd.CommandText = this.da.GetUpdateString(colname); //Jannex
                            cmd.CommandText = this.da.GetUpdateRowString(colname);
                            this.da.AddParameters(cmd, item);
                            ret = cmd.ExecuteNonQuery();
                            if (ret <= 0)
                            {
                                return ret;
                            }
                        }
                    }
                }
                return ret;
            }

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
        /// The add item.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int AddItem(ToolLifeDto item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                    cmd.CommandText = this.da.AddItemString;
                    this.da.AddParameters(cmd, item);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// update data with two key
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateItem(ToolLifeDto item, string param, string str)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                    this.da.SecondaryKeyName = param;
                    this.da.SecondaryKeyValue = str;
                    cmd.CommandText = this.da.UpdateStringForTwoKeyName;
                    this.da.AddParameters(cmd, item);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Get Column Data in Table
        /// </summary>
        /// <returns></returns>
        public List<ColumnInfo> GetColumnData(ToolLifeDto item)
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
                    //cmd.CommandText = this.da.GetUpdateString(param); //Jannex
                    cmd.CommandText = this.da.GetUpdateRowString(param);
                    this.da.AddParameterValue(cmd, param, obj);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateItem(List<ToolLifeDto> item, string param, string str)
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
        }

        #endregion Public Methods and Operators
    }
}