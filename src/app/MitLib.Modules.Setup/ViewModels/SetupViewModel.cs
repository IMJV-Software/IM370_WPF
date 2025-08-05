// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SetupViewMode.cs" company="">
//
// </copyright>
// <summary>
//   The Setup View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Setup.ViewModels
{
    using Microsoft.Practices.Prism;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Interfaces;
    using System;
    using System.ComponentModel.Composition;

    /// <summary>
    ///
    /// </summary>
    [Export]
    public class SetupViewMode : ViewModelBase, IActiveAware
    {
        #region Fields

        /// machine service
        /// </summary>
        private readonly IMachineService machineService;

        private bool m_isActive;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SetupViewMode"/> class.
        /// </summary>
        /// <param name="service">
        /// The service.
        /// </param>
        [ImportingConstructor]
        public SetupViewMode(IMachineService _machineService)
        {
            this.machineService = _machineService;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        public bool IsActive
        {
            get { return m_isActive; }
            set
            {
                m_isActive = value;
                if (!value)
                {
                    machineService.SendString(StringMessageConstData.MC_MAINTENANCEMODE_RESET);
                }
            }
        }

        public event EventHandler IsActiveChanged;

        #endregion Public Properties
    }
}