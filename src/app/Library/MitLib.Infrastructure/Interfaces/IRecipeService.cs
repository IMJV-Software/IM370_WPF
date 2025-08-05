// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRecipeService.cs" company="">
//
// </copyright>
// <summary>
//   The RecipeService interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Interfaces
{
    /// <summary>
    /// The RecipeService interface.
    /// </summary>
    public interface IRecipeService
    {
        #region Public Methods and Operators

        /// <summary>
        /// The get current recipe name.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        string GetCurrentRecipeName();

        /// <summary>
        /// The select recipe.
        /// </summary>
        /// <param name="recipeName">
        /// The recipe name.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool SelectRecipe(string recipeName);

        #endregion Public Methods and Operators
    }
}