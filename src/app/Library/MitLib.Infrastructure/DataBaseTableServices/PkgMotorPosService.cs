// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PkgMotorPosService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The PkgMotorPosService.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Data.OleDb;

    /// <summary>
    /// The PkgMotorPosService.
    /// </summary>
    [Export(typeof(IMachineDataService<MotorPositionDto>))]
    public class PkgMotorPosService : IMachineDataService<MotorPositionDto>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<MotorPositionDto> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PkgMotorPosDto"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        [ImportingConstructor]
        public PkgMotorPosService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetPkgConnectionString();
            this.da = new DatabaseAdapter<MotorPositionDto>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The find.
        /// </summary>
        /// <param name="packageName">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="PkgMotorPosDto"/>.
        /// </returns>
        public MotorPositionDto Find(object packageName)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.SelectString;
                    cmd.Parameters.AddWithValue("@Package Name", packageName);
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
        /// The <see cref="PkgMotorPosDto"/>.
        /// </returns>
        public IList<MotorPositionDto> FindSome(string param, string str, string orderByColumn = "")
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
                    var list = new List<MotorPositionDto>();
                    while (rdr != null && rdr.Read())
                    {
                        MotorPositionDto tc = this.da.GetItem(rdr);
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
        public IList<MotorPositionDto> FindAll(string orderByColumn = "")
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = new OleDbCommand(this.da.UpdateString, connection))
                {
                    cmd.CommandText = this.da.SelectAllString;
                    using (OleDbDataReader rdr = cmd.ExecuteReader())
                    {
                        var list = new List<MotorPositionDto>();
                        while (rdr != null && rdr.Read())
                        {
                            MotorPositionDto tc = this.da.GetItem(rdr);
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
        public int Update(MotorPositionDto item)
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
        /// The add item.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int AddItem(MotorPositionDto item)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = this.da.AddItemString;
                    //this.da.AddItemParameters(cmd, item);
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
        public int UpdateItem(MotorPositionDto item, string param, string str)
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

        public int UpdateItem(List<MotorPositionDto> item, string param, string str)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                int nCount = 0;
                connection.Open();
                foreach (MotorPositionDto PosItem in item)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        this.da.PrimaryKeyName = this.da.PrimaryKeyNameOrg;
                        this.da.SecondaryKeyName = param;
                        this.da.SecondaryKeyValue = str;
                        cmd.CommandText = this.da.UpdateStringForTwoKeyName;
                        this.da.AddParameters(cmd, PosItem);
                        nCount += cmd.ExecuteNonQuery();

                        //cmd.Dispose();
                    }
                }

                connection.Close();
                return nCount;
            }
        }

        /// <summary>
        /// Get Column Data in Table
        /// </summary>
        /// <returns></returns>
        public List<ColumnInfo> GetColumnData(MotorPositionDto item)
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
                    //cmd.CommandText = this.da.GetUpdateString(param);
                    cmd.CommandText = this.da.GetUpdateRowString(param);
                    this.da.AddParameterValue(cmd, param, obj);
                    return cmd.ExecuteNonQuery();
                }
            }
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