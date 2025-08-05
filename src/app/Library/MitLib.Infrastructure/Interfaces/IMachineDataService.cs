// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMachineDataService.cs" company="">
//
// </copyright>
// <summary>
//   The MachineDataService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    using MitLib.Infrastructure.Data;
    using System.Collections.Generic;

    /// <summary>
    /// The MachineDataService interface.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public interface IMachineDataService<T>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Find specific column data based on column name
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns>the designated column data</returns>
        IList<object> FindColumn(string columnName);

        /// <summary>
        /// Find specific Dto object based on passed in primaryKey value
        /// </summary>
        /// <param name="primaryKeyValue">Value of the primaryKey to retrieve</param>
        /// <returns></returns>
        T Find(object primaryKeyValue);

        /// <summary>
        /// The find some.
        /// </summary>
        /// <returns>
        /// The <see cref="IList"/>.
        /// </returns>
        IList<T> FindSome(string param, string str, string orderByColumn = "");

        /// <summary>
        /// The find string.
        /// </summary>
        /// <returns>
        /// The <see cref="IList"/>.
        /// </returns>
        IList<T> FindAll(string orderByColumn = "");

        /// <summary>
        /// The update.
        /// </summary>
        /// <param name="item">
        /// The item.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        int Update(T item);

        /// <summary>
        /// The delete.
        /// </summary>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        int Delete(string param, string str);

        /// <summary>
        /// The Add
        /// </summary>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        int Add(string param, string str);

        /// <summary>
        /// The Add Item
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        int AddItem(T item);

        /// <summary>
        /// Update Item data for two key
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        int UpdateItem(T item, string param, string str);

        /// <summary>
        /// Get Columns data in table
        /// </summary>
        /// <returns></returns>
        List<ColumnInfo> GetColumnData(T item);

        /// <summary>
        /// Update one column data
        /// </summary>
        /// <param name="param"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        int UpdateData(string Priaram, object Privalue, string param, object obj);

        /// <summary>
        /// Update list of Item data for two key
        /// </summary>
        /// <param name="item"></param>
        /// <param name="param"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        int UpdateItem(List<T> item, string param, string str);

        void Initialize(IConnectionStringProvider connectionStringProvider);

        List<Tres> GetColumn<Tres>(string columnName);

        #endregion Public Methods and Operators
    }
}