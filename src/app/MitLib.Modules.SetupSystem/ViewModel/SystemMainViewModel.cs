// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SystemMainViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The System View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SetupSystem.ViewModels
{
    using InfrastructureModules.DataConstant;
    using Microsoft.Practices.Prism;
    using Microsoft.Practices.Prism.Commands;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Events;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Views;
    using MitLib.InfrastructureModules.Data;
    using MitLib.Utility.IniFiles;
    using MITUserAccounts;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Windows.Input;
    using MitLib.InfrastructureModules.DataRunId;

    /// <summary>
    ///
    /// </summary>
    [Export]
    public class SystemMainViewModel : ViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemeViewModel"/> class.
        /// </summary>

        [ImportingConstructor]
        public SystemMainViewModel()
        {
        }

        /// <summary>
        ///     Gets the header info.
        /// </summary>
        public string HeaderInfo
        {
            get
            {
                return SubSecurityLevelPage.Setup_System;
            }
        }
    }
}
