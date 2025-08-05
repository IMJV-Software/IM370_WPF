// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MockSecurityLevelViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The mock Security Level view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.ViewModels
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.ObjectModel;
    using System.Linq;

    /// <summary>
    ///     The mock setup Security Level view model.
    /// </summary>
    internal class MockSecurityLevelViewModel : IHeaderInfoProvider<string>
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockSecurityLevelViewModel" /> class.
        /// </summary>
        public MockSecurityLevelViewModel()
        {
            this.SecurityLevelConfig = new ObservableCollection<SecurityLevelDto>();
            foreach (int id in Enumerable.Range(1, 4))
            {
                this.SecurityLevelConfig.Add(CreateMockConfig(id));
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets a value indicating whether is dirty.
        /// </summary>
        public static bool IsDirty
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Setup_Light;
            }
        }

        /// <summary>
        ///     Gets the tower light config.
        /// </summary>
        public ObservableCollection<SecurityLevelDto> SecurityLevelConfig { get; private set; }

        #endregion Public Properties

        #region Methods

        /// <summary>
        /// The create mock config.
        /// </summary>
        /// <param name="id">
        /// The id.
        /// </param>
        /// <returns>
        /// The <see cref="LightConfigDto"/>.
        /// </returns>
        private static SecurityLevelDto CreateMockConfig(int id)
        {
            var dto = new SecurityLevelDto
            {
                Id = id,
                PageName = "",
                PageItem = "",
                SecurityLevel = SecurityLevelMode.Operator
            };
            return dto;
        }

        #endregion Methods
    }
}