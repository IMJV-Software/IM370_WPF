// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferMapModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Wafer Map Module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap
{
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Initialization;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Wafe rMap Module
    /// </summary>
    //[ModuleExport(typeof(WaferMapModule))]
    [CustomModuleExport(typeof(WaferMapModule), ModuleNameEnum.InfraModuleNames)]
    public class WaferMapModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WaferMapModule"/> class.
        /// </summary>
        /// <param name="">
        /// The Wafe rMa pModule.
        /// </param>
        [ImportingConstructor]
        public WaferMapModule()
        {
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