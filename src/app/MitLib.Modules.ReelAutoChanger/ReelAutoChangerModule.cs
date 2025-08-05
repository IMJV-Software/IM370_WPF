// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReelAutoChangerModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The ReelAutoChangerModule.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.ReelAutoChanger
{
    using Microsoft.Practices.Prism.Modularity;
    using MitLib.Infrastructure.Initialization;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The ReelAutoChanger Page module
    /// </summary>
    //[ModuleExport(typeof(ReelAutoChangerModule))]
    [CustomModuleExport(typeof(ReelAutoChangerModule), ModuleNameEnum.InfraModuleNames)]
    public class ReelAutoChangerModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// The ReelAutoChanger Page module
        /// </summary>
        [ImportingConstructor]
        public ReelAutoChangerModule()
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