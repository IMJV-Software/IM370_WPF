// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MockSetupLightsViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The mock setup lights view model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.Setup.ViewModels
{
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System.Collections.ObjectModel;
    using System.Linq;

    /// <summary>
    ///     The mock setup lights view model.
    /// </summary>
    internal class MockSetupLightsViewModel : IHeaderInfoProvider<string>
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MockSetupLightsViewModel" /> class.
        /// </summary>
        public MockSetupLightsViewModel()
        {
            this.TowerLightConfig = new ObservableCollection<LightConfigDto>();
            foreach (int id in Enumerable.Range(1, 10))
            {
                this.TowerLightConfig.Add(CreateMockConfig(id));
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
        public ObservableCollection<LightConfigDto> TowerLightConfig { get; private set; }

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
        private static LightConfigDto CreateMockConfig(int id)
        {
            var dto = new LightConfigDto
            {
                ID = id,
                GreenLight = SignalMode.Off,
                RedLight = SignalMode.On,
                AmberLight = SignalMode.OnOff,
                Buzzer = SignalMode.OnOff,
                BuzzerOffTime = 100,
                BuzzerOnTime = 500,
                LightOffTime = 200,
                LightOnTime = 200,
                MachineStatus = "STATE"
            };
            return dto;
        }

        #endregion Methods
    }
}