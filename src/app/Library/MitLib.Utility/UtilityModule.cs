// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InfrastructureModule.cs" company="">
//
// </copyright>
// <summary>
//   The infrastructure module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Utility
{
    using Microsoft.Practices.Prism.Modularity;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The UtilityModule module.
    /// </summary>
    //[ModuleExport(typeof(UtilityModule))]
    public class UtilityModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// UtilityModule
        /// </summary>
        [ImportingConstructor]
        public UtilityModule()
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