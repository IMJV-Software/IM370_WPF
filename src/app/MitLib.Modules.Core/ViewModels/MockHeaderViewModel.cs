// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MockHeaderViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The mock header view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Core.ViewModels
{
    /// <summary>
    /// The mock header view model.
    /// </summary>
    public class MockHeaderViewModel : HeaderViewModel
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MockHeaderViewModel"/> class.
        /// </summary>
        public MockHeaderViewModel()
        {
            this.UpdateTime();
            this.CurrentLotName = "Lot1";
            this.CurrentRecipeName = "RecipeName";
            this.CurrentPackageName = "Package1";
            this.CreateTimer();
        }

        #endregion Constructors and Destructors
    }
}