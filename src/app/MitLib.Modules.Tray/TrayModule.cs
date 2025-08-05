// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrayModule.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Tray module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Tray
{
    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    using System.ComponentModel.Composition;

    /// <summary>
    /// The Tray Module
    /// </summary>
    [ModuleExport(typeof(TrayModule))]
    public class TrayModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TrayModule"/> class.
        /// </summary>
        /// <param name="">
        /// The Tray service.
        /// </param>
        [ImportingConstructor]
        public TrayModule()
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