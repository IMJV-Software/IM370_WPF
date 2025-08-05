using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace MitLib.Infrastructure.RaCPackageHandlers
{
    [InheritedExport]
    public interface IRaCPackageHandler
    {
        /// <summary>
        /// Initialize the package handler
        /// </summary>
        void Initialize();

        /// <summary>
        /// Load recipe to current package (PackageData)
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        bool LoadPackage(string packageName);

        /// <summary>
        /// Add package to database
        /// </summary>
        /// <param name="RecipeObj"></param>
        /// <returns></returns>
        bool AddPackage(object PackageObj);

        /// <summary>
        /// Update package to database
        /// </summary>
        /// <param name="RecipeObj"></param>
        /// <returns></returns>
        bool UpdatePackage(object PackageObj);

        /// <summary>
        /// Remove package from database
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        bool RemovePackage(string packageName);

        /// <summary>
        /// Get a property in current package (PackageData)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propName"></param>
        /// <returns></returns>
        T GetPackageInfoProperty<T>(string propName);

        /// <summary>
        /// Get current package (RecipeData)
        /// </summary>
        /// <returns></returns>
        object GetPackageData();

        /// <summary>
        /// Get package from database based on column name and its value
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        object GetPackageWithPackageInfo(string columnName, string value);

        /// <summary>
        /// Get column datas in package database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="columnName"></param>
        /// <returns></returns>
        IList<T> GetPackagesData<T>(string columnName);

        /// <summary>
        /// Get all package from database
        /// </summary>
        /// <returns></returns>
        IEnumerable<object> GetAllPackage();

        /// <summary>
        /// Get some package from database
        /// </summary>
        /// <returns></returns>
        IEnumerable<object> GetSomePackage(string columnName, string value);
    }
}