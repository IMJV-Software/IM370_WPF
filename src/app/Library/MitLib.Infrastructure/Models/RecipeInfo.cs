// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeInfo.cs" company="MIT">
//
// </copyright>
// <summary>
//   The recipe info.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Models
{
    /// <summary>
    /// The recipe info.
    /// </summary>
    public class RecipeInfo
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipeInfo"/> class.
        /// </summary>
        public RecipeInfo()
        {
            this.RecipeName = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipeInfo"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        public RecipeInfo(RecipeInfo info)
        {
            this.RecipeName = info.RecipeName;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the recipe name.
        /// </summary>
        public string RecipeName { get; set; }

        #endregion Public Properties
    }
}