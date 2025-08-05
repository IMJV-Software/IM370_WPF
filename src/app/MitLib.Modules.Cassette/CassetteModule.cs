// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CassetteModule.cs" company="MIT">
//   
// </copyright>
// <summary>
//   The CassetteModule.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Cassette
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.ComponentModel.Composition;

    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;


    /// <summary>
    /// The Tray Module
    /// </summary>
    [ModuleExport(typeof(CassetteModule))]
    public class CassetteModule : IModule
    {
         #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CassetteModule"/> class.
        /// </summary>
        /// <param name="">
        /// The Tray service.
        /// </param>
        [ImportingConstructor]
        public CassetteModule()
        {
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        #endregion
    }
}
