// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InfrastructureModule.cs" company="">
//
// </copyright>
// <summary>
//   The infrastructure module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure
{
    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.PackageHandlers;
    using MitLib.Infrastructure.RaCPackageHandlers;
    using MitLib.Infrastructure.RecipeHandlers;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The infrastructure module.
    /// </summary>
    [Module(ModuleName = "InfrastructureModule")]
    [ModuleExport(typeof(InfrastructureModule))]
    public class InfrastructureModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="InfrastructureModule"/> class.
        /// </summary>
        /// <param name="machineService">
        /// The machine service.
        /// </param>
        /// <param name="alarmService">
        /// The alarm service.
        /// </param>
        [ImportingConstructor]
        public InfrastructureModule(IMachineService machineService, IControlService controlService,
            IAlarmService alarmService, IRecipeHandler recipeHandler, IPackageHandler packageHandler, IRaCPackageHandler racpackageHandler)
        {
            recipeHandler.Initialize();
            packageHandler.Initialize();
            racpackageHandler.Initialize();
            //machineService.Start();
            //   controlService.Start();
            //alarmService.Start();
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        #endregion Public Methods and Operators
    }
}