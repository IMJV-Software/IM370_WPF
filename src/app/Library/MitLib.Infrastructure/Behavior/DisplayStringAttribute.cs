// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DisplayStringAttribute.cs" company="">
//
// </copyright>
// <summary>
//   The display string attribute.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using System;

    /// <summary>
    /// The display string attribute.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class DisplayStringAttribute : Attribute
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayStringAttribute"/> class.
        /// </summary>
        /// <param name="v">
        /// The v.
        /// </param>
        public DisplayStringAttribute(string v)
        {
            this.Value = v;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayStringAttribute"/> class.
        /// </summary>
        public DisplayStringAttribute()
        {
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the resource key.
        /// </summary>
        public string ResourceKey { get; set; }

        /// <summary>
        /// Gets the value.
        /// </summary>
        public string Value { get; private set; }

        #endregion Public Properties
    }
}