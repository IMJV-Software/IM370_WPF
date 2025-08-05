// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AutoPopulateExportedViewsBehaviorFixture.cs" company="">
//
// </copyright>
// <summary>
//   Summary description for AutoPopulateExportedViewsBehaviorFixture
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.Infrastructure.Test.Behavior
{
    using Microsoft.Practices.Prism.Regions;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using MitLib.Infrastructure.Behavior;
    using System.ComponentModel.Composition.Hosting;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    /// <summary>
    ///     Summary description for AutoPopulateExportedViewsBehaviorFixture
    /// </summary>
    [TestClass]
    public class AutoPopulateExportedViewsBehaviorFixture
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The when attached_ then adds views registered to the region.
        /// </summary>
        [TestMethod]
        public void WhenAttachedThenAddsViewsRegisteredToTheRegion()
        {
            var catalog = new AggregateCatalog();
            catalog.Catalogs.Add(new AssemblyCatalog(typeof(AutoPopulateExportedViewsBehavior).Assembly));
            catalog.Catalogs.Add(new TypeCatalog(typeof(View1), typeof(View2)));

            var container = new CompositionContainer(catalog);

            var behavior = container.GetExportedValue<AutoPopulateExportedViewsBehavior>();

            var region = new Region { Name = "region1" };

            region.Behaviors.Add(string.Empty, behavior);

            Assert.AreEqual(1, region.Views.Count());
            Assert.IsTrue(region.Views.Any(e => e.GetType() == typeof(View1)));
        }

        /// <summary>
        ///     The when recomposed_ then adds new views registered to the region.
        /// </summary>
        [TestMethod]
        public void WhenRecomposedThenAddsNewViewsRegisteredToTheRegion()
        {
            var catalog = new AggregateCatalog();
            catalog.Catalogs.Add(new AssemblyCatalog(typeof(AutoPopulateExportedViewsBehavior).Assembly));
            catalog.Catalogs.Add(new TypeCatalog(typeof(View1), typeof(View2)));

            var container = new CompositionContainer(catalog);

            var behavior = container.GetExportedValue<AutoPopulateExportedViewsBehavior>();

            var region = new Region { Name = "region1" };

            region.Behaviors.Add(string.Empty, behavior);

            catalog.Catalogs.Add(new TypeCatalog(typeof(View3), typeof(View4)));

            Assert.AreEqual(2, region.Views.Count());
            Assert.IsTrue(region.Views.Any(e => e.GetType() == typeof(View1)));
            Assert.IsTrue(region.Views.Any(e => e.GetType() == typeof(View3)));
        }

        #endregion Public Methods and Operators
    }

    /// <summary>
    ///     The view 1.
    /// </summary>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass",
        Justification = "Reviewed. Suppression is OK here.")]
    //[ViewExport(RegionName = "region1")]
    public class View1
    {
    }

    /// <summary>
    ///     The view 2.
    /// </summary>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass",
        Justification = "Reviewed. Suppression is OK here.")]
    //[ViewExport(RegionName = "region2")]
    public class View2
    {
    }

    /// <summary>
    ///     The view 3.
    /// </summary>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass",
        Justification = "Reviewed. Suppression is OK here.")]
    //[ViewExport(RegionName = "region1")]
    public class View3
    {
    }

    /// <summary>
    ///     The view 4.
    /// </summary>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass",
        Justification = "Reviewed. Suppression is OK here.")]
    //[ViewExport(RegionName = "region2")]
    public class View4
    {
    }
}