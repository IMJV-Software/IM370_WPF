// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnumMapAttribute.cs" company="">
//
// </copyright>
// <summary>
//   The enum map attribute.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using System;

    /// <summary>
    /// The enum map attribute.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class EnumMapAttribute : Attribute
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumMapAttribute"/> class.
        /// </summary>
        /// <param name="v">
        /// The v.
        /// </param>
        public EnumMapAttribute(string v)
        {
            this.Value = v;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumMapAttribute"/> class.
        /// </summary>
        public EnumMapAttribute()
        {
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets the value.
        /// </summary>
        public string Value { get; private set; }

        #endregion Public Properties
    }
}