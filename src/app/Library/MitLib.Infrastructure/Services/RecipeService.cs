// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RecipeService.cs" company="">
//
// </copyright>
// <summary>
//   The recipe service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Services
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Models;
    using System.ComponentModel.Composition;
    using System.Threading;

    /// <summary>
    /// The recipe service.
    /// </summary>
    [Export(typeof(IRecipeService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class RecipeService : IRecipeService
    {
        #region Constants

        /// <summary>
        /// The _refresh interval.
        /// </summary>
        private const int RefreshInterval = 10000;

        #endregion Constants

        #region Fields

        /// <summary>
        /// The _ recipe info.
        /// </summary>
        private readonly RecipeInfo recipeInfo;

        /// <summary>
        /// The _lock object.
        /// </summary>
        private readonly object lockObject = new object();

        /// <summary>
        /// The counter.
        /// </summary>
        private int counter;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RecipeService"/> class.
        /// </summary>
        /// <param name="eventAggregator">
        /// The event aggregator.
        /// </param>
        [ImportingConstructor]
        public RecipeService(IEventAggregator eventAggregator)
        {
            var timer = new Timer(this.TimerTick);
            timer.Change(RefreshInterval, RefreshInterval);
            this.EventAggregator = eventAggregator;
            this.recipeInfo = new RecipeInfo();
        }

        #endregion Constructors and Destructors

        #region Properties

        /// <summary>
        /// Gets or sets the event aggregator.
        /// </summary>
        private IEventAggregator EventAggregator { get; set; }

        #endregion Properties

        #region Public Methods and Operators

        /// <summary>
        /// The get current recipe name.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string GetCurrentRecipeName()
        {
            return this.recipeInfo.RecipeName;
        }

        /// <summary>
        /// The select recipe.
        /// TODO: This is an empty implmentation for testing. Needs to be implemented.
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool SelectRecipe(string recipeName)
        {
            this.recipeInfo.RecipeName = recipeName;
            this.OnRecipeUpdate();
            return true;
        }

        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// This is just a test method that will change the recipe on an interval.
        /// This should be removed when implementing the real recipe service.
        /// </summary>
        private void ChangeRecipe()
        {
            lock (this.lockObject)
            {
                this.SelectRecipe("Recipe" + this.counter);
                this.counter++;
            }
        }

        /// <summary>
        /// The on recipe update.
        /// </summary>
        private void OnRecipeUpdate()
        {
            var info = new RecipeInfo(this.recipeInfo);
            this.EventAggregator.GetEvent<RecipeEvent>().Publish(info);
        }

        /// <summary>
        /// The timer tick.
        /// TODO: Remove when implementing the real recipe service.
        /// </summary>
        /// <param name="state">
        /// The state.
        /// </param>
        private void TimerTick(object state)
        {
            this.ChangeRecipe();
        }

        #endregion Methods
    }
}