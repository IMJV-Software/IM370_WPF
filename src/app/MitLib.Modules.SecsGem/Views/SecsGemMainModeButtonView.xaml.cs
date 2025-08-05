using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemMainModeButtonView.xaml.cs" company="">
//   
// </copyright>
// <summary>
//   Interaction logic for SecsGemMainModeButtonView.xaml
// </summary>
// -------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.SecsGem.Views
{
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;

    using Microsoft.Practices.Prism.Regions;

    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.SecsGem.ViewModels;
    /// <summary>
    /// Interaction logic for LogInMainView.xaml
    /// </summary>
    [Export("SecsGemMainModeButtonView")]
    [ViewExport(RegionName = RegionNames.MainModeButtonRegion)]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public partial class SecsGemMainModeButtonView
    {
        #region Constructors and Destructors
        /// <summary>
        /// #region Constructors and Destructors
        /// <summary>
        /// Initializes a new instance of the <see cref="LogInMainView" /> class.
        /// </summary>
        /// </summary>
        public SecsGemMainModeButtonView()
        {
            InitializeComponent();
        }
        #endregion

        #region Public Properties

        /// <summary>
        /// Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly", 
            Justification = "Needs to be a property to be composed by MEF")]
        public SescGemNavigationViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }

        #endregion
    }
}
