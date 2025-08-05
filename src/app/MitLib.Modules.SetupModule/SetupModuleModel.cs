// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupModuleModel.cs" company="">
//   
// </copyright>
// <summary>
//   The setup module.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.SetupModule
{
    using Microsoft.Practices.Prism.MefExtensions.Modularity;
    using Microsoft.Practices.Prism.Modularity;
    /// <summary>
    /// The setup module model
    /// </summary>
    [ModuleExport(typeof(SetupModuleModel))]
    public class SetupModuleModel : IModule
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
