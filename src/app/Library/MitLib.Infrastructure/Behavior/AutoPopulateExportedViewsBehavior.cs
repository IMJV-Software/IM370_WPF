// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AutoPopulateExportedViewsBehavior.cs" company="">
//
// </copyright>
// <summary>
//   The auto populate exported views behavior.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using Microsoft.Practices.Prism.Regions;
    using System;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The auto populate exported views behavior.
    /// </summary>
    [Export(typeof(AutoPopulateExportedViewsBehavior))]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class AutoPopulateExportedViewsBehavior : RegionBehavior, IPartImportsSatisfiedNotification
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the registered views.
        /// </summary>
        [ImportMany(AllowRecomposition = true)]
        public Lazy<object, IViewRegionRegistration>[] RegisteredViews { get; set; }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The on imports satisfied.
        /// </summary>
        public void OnImportsSatisfied()
        {
            this.AddRegisteredViews();
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The on attach.
        /// </summary>
        protected override void OnAttach()
        {
            this.AddRegisteredViews();
        }

        /// <summary>
        /// The add registered views.
        /// </summary>
        private void AddRegisteredViews()
        {
            if (this.Region != null)
            {
                foreach (var viewEntry in this.RegisteredViews)
                {
                    if (viewEntry.Metadata.RegionName == this.Region.Name)
                    {
                        object view = viewEntry.Value;

                        if (!this.Region.Views.Contains(view))
                        {
                            this.Region.Add(view);
                        }

                        if (this.Region.Name == "HelpDisplayRegion")
                            this.Region.Deactivate(view);
                    }
                }
            }
        }

        #endregion Methods
    }
}