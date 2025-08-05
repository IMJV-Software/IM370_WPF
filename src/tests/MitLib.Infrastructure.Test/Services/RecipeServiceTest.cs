// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeServiceTest.cs" company="">
//
// </copyright>
// <summary>
//   Summary description for RecipeServiceTest
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.Test.Services
{
    using Microsoft.Practices.Prism.Events;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Models;
    using MitLib.Infrastructure.Services;

    using Moq;

    /// <summary>
    /// Summary description for RecipeServiceTest
    /// </summary>
    [TestClass]
    public class RecipeServiceTest
    {
        #region Fields

        /// <summary>
        /// The mock aggregator.
        /// </summary>
        private Mock<IEventAggregator> mockAggregator;

        #endregion Fields

        #region Public Methods and Operators

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            this.mockAggregator = new Mock<IEventAggregator>();
        }

        /// <summary>
        /// The test method 1.
        /// </summary>
        [TestMethod]
        public void TestMethod1()
        {
            this.mockAggregator.Setup(x => x.GetEvent<RecipeEvent>().Publish(It.IsAny<RecipeInfo>()));
            var recipeService = new RecipeService(this.mockAggregator.Object);

            Assert.IsTrue(recipeService.SelectRecipe("test"));
            this.mockAggregator.VerifyAll();
        }

        #endregion Public Methods and Operators
    }
}