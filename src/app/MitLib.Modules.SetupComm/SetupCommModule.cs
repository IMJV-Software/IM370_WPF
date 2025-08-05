// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupCommModule.cs" company="">
//   
// </copyright>
// <summary>
//   The Setup Comm Module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.SetupComm
{

    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    /// <summary>
    /// The setup comm  module
    /// </summary>
    [ModuleExport(typeof(SetupCommModule))]
    public class SetupCommModule : IModule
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
