// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemRecipeList.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem recipe list.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Models
{
    using System;

    /// <summary>
    ///     The secs gem recipe list.
    /// </summary>
    public class SecsGemRecipeList
    {
        #region Fields

        /// <summary>
        ///     The recipelist.
        /// </summary>
        private readonly string[] recipelist;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecsGemRecipeList"/> class.
        /// </summary>
        /// <param name="msg">
        /// The msg.
        /// </param>
        public SecsGemRecipeList(SecsGemServerMessage msg)
        {
            this.getcount = 0;
            this.recipelist = null;
            if (msg != null)
            {
                this.recipelist = msg.GetArgList();
                if (this.recipelist != null)
                {
                    if (this.recipelist.Length > 0)
                    {
                        try
                        {
                            this.getcount = Convert.ToInt32(this.recipelist[0]);
                        }
                        catch
                        {
                            this.getcount = 0;
                        }
                    }
                }
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the getcount.
        /// </summary>
        public int getcount { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The get name.
        /// </summary>
        /// <param name="p">
        /// The p.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetName(int p)
        {
            if (this.recipelist == null)
            {
                return string.Empty;
            }

            if (p >= 0 && this.recipelist.Length > (p + 1))
            {
                return this.recipelist[p + 1];
            }

            return string.Empty;
        }

        #endregion Public Methods and Operators
    }
}