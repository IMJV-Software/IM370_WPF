// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerService.cs" company="MIT">
//
// </copyright>
// <summary>
//   The RaC Package Info Service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.Generic;
    using System.Data.OleDb;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System;
    using Microsoft.Practices.Prism.Events;

    /// <summary>
    /// The RaC Package Info Service.
    /// </summary>
    //[Export(typeof(IMachineDataService<ReelAutoChangerDto>))]
    public class ReelAutoChangerService<T> : IMachineDataService<T>
    {
        #region Fields

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly string connectionString;

        /// <summary>
        /// The _da.
        /// </summary>
        private readonly DatabaseAdapter<T> da;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReelAutoChangerService"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">
        /// The connection string provider.
        /// </param>
        //[ImportingConstructor]
        public ReelAutoChangerService(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionString = connectionStringProvider.GetMcCustomConnectionString();
            this.da = new DatabaseAdapter<T>();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The add item.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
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
        /// The update.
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

            //int ret = 1;

            //ret = Delete("Package Name",item.PackageName);
            //if (ret > 0)
            //{
            //    ret = AddItem(item);
            //}
            //return ret;

            /*   List<string> collist = new List<string>();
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
                               cmd.CommandText = this.da.GetUpdateString(colname);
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
               }*/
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
        public int Delete(string param, string str)
        {
            using (var connection = new OleDbConnection(this.connectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    this.da.PrimaryKeyName = param;
                    cmd.CommandText = this.da.GetDeleteString();
                    cmd.Parameters.AddWithValue(param, str);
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
        }

        /// <summary>
        /// Find specificPackageInfoDto data based on passed in packageName
        /// </summary>
        /// <param name="packageName"></param>
        /// <returns></returns>
        public T Find(object packageName)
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
        /// The <see cref="PackageInfoDto"/>.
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
        /// update data with two key
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public int UpdateItem(T item, string param, string str)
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
                    //cmd.CommandText = this.da.GetUpdateString(param); //Jannex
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

        #region Private Methods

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

        #endregion Private Methods
    }
}