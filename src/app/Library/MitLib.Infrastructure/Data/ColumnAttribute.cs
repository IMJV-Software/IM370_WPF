// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ColumnAttribute.cs" company="">
//
// </copyright>
// <summary>
//   The column attribute.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using System;

    /// <summary>
    /// The column attribute.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class ColumnAttribute : Attribute
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the default.
        /// </summary>
        public string Default { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is primary key.
        /// </summary>
        public bool IsPrimaryKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether map enum.
        /// </summary>
        public bool MapEnum { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        #endregion Public Properties
    }
}