namespace MitLib.Infrastructure.Data
{
    public enum SelectionStatus
    {
        /// <summary>
        /// The unselected items
        /// </summary>
        UnSelected,

        /// <summary>
        /// System loaded item
        /// </summary>
        Loaded,

        /// <summary>
        /// User selected item
        /// </summary>
        UserSelected
    }

    public enum RecipeStatus
    {
        /// <summary>
        /// Add Recipe
        /// </summary>
        Add,

        /// <summary>
        /// Copy Recipe
        /// </summary>
        Copy,

        /// <summary>
        /// Edit recipe
        /// </summary>
        Edit,

        /// <summary>
        /// Delete Recipe
        /// </summary>
        Delete,

        /// <summary>
        /// Import Recipe
        /// </summary>
        Import,

        /// <summary>
        /// Fail to perform Recipe process
        /// for SecsGem RMS handling
        /// </summary>
        Fail,
    }
}