// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BinCodeColorView.cs" company="MIT">
//   
// </copyright>
// <summary>
//   The BinCodeColorView.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace MitLib.Modules.SetupSystem.Views
{
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Windows.Controls;

    using Microsoft.Practices.Prism.Regions;

    using MitLib.Infrastructure;
    using MitLib.Infrastructure.Behavior;
    using MitLib.Modules.SetupSystem.ViewModels;
    using System.Text.RegularExpressions;
    using System.Windows;
    using System.Windows.Input;
    using System;
    /// <summary>
    /// Interaction logic for VirtualHomeView.xaml
    /// </summary>
    [Export("BinCodeColorView")]
    [ViewExport(RegionName = RegionNames.SetupMainRegion)]
    [ViewSortHint("08")]
    public partial class BinCodeColorView : UserControl
    {
        public BinCodeColorView()
        {
            InitializeComponent();
        }

        #region Properties

        /// <summary>
        ///     Sets the view model.
        /// </summary>
        [Import]
        [SuppressMessage("Microsoft.Design", "CA1044:PropertiesShouldNotBeWriteOnly",
            Justification = "Needs to be a property to be composed by MEF")]
        private VirtualHomeViewModel ViewModel
        {
            set
            {
                this.DataContext = value;
            }
        }
        
        #endregion

    }
}
