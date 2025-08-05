using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace MitLib.Infrastructure.RecipeHandlers
{
    [InheritedExport]
    public interface IRecipeHandler
    {
        /// <summary>
        /// Initialize the recipe handler
        /// </summary>
        void Initialize();

        /// <summary>
        /// Load recipe to current recipe (RecipeData)
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        bool LoadRecipe(string recipeName);

        /// <summary>
        /// Add Recipe to database
        /// </summary>
        /// <param name="RecipeObj"></param>
        /// <returns></returns>
        bool AddRecipe(object RecipeObj);

        /// <summary>
        /// Update recipe to database
        /// </summary>
        /// <param name="RecipeObj"></param>
        /// <returns></returns>
        bool UpdateRecipe(object RecipeObj);

        /// <summary>
        /// Remove recipe from database
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        bool RemoveRecipe(string recipeName);

        /// <summary>
        /// Get a property in current recipe (RecipeData)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propName"></param>
        /// <returns></returns>
        T GetRecipeDataProperty<T>(string propName);

        /// <summary>
        /// Get current recipe (RecipeData)
        /// </summary>
        /// <returns></returns>
        object GetRecipeData();

        /// <summary>
        /// Get recipe from database based on column name and its value
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        object GetRecipe(string columnName, string value);

        /// <summary>
        /// Get column datas in recipe database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="columnName"></param>
        /// <returns></returns>
        IList<T> GetRecipesData<T>(string columnName);

        /// <summary>
        /// Get all recipe from database
        /// </summary>
        /// <returns></returns>
        IEnumerable<object> GetAllRecipe();

        object GetDefaultRecipeData();
    }
}