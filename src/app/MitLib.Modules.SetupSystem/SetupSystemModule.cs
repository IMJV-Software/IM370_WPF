// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SystemPageModule.cs" company="">
//   
// </copyright>
// <summary>
//   The System Page Module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem
{

    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;

    /// <summary>
    /// The setup System module
    /// </summary>
    [ModuleExport(typeof(SetupSystemModule))]
    public class SetupSystemModule : IModule
    {
        #region Public Methods and Operators

        /// <summary>
        ///     The initialize.
        /// </summary>
        public void Initialize()
        {
        }

        #endregion
    }
}
