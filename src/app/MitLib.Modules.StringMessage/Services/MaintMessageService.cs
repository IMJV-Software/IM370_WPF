// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintMessageService.cs" company="">
//
// </copyright>
// <summary>
//   The Maint Message Service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.StringMessage.Services
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Modules.StringMessage.Data;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;

    /// <summary>
    /// The jam info service.
    /// </summary>
    [Export(typeof(IMachineDataService<MaintMessageDto>))]
    public class MaintMessageService : IMachineDataService<MaintMessageDto>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<MaintMessageDto> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintMessageService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public MaintMessageService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetMcConnectionString();
            this.da = new DatabaseAdapter<MaintMessageDto>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The find.
        /// </summary>
        /// <param name="msgID">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="MaintMessageDto"/>.
        /// </returns>
        public MaintMessageDto Find(object msgID)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (OleDbCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue("@MsgID", msgID);
                    OleDbDataReader rdr = cmd.ExecuteReader();

                    if (rdr == null || !rdr.Read())
                    {
                        return null;
                    }

                    MaintMessageDto tc = this.da.GetItem(rdr);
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
        /// The <see cref="MaintMessageDto"/>.
        /// </returns>
        public IList<MaintMessageDto> FindSome(string param, string str, string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue(param, str);
                    var rdr = cmd.ExecuteReader();
                    var list = new List<MaintMessageDto>();
                    while (rdr != null && rdr.Read())
                    {
                        MaintMessageDto tc = this.da.GetItem(rdr);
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
        public IList<MaintMessageDto> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<MaintMessageDto>();
                        while (rdr != null && rdr.Read())
                        {
                            MaintMessageDto tc = this.da.GetItem(rdr);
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
        public int Update(MaintMessageDto item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (OleDbCommand cmd = connection.CreateCommand())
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

        public int AddItem(MaintMessageDto item)
        {
            return 0;
        }

        public int UpdateItem(MaintMessageDto item, string param, string str)
        {
            return 0;
        }

        public List<ColumnInfo> GetColumnData(MaintMessageDto item)// dummy data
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

        public int UpdateItem(List<MaintMessageDto> item, string param, string str)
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