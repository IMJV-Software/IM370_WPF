// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OthersModule.cs" company="MIT">
//   
// </copyright>
// <summary>
//   The Others module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.Others
{
    using System.ComponentModel.Composition;

    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;

     /// <summary>
    /// The Others Module
    /// </summary>
    [ModuleExport(typeof(OthersModule))]
    public class OthersModule : IModule
    {
        #region Constructors and Destructors

        /// <summary>
        /// Others Module
        /// </summary>
        [ImportingConstructor]
        public OthersModule()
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
