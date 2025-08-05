// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ViewExportAttribute.cs" company="">
//
// </copyright>
// <summary>
//   The view export attribute.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using System;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The view export attribute.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    [MetadataAttribute]
    public sealed class ViewExportAttribute : ExportAttribute, IViewRegionRegistration
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewExportAttribute"/> class.
        /// </summary>
        public ViewExportAttribute()
            : base(typeof(object))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewExportAttribute"/> class.
        /// </summary>
        /// <param name="viewName">
        /// The view name.
        /// </param>
        public ViewExportAttribute(string viewName)
            : base(viewName, typeof(object))
        {
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets or sets the region name.
        /// </summary>
        public string RegionName { get; set; }

        #endregion Public Properties
    }
}