// --------------------------------------------------------------------------------------------------------------------
// <copyright file="wafermapdatamgr.cs" company="MIT">
// Copyright 2017 All Rights Reserved
// </copyright>
// <summary>
//
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 08-11-2017 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Helpers
{
    using MitLib.Infrastructure.Enums.WaferMap;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Utilities;
    using MitLib.Infrastructure.Views;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Utility;
    using MitLib.Utility.IniFiles;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows;
    using System.Windows.Media;
    using System.Windows.Threading;
    using System.Collections.Specialized;
    using MitLib.InfrastructureModules.DataConstant;

    /// <summary>
    /// Defines the <see cref="WaferMapDataHelper" />
    /// </summary>
    public class ULTWaferMapDataHelper : INotifyPropertyChangedEx<object>
    {
        #region Fields & Constant

        #region Constant

        private const double m_DrawingDieGap = 0.05; //19Nov18 Add Die Gap For Better Looking on Wafer Map

        #endregion Constant

        #region Private Fields

        private WaferMapInfo m_waferMapInfo = new WaferMapInfo();

        private ObservableCollection<BinCodeColor> m_bincodemap;

        private ObservableCollection<MapInfoItem> m_mapInfoGrid;

        private ImageSource m_mapSource, m_subMapSource, m_ZoomedMapSource, m_mapSourceDisp;

        private WaferMapDrawingHelper m_mapDrawing = new WaferMapDrawingHelper();

        private Size m_ActualDieSize;

        private Tuple<int, int> m_1stDie;

        private DispatcherTimer m_blinkDieTimer = new DispatcherTimer();

        private int m_pkgMaxRow, m_pkgMaxCol;

        /// <summary>
        /// row and colum nmber of total rectangles to draw, could be the pkgMaxRow & pkgMaxCol, or map data size.
        /// </summary>
        private int m_rowsToDraw, m_colsToDraw;

        private Tuple<int, int> m_selectedRowCol = new Tuple<int, int>(0, 0);

        private DieBinInfo m_selectedValidDieInfo;

        private Tuple<int, int> m_subMapTopLeftRC = new Tuple<int, int>(0, 0);

        private Tuple<int, int> m_subMapCentValidRC = new Tuple<int, int>(0, 0);

        private int m_rotatedMapFileRows, m_rotatedMapFileCols;

        private int m_halfEdgeCols, m_halfEdgeRows;

        private int m_mapRotateDegree;

        private float m_halfRowsToDraw, m_halfColsToDraw, m_halfValidDieRows, m_halfValidDieCols;

        private double m_waferRadius;

        private string m_notifyMsg;

        private bool m_b1stDiePos = true;

        private bool m_isBlink;

        private bool m_1stClick;

        //private bool[] m_waferMapInfo.DefaultMap.PickBinModes = new bool[DefaultMap.MaxBinProxy];

        /// <summary>
        /// Config Flag: package data is based on pick orientation degree or not.
        /// </summary>
        private bool m_isBasedOnPickOri;

        private bool[][] m_validDiePos, m_validWaferArea;

        private bool m_bUseOversizeMapData;

        private bool m_bUseColorPool = true;

        private bool m_bShowEntireOversizeMap;

        private List<List<short>> m_matrixToDraw;

        private ObservableCollection<int> m_SelectedColList = new ObservableCollection<int>(), m_SelectedRowList = new ObservableCollection<int>();

        private Tuple<int, int> m_SelectedWaferRowColumn;

        private int m_ZoomedPerRowCount, m_ZoomedPerColCount;

        private bool[] m_VisFailDisplayList;

        private Dictionary<string, List<Tuple<int, int, string, int>>> ULTGroupChanges = new Dictionary<string, List<Tuple<int, int, string, int>>>();

        private List<string> m_ColorStringList = new List<string>();

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        public ULTWaferMapDataHelper()
        {
            InitTimer();
            ReadConfig();
        }

        #endregion Constructor & Destructor

        #region Public Properties

        //public List<Tuple<int, int, char>> EditedDieInfoList = new List<Tuple<int, int, char>>();

        public Tuple<int, int, int, int, short> EditedAdvBincode = new Tuple<int, int, int, int, short>(0, 0, 0, 0, (short)'0');

        public bool MapRowColUnmatched { private set; get; }

        public bool PkgMapOversize { private set; get; }

        public WaferMapInfo WaferMapInfo
        {
            private set { m_waferMapInfo = value; }
            get { return m_waferMapInfo; }
        }

        public MapEditMode EditMode { private get; set; }

        public BinCodeColor SelectedBinColor { private get; set; }

        public ObservableCollection<BinCodeColor> BinCodeMap
        {
            get { return m_bincodemap; }
            private set
            {
                var oldValue = m_bincodemap;
                m_bincodemap = value;
                string name = GenericUtility.GetMemberName(() => BinCodeMap);
                NotifyPropertyChanged(name, oldValue, m_bincodemap);

                if (m_bincodemap.ElementAtOrDefault(0) != null)
                    SelectedBinColor = m_bincodemap[0];

                GenerateColorCode(value);
            }
        }

        public ObservableCollection<BinCodeColor> DefaultBinCodeMap { get; set; }

        public ObservableCollection<MapInfoItem> MapInfoGridData
        {
            get { return m_mapInfoGrid; }
            set
            {
                m_mapInfoGrid = value;
                string name = GenericUtility.GetMemberName(() => MapInfoGridData);
                NotifyPropertyChanged(name, m_mapInfoGrid, m_mapInfoGrid);
            }
        }

        public ImageSource MapSource
        {
            get { return m_mapSource; }
            set
            {
                m_mapSource = value;
                string name = GenericUtility.GetMemberName(() => MapSource);
                NotifyPropertyChanged(name, m_mapSource, m_mapSource);
                MapSourceDisp = value;
            }
        }

        public ImageSource MapSourceDisp
        {
            get { return m_mapSourceDisp; }
            set
            {
                m_mapSourceDisp = value;
                string name = GenericUtility.GetMemberName(() => MapSourceDisp);
                NotifyPropertyChanged(name, m_mapSourceDisp, m_mapSourceDisp);
            }
        }

        public ImageSource SubMapSource
        {
            get { return m_subMapSource; }
            set
            {
                m_subMapSource = value;
                string name = GenericUtility.GetMemberName(() => SubMapSource);
                NotifyPropertyChanged(name, m_subMapSource, m_subMapSource);
            }
        }

        public bool IsDrawSubMap { private get; set; }

        public ImageSource ZoomedMapSource
        {
            get { return m_ZoomedMapSource; }
            set
            {
                m_ZoomedMapSource = value;
                string name = GenericUtility.GetMemberName(() => ZoomedMapSource);
                NotifyPropertyChanged(name, m_ZoomedMapSource, m_ZoomedMapSource);
            }
        }

        public int mapRotateDegree
        {
            get { return m_mapRotateDegree; }
            set
            {
                m_mapRotateDegree = value;
                string name = GenericUtility.GetMemberName(() => mapRotateDegree);
                NotifyPropertyChanged(name, m_mapRotateDegree, m_mapRotateDegree);
            }
        }

        public ObservableCollection<int> SelectedColList
        {
            get { return m_SelectedColList; }
            set
            {
                m_SelectedColList = value;
                string name = GenericUtility.GetMemberName(() => SelectedColList);
                NotifyPropertyChanged(name, m_SelectedColList, m_SelectedColList);
            }
        }

        public ObservableCollection<int> SelectedRowList
        {
            get { return m_SelectedRowList; }
            set
            {
                m_SelectedRowList = value;
                string name = GenericUtility.GetMemberName(() => SelectedRowList);
                NotifyPropertyChanged(name, m_SelectedRowList, m_SelectedRowList);
            }
        }

        public Tuple<int, int> SelectedWaferRowColumn
        {
            get { return m_SelectedWaferRowColumn; }
            set
            {
                m_SelectedWaferRowColumn = value;
                string name = GenericUtility.GetMemberName(() => SelectedWaferRowColumn);
                NotifyPropertyChanged(name, m_SelectedWaferRowColumn, m_SelectedWaferRowColumn);
            }
        }

        public bool[][] validDiePos
        {
            get { return m_validDiePos; }
            set
            {
                m_validDiePos = value;
                string name = GenericUtility.GetMemberName(() => validDiePos);
                NotifyPropertyChanged(name, m_validDiePos, m_validDiePos);
            }
        }

        public List<string> ColorStringList
        {
            get { return m_ColorStringList; }
            set { m_ColorStringList = value; }
        }

        #endregion Public Properties

        #region Private Methods

        private Tuple<int, int, short> GetValidDieInfo(int row, int col, short binCode)
        {
            Tuple<int, int> validRowCol;
            validRowCol = MapDataNDrawingDataConverter(new Tuple<int, int>(row, col), false);
            return new Tuple<int, int, short>(validRowCol.Item1, validRowCol.Item2, binCode);
        }

        /// <summary>
        /// Read PackageInfoDto data and assign to WaferMapInfo based on needs.
        /// </summary>
        /// <param name="pkg"></param>
        private bool SetWaferInfoFromSelectedPkg(DefaultMap defaultMap)
        {
            m_waferMapInfo.MapData.device.wafersize = defaultMap.WaferSize;
            m_waferMapInfo.DefaultMap.WaferEdgeClearance = defaultMap.WaferEdgeClearance;
            m_waferMapInfo.MapData.NotchOrientation = (int)defaultMap.NotchOrientation;
            m_waferMapInfo.DefaultMap.PickBinModes = defaultMap.PickBinModes;
            m_waferRadius = (m_waferMapInfo.MapData.device.wafersize - 2 * m_waferMapInfo.DefaultMap.WaferEdgeClearance) / 2;

            if (!m_isBasedOnPickOri && (m_waferMapInfo.MapData.NotchOrientation == 90 || m_waferMapInfo.MapData.NotchOrientation == 270))
            {
                SwitchParameterValue(defaultMap.Rows, defaultMap.Cols);
                SwitchParameterValue(defaultMap.DieSizeX, defaultMap.DieSizeY);
            }

            //correct pkg row & col and get maximum pkg row & col
            if (!ResetRowColIfOversize(defaultMap))
                return false;

            m_waferMapInfo.DefaultMap.DieGapX = defaultMap.DieGapX;
            m_waferMapInfo.DefaultMap.DieGapY = defaultMap.DieGapY;
            m_waferMapInfo.DefaultMap.Rows = defaultMap.Rows;
            m_waferMapInfo.DefaultMap.Cols = defaultMap.Cols;

            //set bin categoty list and bin counters
            if (!SetBinCategoryNInitBinCounter(defaultMap.PickBinCodes))
                return false;

            m_rowsToDraw = m_pkgMaxRow;
            m_colsToDraw = m_pkgMaxCol;
            m_waferMapInfo.MapData.device.rows = m_waferMapInfo.DefaultMap.Rows;
            m_waferMapInfo.MapData.device.columns = m_waferMapInfo.DefaultMap.Cols;
            return true;
        }

        private bool ResetRowColIfOversize(DefaultMap drawData)
        {
            double radiusPower2 = Math.Pow(m_waferRadius, 2);
            m_pkgMaxRow = Convert.ToInt32(m_waferRadius * 2 / drawData.DieSizeY + m_DrawingDieGap); //19Nov18 Add Die Gap For Better Looking on Wafer Map
            m_pkgMaxCol = Convert.ToInt32(m_waferRadius * 2 / drawData.DieSizeX + m_DrawingDieGap); //19Nov18 Add Die Gap For Better Looking on Wafer Map

            if (m_pkgMaxCol <= 0 || m_pkgMaxRow <= 0)
                return false;

            PkgMapOversize = true;
            if (drawData.Rows > m_pkgMaxRow)
                m_notifyMsg = "Too many Rows created. Only valid Rows displayed!";
            else if (drawData.Cols > m_pkgMaxCol)
                m_notifyMsg = "Too many Columns created. Only valid Columns displayed!";
            else if (drawData.Rows > m_pkgMaxRow || drawData.Cols > m_pkgMaxCol)
                m_notifyMsg = "Too many Rows and Columns created. Only valid Rows and Columns displayed!";
            else
            {
                m_notifyMsg = string.Empty;
                PkgMapOversize = false;
            }

            if (PkgMapOversize)
            {
                drawData.Rows = m_pkgMaxRow;
                drawData.Cols = m_pkgMaxCol;
            }
            return true;
        }

        /// <summary>
        /// The ResetRowColIfOversize
        /// </summary>
        /// <param name="pkg">The <see cref="PackageInfoDto"/></param>
        /// <returns>The <see cref="bool"/></returns>
        //private bool ResetRowColIfOversize(PackageInfoDto pkg)
        //{
        //    double radiusPower2 = Math.Pow(m_waferRadius, 2);
        //    m_pkgMaxRow = (int)((Math.Sqrt(radiusPower2 - Math.Pow(pkg.DieSizeX / 2, 2)) * 2 + pkg.DieGapX) / (pkg.DieSizeY + pkg.DieGapY));
        //    m_pkgMaxCol = (int)((Math.Sqrt(radiusPower2 - Math.Pow(pkg.DieSizeY / 2, 2)) * 2 + pkg.DieGapY) / (pkg.DieSizeX + pkg.DieGapX));

        //    if (m_pkgMaxCol <= 0 || m_pkgMaxRow <= 0)
        //        return false;

        //    PkgMapOversize = true;
        //    if (pkg.NumofWaferRow > m_pkgMaxRow)
        //        m_notifyMsg = "Too many Rows created. Only valid Rows displayed!";
        //    else if (pkg.NumofWaferCol > m_pkgMaxCol)
        //        m_notifyMsg = "Too many Columns created. Only valid Columns displayed!";
        //    else if (pkg.NumofWaferRow > m_pkgMaxRow || pkg.NumofWaferCol > m_pkgMaxCol)
        //        m_notifyMsg = "Too many Rows and Columns created. Only valid Rows and Columns displayed!";
        //    else
        //    {
        //        m_notifyMsg = string.Empty;
        //        PkgMapOversize = false;
        //    }

        //    if (PkgMapOversize)
        //    {
        //        pkg.NumofWaferRow = m_pkgMaxRow;
        //        pkg.NumofWaferCol = m_pkgMaxCol;
        //    }
        //    return true;
        //}

        /// <summary>
        /// The SetBinCounter
        /// </summary>
        private void SetBinCounter()
        {
            short bin;

            //reset counter to 0
            foreach (short bincode in m_waferMapInfo.SelectedBinCounters.Keys.ToList())
                m_waferMapInfo.SelectedBinCounters[bincode] = 0;

            for (int row = 0; row < m_rowsToDraw; row++)
            {
                for (int col = 0; col < m_colsToDraw; col++)
                {
                    bin = m_matrixToDraw[row][col];
                    if (m_waferMapInfo.SelectedBinCounters.ContainsKey(bin) && m_validDiePos[row][col])
                        m_waferMapInfo.SelectedBinCounters[bin]++;
                }
            }

            //update palette counter of BinCodeMap
            foreach (BinCodeColor codeColor in m_bincodemap)
            {
                codeColor.BinCounter = m_waferMapInfo.SelectedBinCounters[codeColor.BinCode];
            }

            //update total good die
            UpdateTotalGoodDie(m_bincodemap.ToList(), m_waferMapInfo.DefaultMap.PickBinModes);
        }

        /// <summary>
        /// The SetDrawingPosValidity
        /// </summary>
        private void SetDrawingPosValidity()
        {
            double halfColsX, halfRowsY;
            double x1, x2, y1, y2, xToCenter, yToCenter;
            int fakeRows, fakeCols;
            int rows, cols;
            bool isWaferArea;
            double dDieGapX, dDieGapY;
            bool[][] temp_validDiePos;

            // Use zero gap to allow drawing till wafer edges
            bool bDieGapAlways03 = false;

            if (bDieGapAlways03) //19Nov18 Add Die Gap For Better Looking on Wafer Map
            {
                dDieGapX = m_DrawingDieGap;
                dDieGapY = m_DrawingDieGap;
            }
            else
            {
                dDieGapX = m_waferMapInfo.DefaultMap.DieGapX;
                dDieGapY = m_waferMapInfo.DefaultMap.DieGapY;
            }

            //init array
            //m_validDiePos = new bool[m_rowsToDraw][];
            temp_validDiePos = new bool[m_rowsToDraw][];
            m_validWaferArea = new bool[m_rowsToDraw][];

            m_halfValidDieRows = m_waferMapInfo.MapData.device.rows / 2 + ((m_waferMapInfo.MapData.device.rows % 2 == 0) ? 0 : (float)0.5);
            m_halfValidDieCols = m_waferMapInfo.MapData.device.columns / 2 + ((m_waferMapInfo.MapData.device.columns % 2 == 0) ? 0 : (float)0.5);

            m_halfRowsToDraw = m_rowsToDraw / 2 + ((m_rowsToDraw % 2 == 0) ? 0 : (float)0.5);
            m_halfColsToDraw = m_colsToDraw / 2 + ((m_colsToDraw % 2 == 0) ? 0 : (float)0.5);

            halfColsX = (m_colsToDraw * (m_waferMapInfo.MapData.device.devicesizeX + dDieGapX) - dDieGapX) / 2;
            halfRowsY = (m_rowsToDraw * (m_waferMapInfo.MapData.device.devicesizeY + dDieGapY) - dDieGapY) / 2;

            fakeRows = ((m_rowsToDraw - m_waferMapInfo.MapData.device.rows) % 2 == 0) ? m_rowsToDraw : m_rowsToDraw - 1;
            fakeCols = ((m_colsToDraw - m_waferMapInfo.MapData.device.columns) % 2 == 0) ? m_colsToDraw : m_colsToDraw - 1;
            m_halfEdgeRows = (fakeRows - m_waferMapInfo.MapData.device.rows) / 2;
            m_halfEdgeCols = (fakeCols - m_waferMapInfo.MapData.device.columns) / 2;

            for (int row = 0; row < m_rowsToDraw; row++)
            {
                //m_validDiePos[row] = new bool[m_colsToDraw];
                temp_validDiePos[row] = new bool[m_colsToDraw];
                m_validWaferArea[row] = new bool[m_colsToDraw];

                for (int col = 0; col < m_colsToDraw; col++)
                {
                    x1 = Math.Abs(col * (m_waferMapInfo.MapData.device.devicesizeX + dDieGapX) - halfColsX);
                    x2 = Math.Abs(col * (m_waferMapInfo.MapData.device.devicesizeX + dDieGapX) + m_waferMapInfo.MapData.device.devicesizeX - halfColsX);
                    y1 = Math.Abs(row * (m_waferMapInfo.MapData.device.devicesizeY + dDieGapY) - halfRowsY);
                    y2 = Math.Abs(row * (m_waferMapInfo.MapData.device.devicesizeY + dDieGapY) + m_waferMapInfo.MapData.device.devicesizeY - halfRowsY);
                    xToCenter = (x1 > x2) ? x1 : x2;
                    yToCenter = (y1 > y2) ? y1 : y2;
                    if (m_bUseOversizeMapData)
                        isWaferArea = (m_matrixToDraw[row][col] != WaferMapInfo.NonWaferCode) ? true : false;
                    else
                        isWaferArea = ((Math.Pow(xToCenter, 2.0) + Math.Pow(yToCenter, 2.0)) <= Math.Pow(m_waferRadius, 2.0)) ? true : false;

                    rows = row + 1; cols = col + 1;
                    if (isWaferArea)
                    {
                        //if (cols < fakeCols / 2 && cols > m_halfEdgeCols || cols >= fakeCols / 2 && (fakeCols - cols) >= m_halfEdgeCols)
                        //{
                        //    if (rows < fakeRows / 2 && rows > m_halfEdgeRows || rows >= fakeRows / 2 && (fakeRows - rows) >= m_halfEdgeRows)
                        //    {
                        //        double el_x1 = Math.Abs(cols * (m_waferMapInfo.MapData.device.devicesizeX + dDieGapX) - halfColsX);
                        //        double el_x2 = Math.Abs(cols * (m_waferMapInfo.MapData.device.devicesizeX + dDieGapX) + m_waferMapInfo.MapData.device.devicesizeX - halfColsX);
                        //        double el_y1 = Math.Abs(rows * (m_waferMapInfo.MapData.device.devicesizeY + dDieGapY) - halfRowsY);
                        //        double el_y2 = Math.Abs(rows * (m_waferMapInfo.MapData.device.devicesizeY + dDieGapY) + m_waferMapInfo.MapData.device.devicesizeY - halfRowsY);
                        //        double el_xToCenter = (el_x1 > el_x2) ? el_x1 : el_x2;
                        //        double el_yToCenter = (el_y1 > el_y2) ? el_y1 : el_y2;
                        //        if (Math.Pow(el_xToCenter, 2) / Math.Pow(m_halfValidDieCols * WaferMapInfo.MapData.device.devicesizeX, 2)
                        //            + Math.Pow(el_yToCenter, 2) / Math.Pow(m_halfValidDieRows * WaferMapInfo.MapData.device.devicesizeY, 2) <= 1)
                        //            //m_validDiePos[row][col] = true;
                        //            temp_validDiePos[row][col] = true;
                        //        else
                        //            temp_validDiePos[row][col] = false;
                        //    }
                        //    else
                        //        //m_validDiePos[row][col] = false;
                        //        temp_validDiePos[row][col] = false;
                        //}
                        //else
                        //    //m_validDiePos[row][col] = false;
                        //    temp_validDiePos[row][col] = false;
                        if (cols < fakeCols / 2 && cols > m_halfEdgeCols || cols >= fakeCols / 2 && (fakeCols - cols) >= m_halfEdgeCols)
                        {
                            if (rows < fakeRows / 2 && rows > m_halfEdgeRows || rows >= fakeRows / 2 && (fakeRows - rows) >= m_halfEdgeRows)
                                //m_validDiePos[row][col] = true;
                                temp_validDiePos[row][col] = true;
                            else
                                //m_validDiePos[row][col] = false;
                                temp_validDiePos[row][col] = false;
                        }
                        else
                            //m_validDiePos[row][col] = false;
                            temp_validDiePos[row][col] = false;
                    }
                    m_validWaferArea[row][col] = isWaferArea;
                }

                validDiePos = temp_validDiePos;
            }
        }

        /// <summary>
        /// The EditMapBinCodeMatrix
        /// </summary>
        /// <param name="binCode">The <see cref="char"/></param>
        /// <param name="rowCol">The <see cref="Tuple{int, int}"/></param>
        /// <param name="binMatrix">The <see cref="List{List{char}}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        private bool EditBatchOfDies(short binCode, Tuple<int, int> rowCol, List<List<short>> binMatrix)
        {
            if (!m_validDiePos[rowCol.Item1][rowCol.Item2])
                return false;

            //EditedDieInfoList.Clear();

            Tuple<int, int> startRC, endRC;
            short newBinCode, oldBinCode;

            //get start die position and end die position
            switch (EditMode)
            {
                case MapEditMode.SingleSet:
                case MapEditMode.SingleReset:
                    startRC = endRC = rowCol;
                    break;

                case MapEditMode.GroupSet:
                case MapEditMode.GroupReset:
                    if (m_b1stDiePos)
                    {
                        m_1stDie = startRC = endRC = rowCol;
                        m_b1stDiePos = false;
                    }
                    else
                    {
                        int minR = Math.Min(m_1stDie.Item1, rowCol.Item1);
                        int maxR = Math.Max(m_1stDie.Item1, rowCol.Item1);
                        int minC = Math.Min(m_1stDie.Item2, rowCol.Item2);
                        int maxC = Math.Max(m_1stDie.Item2, rowCol.Item2);

                        startRC = new Tuple<int, int>(minR, minC);
                        endRC = new Tuple<int, int>(maxR, maxC);
                        m_b1stDiePos = true;
                    }
                    break;

                case MapEditMode.LastUnitSet:
                case MapEditMode.LastUnitReset:
                    startRC = rowCol;
                    endRC = new Tuple<int, int>(m_rowsToDraw - 1, m_colsToDraw - 1);
                    break;

                default:
                    startRC = endRC = new Tuple<int, int>(0, 0);
                    break;
            }

            //get bincode to update
            switch (EditMode)
            {
                case MapEditMode.SingleReset:
                case MapEditMode.GroupReset:
                case MapEditMode.LastUnitReset:
                    newBinCode = m_waferMapInfo.MapData.device.nullbin;
                    break;

                case MapEditMode.SingleSet:
                case MapEditMode.GroupSet:
                case MapEditMode.LastUnitSet:
                    newBinCode = binCode;
                    break;

                default:
                    newBinCode = WaferMapInfo.EmptyCode;
                    break;
            }

            //update dies
            for (int r = startRC.Item1; r <= endRC.Item1; r++)
            {
                for (int c = startRC.Item2; c <= endRC.Item2; c++)
                {
                    if (m_validDiePos[r][c])
                    {
                        oldBinCode = binMatrix[r][c];
                        binMatrix[r][c] = newBinCode;
                        UpdateBinCodeCounterNTotalGoodDie(newBinCode, oldBinCode);

                        // this method is slow
                        //EditedDieInfoList.Add(GetValidDieInfo(r, c, newBinCode));
                    }
                }

                if (EditMode == MapEditMode.LastUnitSet || EditMode == MapEditMode.LastUnitReset)
                {
                    int startRow = startRC.Item1;
                    startRC = new Tuple<int, int>(startRow, 0);
                }
            }
            // revise to use new design (just set 1st and last point)
            startRC = MapDataNDrawingDataConverter(new Tuple<int, int>(startRC.Item1, startRC.Item2), false);
            endRC = MapDataNDrawingDataConverter(new Tuple<int, int>(endRC.Item1, endRC.Item2), false);
            EditedAdvBincode = new Tuple<int, int, int, int, short>(startRC.Item1, startRC.Item2, endRC.Item1, endRC.Item2, newBinCode);

            SetBinCounter();
            return true;
        }

        /// <summary>
        /// The GenerateRotatedWaferInfoData
        /// </summary>
        /// <param name="mapDataRow">The <see cref="int"/></param>
        /// <param name="mapDataCol">The <see cref="int"/></param>
        /// <param name="nullBinCode">The <see cref="char"/></param>
        private void GenerateRotatedWaferInfoData(int mapDataRow, int mapDataCol)
        {
            //check if mapdata size exceeds pkg maximum row&col
            bool isColExceeded = mapDataCol > m_pkgMaxCol;
            bool isRolExceeded = mapDataRow > m_pkgMaxRow;
            bool isOversize = (isColExceeded || isRolExceeded) ? true : false;

            //draw the entire oversize mapdata or only the valid pkg area
            m_bUseOversizeMapData = (m_bShowEntireOversizeMap) ? true : isOversize;

            if (m_bUseOversizeMapData)
            {
                m_rowsToDraw = mapDataRow;
                m_colsToDraw = mapDataCol;
            }
            else
            {
                string oversizeItem;
                if (isColExceeded && isRolExceeded)
                    oversizeItem = "ROWs and COLs";
                else if (isColExceeded)
                    oversizeItem = "COLs";
                else if (isRolExceeded)
                    oversizeItem = "ROWs";
                else
                    oversizeItem = null;
                if (oversizeItem != null)
                {
                    MessageBoxView msgBox = new MessageBoxView(string.Format("Too Many {0} Created! Only Valid Area Would Display.", oversizeItem));
                    msgBox.ShowDialog();
                }

                //reset with pkg data in case the lase unmatched map size limits current map data
                m_rowsToDraw = m_pkgMaxRow;
                m_colsToDraw = m_pkgMaxCol;
            }

            if (isOversize)
                m_bUseOversizeMapData = m_bShowEntireOversizeMap;

            //redefine valid die position based on configuration
            MapRowColUnmatched = ((mapDataRow != m_waferMapInfo.DefaultMap.Rows || mapDataCol != m_waferMapInfo.DefaultMap.Cols)) ? true : false;
            if (MapRowColUnmatched)
            {
                m_waferMapInfo.MapData.device.rows = (m_bUseOversizeMapData) ? mapDataRow : Math.Min(m_pkgMaxRow, mapDataRow);
                m_waferMapInfo.MapData.device.columns = (m_bUseOversizeMapData) ? mapDataCol : Math.Min(m_pkgMaxCol, mapDataCol);
            }
            else
            {
                //reset with pkg data in case the lase unmatched map size limits current map data
                m_waferMapInfo.MapData.device.rows = m_waferMapInfo.DefaultMap.Rows;
                m_waferMapInfo.MapData.device.columns = m_waferMapInfo.DefaultMap.Cols;
            }

            //reassign wafer map info with map file data
            m_rotatedMapFileRows = mapDataRow;
            m_rotatedMapFileCols = mapDataCol;
        }

        /// <summary>
        /// Generate bincode matrix to draw, in which the data collection is a combination of map data and wafer info in package setting.
        /// </summary>
        /// <param name="mergeFromMapFileData">The <see cref="bool"/></param>
        /// <param name="bincode">The selected bincode to generate mapBincodeMatrix.</param>
        private void GenerateBinCodeMatrixForDrawing(bool mergeFromMapFileData, short bincode = WaferMapInfo.NonWaferCode)
        {
            short code;
            List<List<short>> binCodeMatrix = new List<List<short>>();
            int bcRow, bcCol;
            int rowOffset, colOffset;
            rowOffset = mergeFromMapFileData ? (m_rowsToDraw - m_rotatedMapFileRows) / 2 : 0;
            colOffset = mergeFromMapFileData ? (m_colsToDraw - m_rotatedMapFileCols) / 2 : 0;

            for (int row = 0; row < m_rowsToDraw; row++)
            {
                binCodeMatrix.Add(new List<short>());
                for (int col = 0; col < m_colsToDraw; col++)
                {
                    if (!m_validWaferArea[row][col])
                        code = WaferMapInfo.NonWaferCode;
                    else if (!m_validDiePos[row][col])
                        code = WaferMapInfo.EmptyCode;
                    else
                    {
                        if (mergeFromMapFileData)
                        {
                            bcRow = row - rowOffset;
                            bcCol = col - colOffset;
                            if ((bcRow >= 0 && bcCol >= 0))
                                code = m_matrixToDraw[bcRow][bcCol];
                            else
                                code = WaferMapInfo.EmptyCode;
                        }
                        else
                            code = bincode;
                    }

                    binCodeMatrix[row].Add(code);
                }
            }
            m_matrixToDraw = binCodeMatrix;
            ExtractMapFileData(); //for initial map data to save.
        }

        /// <summary>
        /// The RotateBinCodeMatrix
        /// </summary>
        /// <param name="orgMatrix">The <see cref="List{List{char}}"/></param>
        /// <param name="rotateToDisplay">The <see cref="bool"/></param>
        /// <returns>The <see cref="List{List{char}}"/></returns>
        private List<List<short>> RotateBinCodeMatrix(List<List<short>> orgMatrix, bool rotateToDisplay)
        {
            int row = 0, col = 0;
            int rotateDegree;

            row = orgMatrix.Count();
            col = orgMatrix[0].Count();
            rotateDegree = rotateToDisplay ? m_mapRotateDegree : ((360 - m_mapRotateDegree) % 360);

            //rotate old bincode to create new 1D bincode array
            short[] oldArray1D = orgMatrix.Select(Enumerable.ToArray).ToArray().SelectMany(item => item).ToArray();
            short[] newArray1D = new short[row * col];

            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < col; c++)
                {
                    switch (rotateDegree)
                    {
                        case (int)WaferOrientation.Degree_0:
                            newArray1D[r * col + c] = oldArray1D[r * col + c];
                            break;

                        case (int)WaferOrientation.Degree_180:
                            newArray1D[r * col + c] = oldArray1D[(row - 1 - r) * col + (col - 1 - c)];
                            break;

                        case (int)WaferOrientation.Degree_90:
                            newArray1D[c * row + (row - r - 1)] = oldArray1D[r * col + c];
                            break;

                        case (int)WaferOrientation.Degree_270:
                            newArray1D[(col - c - 1) * row + r] = oldArray1D[r * col + c];
                            break;
                    }
                }
            }

            switch (rotateDegree)
            {
                case (int)WaferOrientation.Degree_0:
                case (int)WaferOrientation.Degree_180:
                    break;

                case (int)WaferOrientation.Degree_90:
                case (int)WaferOrientation.Degree_270:
                    int temp = col;
                    col = row;
                    row = temp;
                    break;
            }

            //convert new 1D array back to 2D list data type
            short[][] newArray = new short[row][];
            for (int i = 0; i < row; i++)
                newArray[i] = new short[col];

            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < col; c++)
                    newArray[r][c] = newArray1D[r * col + c];
            }

            //map bincode matrix
            List<List<short>> rotatedMatrix = newArray.Select(a => a.ToList()).ToList();
            return rotatedMatrix;
        }

        /// <summary>
        /// Generate 'bin category' and 'bin counter' information from pkgInfo only. For packageSetting, cannot read from manually loaded mapfile.
        /// </summary>
        /// <param name="binConversion">bincode conversion string information from package</param>
        private bool SetBinCategoryNInitBinCounter(List<short> pickBinCodes)
        {
            SortedList<short, int> counter = new SortedList<short, int>();
            short[] binCategory;

            try
            {
                if (pickBinCodes.Any())
                {
                    binCategory = pickBinCodes.ToArray();

                    for (int i = 0; i < binCategory.Length; i++)
                        counter.Add(binCategory[i], 0);

                    m_waferMapInfo.DefaultMap.PickBinCodes = pickBinCodes;
                    m_waferMapInfo.SelectedBinCounters = counter;
                }
                else
                    return false;

                //set palette
                List<BinCodeColor> colorMap = new List<BinCodeColor>();
                int number = Math.Min(binCategory.Length, DefaultMap.MaxBinProxy);
                for (int i = 0; i < number; i++)
                    colorMap.Add(new BinCodeColor(DrawingInfo.ColorPool[i], binCategory[i], counter[binCategory[i]], new BitVector32(m_waferMapInfo.DefaultMap.PickBinModes[i])));
                DefaultBinCodeMap = BinCodeMap = new ObservableCollection<BinCodeColor>(colorMap);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Package Bin Code conversion exception: " + ex.ToString());
                this.Log().ErrorFormat("Package Bin Code conversion exception: " + ex.ToString());

                return false;
            }
        }

        /// <summary>
        /// Update Bin Counters and Total Good Die info based on edit operation and pick-up status.
        /// </summary>
        /// <param name="newBinCode"></param>
        /// <param name="oldBinCode"></param>
        private void UpdateBinCodeCounterNTotalGoodDie(short newBinCode, short oldBinCode)
        {
            if (newBinCode == oldBinCode)
                return;

            for (int i = 0; i < m_bincodemap.Count; i++)
            {
                if (m_bincodemap[i].BinCode == oldBinCode)
                    m_bincodemap[i].BinCounter--;
                else if (m_bincodemap[i].BinCode == newBinCode)
                    m_bincodemap[i].BinCounter++;
            }
            UpdateTotalGoodDie(m_bincodemap.ToList(), m_waferMapInfo.DefaultMap.PickBinModes);
        }

        /// <summary>
        /// Init map info grid and update basic wafer map data.
        /// </summary>
        /// <param name="mapInfo"></param>
        private void UpdateMapInfoGridData()
        {
            List<MapInfoItem> mapInfoGridList = new List<MapInfoItem>();
            List<string> waferInfoItemValues = new List<string>();
            string blankValue = "--";

            //the sequence to add itemVlue must follow WaferInfoGridItems.WaferInfoItemNames content sequence.
            waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.MapData.device.wafersize)) ? blankValue : m_waferMapInfo.MapData.device.wafersize.ToString());
            waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.DefaultMap.WaferEdgeClearance)) ? blankValue : m_waferMapInfo.DefaultMap.WaferEdgeClearance.ToString());
            waferInfoItemValues.Add(m_waferMapInfo.RefDieDirection.ToString());
            waferInfoItemValues.Add((m_waferMapInfo.MapData.device.rows == new int()) ? blankValue : m_waferMapInfo.MapData.device.rows.ToString());
            waferInfoItemValues.Add((m_waferMapInfo.MapData.device.columns == new int()) ? blankValue : m_waferMapInfo.MapData.device.columns.ToString());
            /*  waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.MapData.device.devicesizeX) || MapRowColUnmatched) ? blankValue : m_waferMapInfo.MapData.device.devicesizeX.ToString());
              waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.MapData.device.devicesizeY) || MapRowColUnmatched) ? blankValue : m_waferMapInfo.MapData.device.devicesizeY.ToString());
              waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.DefaultMap.DieGapX) || MapRowColUnmatched) ? blankValue : m_waferMapInfo.DefaultMap.DieGapX.ToString());
              waferInfoItemValues.Add((double.IsNaN(m_waferMapInfo.DefaultMap.DieGapY) || MapRowColUnmatched) ? blankValue : m_waferMapInfo.DefaultMap.DieGapY.ToString());*/
            waferInfoItemValues.Add(m_waferMapInfo.MapData.device.devicesizeX.ToString());
            waferInfoItemValues.Add(m_waferMapInfo.MapData.device.devicesizeY.ToString());
            waferInfoItemValues.Add(m_waferMapInfo.DefaultMap.DieGapX.ToString());
            waferInfoItemValues.Add(m_waferMapInfo.DefaultMap.DieGapY.ToString());
            waferInfoItemValues.Add(m_waferMapInfo.DrawMapData.WaferRotateDegree.ToString());//NOTE: display pkgNotchOri, but not mapFile.RotAngle value
            waferInfoItemValues.Add(blankValue);
            waferInfoItemValues.Add(blankValue);
            waferInfoItemValues.Add(blankValue);
            waferInfoItemValues.Add(blankValue);

            //these two list should have same length.
            int itemNum = Math.Min(waferInfoItemValues.Count(), WaferInfoGridItems.WaferInfoItemNames.Count());
            for (int i = 0; i < itemNum; i++)
                mapInfoGridList.Add(new MapInfoItem(WaferInfoGridItems.WaferInfoItemNames[i], waferInfoItemValues[i]));

            MapInfoGridData = new ObservableCollection<MapInfoItem>(mapInfoGridList);
        }

        /// <summary>
        /// The UpdateMapInfoGridItem
        /// </summary>
        /// <param name="newItems">The <see cref="List{MapInfoItem}"/></param>
        private void UpdateMapInfoGridItem(List<MapInfoItem> newItems)
        {
            if (!m_mapInfoGrid.Any())
                return;

            foreach (MapInfoItem item in newItems)
                m_mapInfoGrid.FirstOrDefault(i => i.ItemName == item.ItemName).ItemValue = item.ItemValue;
        }

        /// <summary>
        /// The InitTimer
        /// </summary>
        private void InitTimer()
        {
            m_blinkDieTimer.Interval = TimeSpan.FromMilliseconds(300);
            m_blinkDieTimer.Tick += BlinkDieTimer_Elapsed;
        }

        /// <summary>
        /// The BlinkDieTimer_Elapsed
        /// </summary>
        /// <param name="sender">The <see cref="object"/></param>
        /// <param name="e">The <see cref="EventArgs"/></param>
        private void BlinkDieTimer_Elapsed(object sender, EventArgs e)
        {
            m_isBlink = !m_isBlink;
            //MapSource = m_mapDrawing.BlinkDie(m_isBlink);
        }

        /// <summary>
        /// The UpdateTotalGoodDie
        /// </summary>
        /// <param name="codeCounters">The <see cref="List{BinCodeColor}"/></param>
        /// <param name="isPickBin">The <see cref="bool[]"/></param>
        private void UpdateTotalGoodDie(List<BinCodeColor> codeCounters, List<BitVector32> isPickBin)
        {
            int totalGoodDie = 0;

            int num = Math.Min(codeCounters.Count(), isPickBin.Count);
            for (int i = 0; i < num; i++)
            {
                if (isPickBin[i][ModuleDataConstant.BIN_MASK]) // 
                    totalGoodDie += codeCounters[i].BinCounter;
            }
            m_mapInfoGrid.FirstOrDefault(i => i.ItemName == WaferInfoGridItems.TotleGoodDie).ItemValue = totalGoodDie.ToString();
        }

        /// <summary>
        /// The DrawSubMapImg
        /// </summary>
        private void DrawSubMapImg()
        {
            bool[][] subValidDiePos;
            List<List<short>> subMapData;

            subMapData = RetrieveSubImgInfo(out subValidDiePos);
            //if (subMapData != null && subValidDiePos != null)
            //    SubMapSource = m_mapDrawing.DrawSubMapImg(subMapData, subValidDiePos, m_mapRotateDegree);
        }

        /// <summary>
        /// The RetrieveSubImgInfo
        /// </summary>
        /// <param name="subValidPos">The <see cref="bool[][]"/></param>
        /// <returns>The <see cref="List{List{char}}"/></returns>
        private List<List<short>> RetrieveSubImgInfo(out bool[][] subValidPos)
        {
            List<List<short>> subMapData = new List<List<short>>();
            try
            {
                //get sub map center row col based on whole map data
                int centerRow, centerCol;
                int tlRow, tlCol;
                if (m_selectedRowCol.Item1 + SubMapInfo.HalfRows > m_rowsToDraw - 1)
                    centerRow = m_rowsToDraw - SubMapInfo.HalfRows - 1;
                else if (m_selectedRowCol.Item1 - SubMapInfo.HalfRows - 1 < 0)
                    centerRow = SubMapInfo.HalfRows;
                else
                    centerRow = m_selectedRowCol.Item1;

                if (m_selectedRowCol.Item2 + SubMapInfo.HalfCols > m_colsToDraw - 1)
                    centerCol = m_colsToDraw - SubMapInfo.HalfCols - 1;
                else if (m_selectedRowCol.Item2 - SubMapInfo.HalfCols - 1 < 0)
                    centerCol = SubMapInfo.HalfCols;
                else
                    centerCol = m_selectedRowCol.Item2;

                tlRow = centerRow - SubMapInfo.HalfRows;
                tlCol = centerCol - SubMapInfo.HalfCols;

                int row, col;
                subValidPos = new bool[SubMapInfo.Rows][];
                for (int r = 0; r < SubMapInfo.Rows; r++)
                {
                    subMapData.Add(new List<short>());
                    subValidPos[r] = new bool[SubMapInfo.Cols];
                    for (int c = 0; c < SubMapInfo.Cols; c++)
                    {
                        row = tlRow + r;
                        col = tlCol + c;
                        subValidPos[r][c] = m_validDiePos[row][col];
                        subMapData[r].Add(m_matrixToDraw[row][col]);
                    }
                }

                //generate needed data for die infomation in subMap
                m_subMapTopLeftRC = new Tuple<int, int>(tlRow, tlCol);
                m_subMapCentValidRC = MapDataNDrawingDataConverter(new Tuple<int, int>(centerRow, centerCol), false);

                return subMapData;
            }
            catch
            {
                subValidPos = null;
                return null;
            }
        }

        /// <summary>
        /// The DrawMapAndSubMap
        /// </summary>
        /// <param name="isNewMapLoaded">To indicate if draw the newly loaded map data</param>
        public void DrawMapAndSubMap(bool isNewMapLoaded = false)
        {
            if (isNewMapLoaded)
            {
                ZoomedMapSource = null; //remove zoomedmap after loading new map
            }

            //MapSource = m_mapDrawing.DrawMapImg(m_matrixToDraw, !m_bUseOversizeMapData, m_validDiePos, isNewMapLoaded);
            //MapSource = m_mapDrawing.DrawMapImgWithExternalColorList(m_matrixToDraw, !m_bUseOversizeMapData, m_validDiePos, isNewMapLoaded, m_ColorStringList);

            //MapSource = m_mapDrawing.DrawMapImg(m_matrixToDraw);

            //update subMap with this new edit operation if it's expanded.
            if (IsDrawSubMap)
                DrawSubMapImg();
        }

        /// <summary>
        /// The ReverseScaleBasedOnMapDirection
        /// </summary>
        /// <param name="horizontalScale">The <see cref="List{ScaleNumber}"/></param>
        /// <param name="verticalScale">The <see cref="List{ScaleNumber}"/></param>
        private void ReverseScaleBasedOnMapDirection(List<ScaleNumber> horizontalScale, List<ScaleNumber> verticalScale)
        {
            int startHor = horizontalScale.FindIndex(a => a.Number != string.Empty);
            int startVer = verticalScale.FindIndex(a => a.Number != string.Empty);

            switch (m_waferMapInfo.RefDieDirection)
            {
                case (int)MapOriginPoint.DefaultOri:
                case (int)MapOriginPoint.TopLeft:
                    break;

                case (int)MapOriginPoint.TopRight:
                    horizontalScale.Reverse(startHor, m_waferMapInfo.MapData.device.columns);
                    break;

                case (int)MapOriginPoint.BottomLeft:
                    verticalScale.Reverse(startVer, m_waferMapInfo.MapData.device.rows);
                    break;

                case (int)MapOriginPoint.BottomRight:
                    horizontalScale.Reverse(startHor, m_waferMapInfo.MapData.device.columns);
                    verticalScale.Reverse(startVer, m_waferMapInfo.MapData.device.rows);
                    break;
            }
        }

        /// <summary>
        /// The ReadConfig
        /// </summary>
        private void ReadConfig()
        {
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

            m_isBasedOnPickOri = configIni.GetBool(IniConstData.WAFER_TABLE_SECTION_NAME, "Wafer Die size gap and Row Col Reference to Pick Degree", "No");
        }

        /// <summary>
        /// The SwitchParameterValue
        /// </summary>
        /// <param name="par1">The <see cref="object"/></param>
        /// <param name="par2">The <see cref="object"/></param>
        private void SwitchParameterValue(object par1, object par2)
        {
            object temp = par1;
            par1 = par2;
            par2 = temp;
        }

        /// <summary>
        /// Conversion between row & col index of valid die position and whole map data(include invalid die position if any).
        /// </summary>
        /// <param name="rowCol"></param>
        /// <param name="fromMapDataToDrawingData">Indicate if convert index of map data collection to that of drawing data collection</param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        private Tuple<int, int> MapDataNDrawingDataConverter(Tuple<int, int> rowCol, bool fromMapDataToDrawingData)
        {
            int row, col;
            if (fromMapDataToDrawingData)
            {
                row = (int)(m_halfRowsToDraw - m_halfValidDieRows) + rowCol.Item1;
                col = (int)(m_halfColsToDraw - m_halfValidDieCols) + rowCol.Item2;
            }
            else
            {
                row = rowCol.Item1 - (int)(m_halfRowsToDraw - m_halfValidDieRows);
                col = rowCol.Item2 - (int)(m_halfColsToDraw - m_halfValidDieCols);
            }
            return new Tuple<int, int>(row, col);
        }

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// The NotifyPropertyChanged
        /// </summary>
        /// <param name="name">The <see cref="string"/></param>
        /// <param name="oldValue">The <see cref="object"/></param>
        /// <param name="newValue">The <see cref="object"/></param>
        public void NotifyPropertyChanged(string name, object oldValue, object newValue)
        {
            if (this.PropertyChangedEx != null)
            {
                PropertyChangedEx(this, new PropertyChangedEventArgsEx<object>(name, oldValue, newValue));
            }
        }

        /// <summary>
        /// Show full map data, no need to base on package data
        /// </summary>
        /// <param name="bShow"></param>
        public void SetShowFullMapFileData(bool bShow)
        {
            m_bShowEntireOversizeMap = bShow;
        }

        /// <summary>
        /// Extract mapdata for map file saving.
        /// </summary>
        /// <returns></returns>
        public bool ExtractMapFileData()
        {
            if (!m_matrixToDraw.Any())
                return false;

            List<List<short>> bincodes = new List<List<short>>();
            int rowOffset = (m_rowsToDraw - m_waferMapInfo.MapData.device.rows) / 2;
            int colOffset = (m_colsToDraw - m_waferMapInfo.MapData.device.columns) / 2;
            int bcRow, bcCol;

            for (int r = 0; r < m_waferMapInfo.MapData.device.rows; r++)
            {
                bincodes.Add(new List<short>());
                for (int c = 0; c < m_waferMapInfo.MapData.device.columns; c++)
                {
                    bcRow = r + rowOffset;
                    bcCol = c + colOffset;

                    bincodes[r].Add(m_matrixToDraw[bcRow][bcCol]);
                }
            }
            m_waferMapInfo.BinCodeMatrix = RotateBinCodeMatrix(bincodes, false); ;

            return true;
        }

        /// <summary>
        /// The OversizeNotification
        /// </summary>
        public void OversizeNotification()
        {
            if (PkgMapOversize)
            {
                MessageBoxView msgBox = new MessageBoxView(m_notifyMsg);
                msgBox.ShowDialog();
            }
        }

        /// <summary>
        /// The SetActualDieSize
        /// </summary>
        /// <param name="mapSize">The <see cref="Size"/></param>
        public void SetActualDieSize(Size mapSize)
        {
            if (mapSize == new Size(0, 0) || mapSize == Size.Empty)
                return;

            double rectWidth, rectHeight;
            rectWidth = mapSize.Width / m_colsToDraw;
            rectHeight = mapSize.Height / m_rowsToDraw;
            m_ActualDieSize = new Size(rectWidth, rectHeight);
        }

        /// <summary>
        /// The GetDieInfoNDrawSubMap
        /// </summary>
        /// <param name="cursorPosition">The <see cref="double[]"/></param>
        /// <param name="isSubImgFrozen">The <see cref="bool"/></param>
        /// <returns>The <see cref="DieBinInfo"/></returns>
        public DieBinInfo GetDieInfoNDrawSubMap(double[] cursorPosition, bool isSubImgFrozen = true)
        {
            if (cursorPosition == null || cursorPosition.Count() < 2)
                return null;

            int selectedRow, selectedCol;
            Point pos = new Point(cursorPosition[0], cursorPosition[1]);

            selectedCol = Convert.ToInt32(Math.Floor(pos.X / m_ActualDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / m_ActualDieSize.Height));

            if (m_validDiePos[selectedRow][selectedCol])
            {
                if (!isSubImgFrozen && IsDrawSubMap)
                    DrawSubMapImg();

                Tuple<int, int, short> validDieInfo = GetValidDieInfo(selectedRow, selectedCol, m_matrixToDraw[selectedRow][selectedCol]);
                m_selectedValidDieInfo = m_waferMapInfo.GetSpecificVisualDieInfo(validDieInfo);
                m_selectedRowCol = new Tuple<int, int>(selectedRow, selectedCol);

                return m_selectedValidDieInfo;
            }
            else
                return null;
        }

        /// <summary>
        /// The GetDieInfoInSubMap
        /// </summary>
        /// <param name="cursorPosition">The <see cref="double[]"/></param>
        /// <returns>The <see cref="DieBinInfo"/></returns>
        public DieBinInfo GetDieInfoInSubMap(double[] cursorPosition)
        {
            if (cursorPosition == null || cursorPosition.Count() < 2)
                return null;

            try
            {
                int row, colum, validRow, validCol;
                int rowsToTL, colsToTL;
                Point pos = new Point(cursorPosition[0], cursorPosition[1]);
                rowsToTL = Convert.ToInt32(Math.Ceiling(pos.Y / SubMapInfo.SubMapDrawInfo.RectHeight) - 1);
                colsToTL = Convert.ToInt32(Math.Ceiling(pos.X / SubMapInfo.SubMapDrawInfo.RectWidth) - 1);
                colum = colsToTL + m_subMapTopLeftRC.Item2;
                row = rowsToTL + m_subMapTopLeftRC.Item1;

                validRow = m_subMapCentValidRC.Item1 - (SubMapInfo.HalfRows - rowsToTL);
                validCol = m_subMapCentValidRC.Item2 - (SubMapInfo.HalfCols - colsToTL);

                if (m_validDiePos[row][colum])
                    return m_waferMapInfo.GetSpecificVisualDieInfo(new Tuple<int, int, short>(validRow, validCol, m_matrixToDraw[row][colum]));
                else
                    return null;
            }
            catch (Exception e)
            {
                this.Log().ErrorFormat("UserImportListException: ", e.Message);
                return null;
            }
        }

        /// <summary>
        /// The OnUpdateMapBinColor
        /// </summary>
        /// <param name="rowcolBincode">The <see cref="Tuple{int, int, char}"/></param>
        /// <param name="isPicked">The <see cref="bool"/></param>
        public void OnUpdateMapBinColor(Tuple<int, int, short> rowcolBincode, bool isPicked)
        {
            //get the row col value based on whole matrix
            Tuple<int, int> rowCol;
            rowCol = MapDataNDrawingDataConverter(new Tuple<int, int>(rowcolBincode.Item1, rowcolBincode.Item2), true);

            short bincode = m_matrixToDraw[rowCol.Item1][rowCol.Item2];
            //for unpicked case(only move), use original bincode; for picked case, use passed-in bincode, and update original bincode matrix.
            Tuple<int, int, short> dieToUpdate;
            if (!isPicked)
                dieToUpdate = new Tuple<int, int, short>(rowCol.Item1, rowCol.Item2, bincode);
            else
            {
                UpdateBinCodeCounterNTotalGoodDie(WaferMapInfo.NonWaferCode, bincode);//no need to update counter of picked bincode.

                //REMARK: pickedBinCode from cinfig.ini is for configurable picked die color feature, which is disabled temporarily.
                short pickedBincode = /*rowcolBincode.Item3*/m_waferMapInfo.MapData.device.nullbin;
                m_matrixToDraw[rowCol.Item1][rowCol.Item2] = pickedBincode;

                //REMARK: use WaferMapInfo.EmptyCode for fixed picked die color, which is white.
                dieToUpdate = new Tuple<int, int, short>(rowCol.Item1, rowCol.Item2, WaferMapInfo.EmptyCode);
            }

            //MapSource = m_mapDrawing.OnUpdateMapBinColor(dieToUpdate, bincode);
        }

        /// <summary>
        /// The OnEidtDie
        /// </summary>
        public void OnEidtDie()
        {
            if (!m_validDiePos[m_selectedRowCol.Item1][m_selectedRowCol.Item2] && EditMode != MapEditMode.None)
            {
                MessageBoxView msgBox = new MessageBoxView("Please select valid position to edit!");
                msgBox.ShowDialog();
                return;
            }

            if (EditBatchOfDies(SelectedBinColor.BinCode, m_selectedRowCol, m_matrixToDraw))
                DrawMapAndSubMap();

            if (EditMode == MapEditMode.GroupReset || EditMode == MapEditMode.GroupSet)
            {
                m_1stClick = !m_1stClick;
                if (m_1stClick)
                {
                    MessageBoxView msgBox = new MessageBoxView("Please select the 2nd die for Group Edit.");
                    msgBox.ShowDialog();
                }
            }
        }

        /// <summary>
        /// The ToggleBlink
        /// </summary>
        /// <param name="start">The <see cref="bool"/></param>
        public void ToggleBlink(bool start)
        {
            if (start)
                m_blinkDieTimer.Start();
            else
                m_blinkDieTimer.Stop();
        }

        /// <summary>
        /// Draw empty map with basic wafer map info from package information.
        /// </summary>
        /// <param name="pkg"></param>
        /// <param name="isCreateDefaultMap">If create default map with the first pick bin.</param>
        //public void DrawMapWithPkg(PackageInfoDto pkg, bool isCreateDefaultMap)
        //{
        //    //set drawing data & upate
        //    if (!SetWaferInfoFromSelectedPkg(pkg))
        //    {
        //        MessageBoxView messagebox = new MessageBoxView("Cannot draw wafer map with insufficient package information. Please check.");
        //        messagebox.ShowDialog();
        //        return;
        //    }

        //    char bincode;
        //    if (isCreateDefaultMap)
        //    {
        //        int index = Array.IndexOf(m_waferMapInfo.DefaultMap.PickBinModes, true);
        //        bincode = (index > -1) ? m_waferMapInfo.DefaultMap.PickBinCodes[index] : m_waferMapInfo.DefaultMap.PickBinCodes[0];
        //    }
        //    else
        //        bincode = WaferMapInfo.EmptyCode;

        //    UpdateMapInfoGridData();

        //    //set drawing data and draw map
        //    SetDrawingPosValidity();
        //    DrawMapWithSelectedBinCode(bincode);
        //}

        public void DrawMapWithPkg(DefaultMap defaultMap, bool isCreateDefaultMap)
        {
            //set drawing data & upate
            if (!SetWaferInfoFromSelectedPkg(defaultMap))
            {
                MessageBoxView messagebox = new MessageBoxView("Cannot draw wafer map with insufficient package information. Please check.");
                messagebox.ShowDialog();
                return;
            }

            short bincode;
            if (isCreateDefaultMap)
            {
                int index = m_waferMapInfo.DefaultMap.PickBinModes.FindIndex(pick => (pick[ModuleDataConstant.BIN_MASK]));
                bincode = (index > -1) ? m_waferMapInfo.DefaultMap.PickBinCodes[index] : m_waferMapInfo.DefaultMap.PickBinCodes[0];
            }
            else
                bincode = WaferMapInfo.EmptyCode;

            UpdateMapInfoGridData();

            //set drawing data and draw map
            SetDrawingPosValidity();
            DrawMapWithSelectedBinCode(bincode);
        }

        /// <summary>
        /// create empty map(no valid char passed in) or full map with passed in char.
        /// </summary>
        /// <param name="selectedBinCode"></param>
        public void DrawMapWithSelectedBinCode(short selectedBinCode)
        {
            GenerateBinCodeMatrixForDrawing(false, selectedBinCode);
            DrawMapAndSubMap();

            SetBinCounter();
        }

        /// <summary>
        /// The DrawMapWithSelectedBinCode
        /// </summary>
        public void DrawMapWithSelectedBinCode()
        {
            short code;
            if (SelectedBinColor == null)
                code = (BinCodeMap == null) ? WaferMapInfo.EmptyCode : BinCodeMap[0].BinCode;
            else
                code = SelectedBinColor.BinCode;

            DrawMapWithSelectedBinCode(code);
        }

        /// <summary>
        /// Create map imagesource for 'load map' operation.
        /// </summary>
        public void DrawMapWithMapFileData()
        {
            //stop blinker before load draw new map
            m_blinkDieTimer.Stop();

            //set drawing data
            SetDrawingPosValidity();
            GenerateBinCodeMatrixForDrawing(true);

            //draw map
            DrawMapAndSubMap(true);

            //update info on UI
            SetBinCounter();
            UpdateMapInfoGridData();
        }

        /// <summary>
        /// The RotateMapDataNUpdateDataWithFile
        /// </summary>
        /// <param name="mapInfo">The <see cref="WaferMapInfo"/></param>
        /// <returns>The <see cref="List{List{char}}"/></returns>
        public List<List<short>> RotateMapDataNUpdateDataWithFile(WaferMapInfo mapInfo)
        {
            m_waferMapInfo.MapData.device.lotid = mapInfo.MapData.device.lotid;
            m_waferMapInfo.RefDieDirection = mapInfo.RefDieDirection;
            m_waferMapInfo.MapData.NotchOrientation = mapInfo.MapData.NotchOrientation;
            m_waferMapInfo.MapData.device.devicesizeX = mapInfo.MapData.device.devicesizeX;
            m_waferMapInfo.MapData.device.devicesizeY = mapInfo.MapData.device.devicesizeY;
            m_waferMapInfo.MapData.device.nullbin = mapInfo.MapData.device.nullbin;

            //rotate degree is based on PickOrientation of PackageSetting and ROT_ANGLE value in map file.
            mapRotateDegree = m_mapRotateDegree = (m_waferMapInfo.MapData.NotchOrientation - mapInfo.MapData.NotchOrientation + 360) % 360;

            m_matrixToDraw = RotateBinCodeMatrix(mapInfo.BinCodeMatrix, true);

            int curRow, curCol;
            curRow = m_matrixToDraw.Count();
            curCol = m_matrixToDraw[0].Count();

            GenerateRotatedWaferInfoData(curRow, curCol);

            return m_matrixToDraw;
        }

        /// <summary>
        /// The UpdateSelectedDieInfo
        /// </summary>
        public void UpdateSelectedDieInfo()
        {
            if (m_validDiePos[m_selectedRowCol.Item1][m_selectedRowCol.Item2])
            {
                List<MapInfoItem> mapInfoItems = new List<MapInfoItem>()
                {
                    new MapInfoItem(WaferInfoGridItems.SelectRow, m_selectedValidDieInfo.VisualRow.ToString()),
                    new MapInfoItem(WaferInfoGridItems.SelectCol, m_selectedValidDieInfo.VisualCol.ToString()),
                };
                UpdateMapInfoGridItem(mapInfoItems);
            }
        }

        /// <summary>
        /// The DrawMapScaleAxes
        /// </summary>
        /// <returns>The <see cref="Tuple{List{ScaleNumber}, List{ScaleNumber}}"/></returns>
        public Tuple<List<ScaleNumber>, List<ScaleNumber>> DrawMapScaleAxes()
        {
            List<ScaleNumber> horiScale = new List<ScaleNumber>();
            List<ScaleNumber> VertiScale = new List<ScaleNumber>();
            string rowStr, colStr;
            int rowNum, colNum;
            int validRow, validCol;
            int rows, cols;

            for (int i = 0; i < m_colsToDraw; i++)
            {
                cols = i + 1;
                if (cols > m_halfEdgeCols && (cols <= (m_halfEdgeCols + m_waferMapInfo.MapData.device.columns)))
                {
                    validCol = i - m_halfEdgeCols;
                    colNum = (validCol % 10 != 0) ? validCol % 10 : validCol;
                    colStr = colNum.ToString();
                }
                else
                    colStr = string.Empty;

                horiScale.Add(new ScaleNumber(colStr));
            }
            for (int i = 0; i < m_rowsToDraw; i++)
            {
                rows = i + 1;
                if (rows > m_halfEdgeRows && (rows <= (m_halfEdgeRows + m_waferMapInfo.MapData.device.rows)))
                {
                    validRow = i - m_halfEdgeRows;
                    rowNum = (validRow % 10 != 0) ? validRow % 10 : validRow;
                    rowStr = rowNum.ToString();
                }
                else
                    rowStr = string.Empty;

                VertiScale.Add(new ScaleNumber(rowStr));
            }
            ReverseScaleBasedOnMapDirection(horiScale, VertiScale);

            return new Tuple<List<ScaleNumber>, List<ScaleNumber>>(horiScale, VertiScale);
        }

        /// <summary>
        /// Generate Color Code
        /// </summary>
        /// <param name="bincodemap"></param>
        public void GenerateColorCode(ObservableCollection<BinCodeColor> bincodemap)
        {
            List<short> cbinCategory = new List<short>();
            SortedList<short, int> counter = new SortedList<short, int>();

            foreach (BinCodeColor data in bincodemap)
            {
                cbinCategory.Add(data.BinCode);
                counter.Add(data.BinCode, 0);
            }

            short[] binCategory = cbinCategory.ToArray();
            Dictionary<short, Color> colorCodes = new Dictionary<short, Color>();
            //int number = Math.Min(binCategory.Length, DefaultMap.MaxBinProxy);
            int number = binCategory.Length;
            for (int i = 0; i < number; i++)
            {
                //var color = DrawingInfo.WpfBrushToMediaColor(bincodemap[i].BinColor);
                var color = bincodemap[i].BinColor;
                if (m_bUseColorPool)
                {
                    colorCodes.Add(binCategory[i], DrawingInfo.ColorPool[i]);
                }
                else
                {
                    colorCodes.Add(binCategory[i], color);
                }
            }
            //m_mapDrawing.ColorCodeDict = colorCodes;
            m_waferMapInfo.DefaultMap.PickBinCodes = cbinCategory;
            m_waferMapInfo.SelectedBinCounters = counter;
        }

        /// <summary>
        /// Draw 5 x 5 die Rectangle on Map with input position
        /// </summary>
        /// <param name="inputPosition">Input Position array, [0] = X , [1] = Y</param>
        public Rect Cal5x5Rectangle(double[] inputPosition, double zoomedImageWidth, double zoomedImageHeight, Size ZoomedImageSize)
        {
            if (inputPosition == null || inputPosition.Count() < 2)
                return new Rect();

            int selectedRow, selectedCol, halfZoomedPerColCount, halfZoomedPerRowCount;
            double thisDieBoundaryX, thisDieBoundaryY, FiveDieStartingPointX, FiveDieStartingPointY;
            Point pos = new Point(inputPosition[0], inputPosition[1]);

            selectedCol = Convert.ToInt32(Math.Floor(pos.X / m_ActualDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / m_ActualDieSize.Height));

            //while (selectedColList[0] < 0)
            //{
            //    selectedColList.Clear();
            //    selectedColList = new List<int> { selectedCol - 1, selectedCol - 0, selectedCol + 1, selectedCol + 2, selectedCol + 3};
            //}

            thisDieBoundaryX = selectedCol * (m_ActualDieSize.Width);
            thisDieBoundaryY = selectedRow * (m_ActualDieSize.Height);
            halfZoomedPerColCount = Convert.ToInt32(Math.Floor(m_ZoomedPerColCount / 2.0f));
            halfZoomedPerRowCount = Convert.ToInt32(Math.Floor(m_ZoomedPerRowCount / 2.0f));
            FiveDieStartingPointX = thisDieBoundaryX - halfZoomedPerColCount * m_ActualDieSize.Width;
            FiveDieStartingPointY = thisDieBoundaryY - halfZoomedPerRowCount * m_ActualDieSize.Height;

            FiveDieStartingPointX = FiveDieStartingPointX < 0 ? 0 : FiveDieStartingPointX;
            FiveDieStartingPointX = FiveDieStartingPointX + m_ActualDieSize.Width * m_ZoomedPerColCount > MapSource.Width ? MapSource.Width - m_ActualDieSize.Width * m_ZoomedPerColCount : FiveDieStartingPointX;
            FiveDieStartingPointY = FiveDieStartingPointY < 0 ? 0 : FiveDieStartingPointY;
            FiveDieStartingPointY = FiveDieStartingPointY + m_ActualDieSize.Height * m_ZoomedPerRowCount > MapSource.Height ? MapSource.Height - m_ActualDieSize.Height * m_ZoomedPerRowCount : FiveDieStartingPointY;

            Rect zoomedRect = new Rect(FiveDieStartingPointX, FiveDieStartingPointY, (m_ActualDieSize.Width * m_ZoomedPerColCount), m_ActualDieSize.Height * m_ZoomedPerRowCount);

            //DrawZoomedImg(zoomedRect);

            return zoomedRect;
        }

        public void CalSelectedRowColumnList(double[] inputPosition)
        {
            int selectedCol, selectedRow;
            Point pos = new Point(inputPosition[0], inputPosition[1]);
            selectedCol = Convert.ToInt32(Math.Floor(pos.X / m_ActualDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / m_ActualDieSize.Height));
            if (SelectedColList == null)
            {
                SelectedColList = new ObservableCollection<int>();
            }
            if (SelectedRowList == null)
            {
                SelectedRowList = new ObservableCollection<int>();
            }

            SelectedColList.Clear();
            SelectedRowList.Clear();
            ObservableCollection<int> temp = new ObservableCollection<int>();
            for (int i = 0; i < m_ZoomedPerColCount; i++)
            {
                temp.Add(selectedCol + (i - m_ZoomedPerColCount / 2));
            }
            SelectedColList = new ObservableCollection<int>(temp);

            temp.Clear();
            for (int i = 0; i < m_ZoomedPerRowCount; i++)
            {
                temp.Add(selectedRow + (i - m_ZoomedPerRowCount / 2));
            }
            SelectedRowList = new ObservableCollection<int>(temp);
        }

        public void Draw5x5Rectangle(Rect inputRect, float lineThickness)
        {
            try
            {
                MapSource = m_mapDrawing.DrawRectangle(MapSource, new Rect(inputRect.X - lineThickness / 2, inputRect.Y - lineThickness / 2, (m_ActualDieSize.Width * m_ZoomedPerColCount) + lineThickness, m_ActualDieSize.Height * m_ZoomedPerRowCount + lineThickness), lineThickness);
            }
            catch (Exception ex)
            {
            }
        }

        public DieBinInfo GetDieInfoInfromZoomedMap(double[] cursorPosition, ObservableCollection<int> selectedcolList, ObservableCollection<int> selectedrowList, Size ZoomedImageSize)
        {
            if (cursorPosition == null || cursorPosition.Count() < 2)
                return null;

            try
            {
                int row, colum;
                int selectedRow, selectedCol;
                Point pos = new Point(cursorPosition[0], cursorPosition[1]);
                selectedRow = Convert.ToInt32(Math.Floor(pos.Y / (ZoomedImageSize.Height / m_ZoomedPerRowCount)));
                selectedCol = Convert.ToInt32(Math.Floor(pos.X / (ZoomedImageSize.Width / m_ZoomedPerColCount)));
                colum = selectedCol + m_SelectedColList[0];
                row = selectedRow + m_SelectedRowList[0];

                if (m_validDiePos[row][colum])
                    return m_waferMapInfo.GetSpecificVisualDieInfo(new Tuple<int, int, short>(row, colum, m_matrixToDraw[row][colum]));
                else
                    return null;
            }
            catch (Exception e)
            {
                this.Log().ErrorFormat("UserImportListException: ", e.Message);
                return null;
            }
        }

        public void UpdateSelectedRowCol(double[] inputPosition)
        {
            if (inputPosition == null || inputPosition.Count() < 2)
                return;

            int selectedRow, selectedCol;
            Point pos = new Point(inputPosition[0], inputPosition[1]);
            selectedCol = Convert.ToInt32(Math.Floor(pos.X / m_ActualDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / m_ActualDieSize.Height));

            SelectedWaferRowColumn = new Tuple<int, int>(selectedRow, selectedCol);
        }

        public void DrawWaferInfo(ImageSource InputImage, double fontSizeInUIPixel, double fontGapInUIPixel)
        {
            double RectStartPointX, RectStartPointY, RectWidth, RectHeight;

            RectStartPointX = 0;
            RectStartPointY = 0;
            RectWidth = m_colsToDraw * m_ActualDieSize.Width / 5 * (11 / m_ActualDieSize.Width); //Designed based on die size 11
            RectHeight = m_rowsToDraw * m_ActualDieSize.Height / 10 * (11 / m_ActualDieSize.Height);

            Rect InfoRect = new Rect(RectStartPointX, RectStartPointY, RectWidth, RectHeight);
            //MapSourceDisp = m_mapDrawing.DrawFillRectangle(InputImage, System.Drawing.Brushes.Silver, InfoRect);

            int fontSize = (int)(fontSizeInUIPixel);
            double textgap = fontGapInUIPixel;
            List<string> printList = new List<string>();
            printList.Add("Wafer ID:" + m_waferMapInfo.MapData.device.lotid);
            printList.Add("DieSize X:" + m_waferMapInfo.MapData.device.devicesizeX);
            printList.Add("DieSize Y:" + m_waferMapInfo.MapData.device.devicesizeY);
            //MapSourceDisp = m_mapDrawing.DrawString(MapSourceDisp, "Wafer ID:" + m_waferMapInfo.MapData.device.lotid, new Point(RectStartPointX + 5, RectStartPointY + 5), fontSize);
            //MapSourceDisp = m_mapDrawing.DrawString(MapSourceDisp, "DieSize X:" + m_waferMapInfo.MapData.device.devicesizeX, new Point(RectStartPointX + 5, RectStartPointY + fontSize + textgap), fontSize);
            //MapSourceDisp = m_mapDrawing.DrawString(MapSourceDisp, "DieSize Y:" + m_waferMapInfo.MapData.device.devicesizeY, new Point(RectStartPointX + 5, RectStartPointY + 2 * (fontSize + textgap)), fontSize);
            //MapSource = m_mapDrawing.DrawString(MapSource, printList, new Point(RectStartPointX + 5, RectStartPointY + 5), fontSize, textgap);
        }

        public void DrawZoomedImg(Rect zoomedRect)
        {
            bool[][] subValidDiePos;
            List<List<short>> subMapData;

            subMapData = RetrieveSubImgInfo(out subValidDiePos);
            //if (subMapData != null && subValidDiePos != null)
            //ZoomedMapSource = m_mapDrawing.CropZoomedMap(MapSource, zoomedRect);
        }

        public void UpdateZoomedImageData()
        {
            m_ZoomedPerRowCount = 5;
            m_ZoomedPerColCount = 5;

            if (m_ActualDieSize.Width > m_ActualDieSize.Height)
            {
                double ratio = m_ActualDieSize.Width / m_ActualDieSize.Height;
                m_ZoomedPerRowCount = Convert.ToInt32(Math.Floor(m_ZoomedPerRowCount * ratio));
            }
            else if (m_ActualDieSize.Height > m_ActualDieSize.Width)
            {
                double ratio = m_ActualDieSize.Height / m_ActualDieSize.Width;
                m_ZoomedPerColCount = Convert.ToInt32(Math.Floor(m_ZoomedPerColCount * ratio));
            }
        }

        public bool VerifyToolTip(double[] inputPosition)
        {
            int selectedRow, selectedCol;
            Point pos = new Point(inputPosition[0], inputPosition[1]);
            selectedCol = Convert.ToInt32(Math.Floor(pos.X / m_ActualDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / m_ActualDieSize.Height));

            if (m_validDiePos[selectedRow][selectedCol])
                return true;

            return false;
        }

        public void DrawSelectedZoomedRowCol(int row, int col, Size ZoomedImageSize)
        {
            Size zoomedMapPerDieSize = new Size(ZoomedMapSource.Width / m_ZoomedPerColCount, ZoomedMapSource.Height / m_ZoomedPerRowCount);
            Point DieCenterPoint = new Point((col - SelectedColList[0] + 0.5) * zoomedMapPerDieSize.Width, (row - SelectedRowList[0] + 0.5) * zoomedMapPerDieSize.Height);

            ZoomedMapSource = m_mapDrawing.DrawCross(ZoomedMapSource, DieCenterPoint, 3);
        }

        public void FindULTDisplayChangedAndDraw(string inputAppCode, bool isDisplay, string VisFailName, int colorCode)
        {
            bool IsContainsChanges = ULTGroupChanges.ContainsKey(VisFailName);
            List<Tuple<int, int>> FoundIndexes = new List<Tuple<int, int>>();
            short inputBinCode = MethodPool.ConvertDecNumToASCII(Convert.ToInt32(inputAppCode));

            for (int i = 0; i < m_matrixToDraw.Count; i++)
            {
                for (int j = 0; j < m_matrixToDraw[0].Count; j++)
                {
                    if (m_matrixToDraw[i][j] == inputBinCode)
                        FoundIndexes.Add(new Tuple<int, int>(i, j));
                }
            }

            foreach (var tuple in FoundIndexes)
            {
                if (IsContainsChanges)
                {
                    int index = ULTGroupChanges[VisFailName].FindIndex(x => x.Item1 == tuple.Item1 && x.Item2 == tuple.Item2);
                    if (index != -1)
                    {
                        ULTGroupChanges[VisFailName][index] = new Tuple<int, int, string, int>(ULTGroupChanges[VisFailName][index].Item1, 
                            ULTGroupChanges[VisFailName][index].Item2, 
                            ULTGroupChanges[VisFailName][index].Item3, 
                            isDisplay 
                            ? int.Parse(ULTGroupChanges[VisFailName][index].Item3) 
                            : DrawingInfo.ConvertColorToInt32(Colors.White));
                    }
                    else
                    {
                        Tuple<int, int, string, int> dieToUpdate = new Tuple<int, int, string, int>(tuple.Item1, 
                            tuple.Item2,
                            colorCode.ToString(), 
                            isDisplay 
                            ? colorCode 
                            : DrawingInfo.ConvertColorToInt32(Colors.White));
                        ULTGroupChanges[VisFailName].Add(dieToUpdate);
                    }

                    foreach (var item in ULTGroupChanges[VisFailName])
                    {
                        //MapSource = m_mapDrawing.UpdateSingleDieColorWithColorString(new Tuple<int, int, string>(item.Item1, item.Item2, item.Item4), false, false);
                    }
                }
                else
                {
                    ULTGroupChanges.Add(VisFailName, new List<Tuple<int, int, string, int>>());
                    Tuple<int, int, string, int> dieToUpdate = new Tuple<int, int, string, int>(tuple.Item1, 
                                                            tuple.Item2, 
                                                            colorCode.ToString(), 
                                                            isDisplay ? colorCode : DrawingInfo.ConvertColorToInt32(Colors.White));
                    ULTGroupChanges[VisFailName].Add(dieToUpdate);
                    IsContainsChanges = true;
                }
            }
        }

        public void RemoveAllTemporarilyDrawingOnImage()
        {
            //MapSource = m_mapDrawing.GetBackupImage();
        }

        #endregion Public Methods

        #region Events & Delegates

        public event PropertyChangedEventHandlerEx<object> PropertyChangedEx;

        #endregion Events & Delegates
    }
}