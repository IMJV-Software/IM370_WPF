// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WaferMapVMBase.cs" company="MIT">
// Copyright 2017 All Rights Reserved
// </copyright>
// <summary>
// Common Function for all View classes.
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 07-11-2017 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Helpers
{
    using Infrastructure.Data;
    using Infrastructure.IniFile;
    using Infrastructure.Views;
    using MitLib.Modules.Wafer.Data;
    using System.IO;
    using System.Windows.Media;
    using Utility.IniFiles;
    using System;
    using System.Collections.Specialized;

    /// <summary>
    /// Common function for ViewModel classes in this project.
    /// </summary>
    public class WaferMapVMBase : ViewModelBase
    {
        private IniFile m_configIni = new IniFile(IniConstData.CONFIG_INI);

        #region Constructor & Destructor

        /// <summary>
        /// Initializes a new instance of the <see cref="WaferMapVMBase"/> class.
        /// </summary>
        public WaferMapVMBase()
        {
        }

        #endregion Constructor & Destructor

        #region Public Methods

        /// <summary>
        /// The IsSaveMap
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public string IsSaveMap()
        {
            Microsoft.Win32.SaveFileDialog saveMapDg = new Microsoft.Win32.SaveFileDialog();
            bool bMapFBEnable = m_configIni.GetBool("Wafer Map", "MIt FB Map Enable", "TRUE", true);
            if (bMapFBEnable)
            {
                saveMapDg.Filter = "Map File|*.fbm";
            }
            else
            {
                saveMapDg.Filter = "Map File|*.map";
            }
            saveMapDg.Title = "Save Wafer Map";
            saveMapDg.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            saveMapDg.RestoreDirectory = true;

            var baSave = saveMapDg.ShowDialog();
            if (baSave.HasValue && baSave.Value)
            {
                MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder = Path.GetDirectoryName(saveMapDg.FileName);
                return saveMapDg.FileName;
            }
            else
                return null;
        }

        public string IsLoadMap()
        {
            string msg;
            var myDialog = new Microsoft.Win32.OpenFileDialog();
            myDialog.Filter = "Wafer Map Files(*.fbm)|*.fbm|Wafer Map Files(*.map)|*.map|Xml Files(*.xml)|*.xml|All Files(*.*)|*.*";
            myDialog.FilterIndex = 4;
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;
            myDialog.RestoreDirectory = true;
            myDialog.InitialDirectory = MitLib.Infrastructure.Properties.Settings.Default.WaferMapFolder;
            if (myDialog.ShowDialog() != true)
            {
                msg = String.Format("Please select the wafer map file to load!");
                MessageBoxView messagebox = new MessageBoxView(msg);
                messagebox.ShowDialog();
                return null;
            }
            return myDialog.FileName;
        }

        /// <summary>
        /// The SetDieInfoToDisplay
        /// </summary>
        /// <param name="dieInfo">The <see cref="DieBinInfo"/></param>
        /// <param name="is0BasedDieInfo">The <see cref="bool"/></param>
        /// <param name="isASCII">The <see cref="bool"/></param>
        /// <returns>The <see cref="string"/></returns>
        public string SetDieInfoToDisplay(DieBinInfo dieInfo, bool is0BasedDieInfo, bool isASCII)
        {
            string tooltipContent;
            if (dieInfo != null)
            {
                int row = is0BasedDieInfo ? dieInfo.VisualRow : (dieInfo.VisualRow + 1);
                int col = is0BasedDieInfo ? dieInfo.VisualCol : (dieInfo.VisualCol + 1);

                string bincode = (isASCII) ? dieInfo.BinCode.ToString() : ((int)dieInfo.BinCode).ToString();
                tooltipContent = String.Format("Row: {0}  Col: {1}  BinCode: {2}", row, col, bincode);
            }
            else
                tooltipContent = null;

            return tooltipContent;
        }
        #endregion Public Methods
    }

    public class BinCodeDatas : ViewModelBase
    {
        public SolidColorBrush BinColor
        {
            get { return GetValue(() => BinColor); }
            set { SetValue(() => BinColor, value); }
        }

        public string BinCode
        {
            get { return GetValue(() => BinCode); }
            set { SetValue(() => BinCode, value); }
        }

        public int BinCounter
        {
            get { return GetValue(() => BinCounter); }
            set { SetValue(() => BinCounter, value); }
        }

        public int InitialBinCounter
        {
            get { return GetValue(() => InitialBinCounter); }
            set { SetValue(() => InitialBinCounter, value); }
        }

        public BitVector32 IsPick
        {
            get { return GetValue(() => IsPick); }
            set { SetValue(() => IsPick, value); }
        }
    }

    /// <summary>
    /// Info for Initial Bin Counter
    /// </summary>
    public class BinCounterDatas : ViewModelBase
    {
        public string BinCode
        {
            get { return GetValue(() => BinCode); }
            set { SetValue(() => BinCode, value); }
        }

        public int InitialBinCounter
        {
            get { return GetValue(() => InitialBinCounter); }
            set { SetValue(() => InitialBinCounter, value); }
        }
    }
}