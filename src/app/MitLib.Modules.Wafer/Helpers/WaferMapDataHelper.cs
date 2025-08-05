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
    using MitLib.Infrastructure.Logging;
    using MitLib.Infrastructure.Utilities;
    using MitLib.Modules.Wafer.Data;
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Utility;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows;
    using System.Collections.Specialized;
    using MitLib.Infrastructure.Models;
    using MitLib.InfrastructureModules.DataConstant;
    using MitLib.Utility.IniFiles;
    using MitLib.Infrastructure.IniFile;

    /// <summary>
    /// Defines the <see cref="WaferMapDataHelper" />
    /// Change data for different application
    /// </summary>
    public class WaferMapDataHelper : INotifyPropertyChangedEx<object>
    {
        #region Fields & Constant

        #region Constant

        //private const double m_DrawingDieGap = 0.05; //19Nov18 Add Die Gap For Better Looking on Wafer Map

        #endregion Constant

        #region Private Fields

        private bool bWaferTypeEnable = false;
        private double fixedDrawingDieGap = 0.0;
        private bool useFixedDrawingDieGap = false;

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        public WaferMapDataHelper()
        {
            // to allow drawing till edge to missing display
            // current handler judge die within wafer without DieGap formulation
            // to avoid miss pick good die at the edge
            IniFile configIni = new IniFile(IniConstData.CONFIG_INI);
            // Yes : use fixed die gap
            // No : Use package Die Gap
            useFixedDrawingDieGap = configIni.GetBool(IniConstData.WAFER_TABLE_SECTION_NAME, "Use Fixed Wafer Drawing Die Gap", "Yes");
            fixedDrawingDieGap = configIni.GetDouble(IniConstData.WAFER_TABLE_SECTION_NAME, "Wafer Drawing Die Gap", 0.0);

            fixedDrawingDieGap = MethodPool.CapValue<double>(fixedDrawingDieGap, 0.0, 0.05); // cap to max 50um

            bWaferTypeEnable = ConfigData.IsWaferTypeEnable;

        }

        #endregion Constructor & Destructor

        #region Public Properties

        /// <summary>
        /// Get die poistion based on dieRow and dieCol
        /// REMARKS:passed in row&col is valid die position, need to convert to draw position
        /// </summary>
        /// <param name="mapSize"></param>
        /// <param name="dierow"></param>
        /// <param name="diecol"></param>
        /// <returns></returns>
        public Point CalCurrentDieMapLocation(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, Size mapSize, Tuple<int, int> dieRowCol, Tuple<int, int> binCodeDrawingMatrixRowCol)
        {
            double pixelPerDieOnMapY = mapSize.Height / binCodeDrawingMatrixRowCol.Item1;
            double pixelPerDieOnMapX = mapSize.Width / binCodeDrawingMatrixRowCol.Item2;
            Tuple<int, int> rowCol = MapDataNDrawingDataConverter2(waferMapInfo, waferMapDrawingInfo, dieRowCol, true);

            double currentDieMapLocationY = rowCol.Item1 * pixelPerDieOnMapY;
            double currentDieMapLocationX = rowCol.Item2 * pixelPerDieOnMapX;

            return new Point(currentDieMapLocationX, currentDieMapLocationY);
        }

        #endregion Public Properties

        #region Private Methods

        //private Tuple<int, int, short> GetValidDieInfo(int row, int col, short binCode)
        //{
        //    Tuple<int, int> validRowCol;
        //    validRowCol = MapDataNDrawingDataConverter(new Tuple<int, int>(row, col), false);
        //    return new Tuple<int, int, short>(validRowCol.Item1, validRowCol.Item2, binCode);
        //}

        public bool ResetRowColIfOversize(DrawMapData drawMapData, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            double radiusPower2 = Math.Pow(drawMapData.WaferRadius, 2);
            var pkgMaxRow = Convert.ToInt32(drawMapData.WaferRadius * 2 / (drawMapData.DieSize.Height + drawMapData.DieGapY)); //19Nov18 Add Die Gap For Better Looking on Wafer Map
            var pkgMaxCol = Convert.ToInt32(drawMapData.WaferRadius * 2 / (drawMapData.DieSize.Width + drawMapData.DieGapX));

            //if (m_pkgMaxCol <= 0 || m_pkgMaxRow <= 0)
            //    return false;

            //PkgMapOversize = true;
            //if (drawMapData.WaferRows > pkgMaxRow)
            //    m_notifyMsg = "Too many Rows created. Only valid Rows displayed!";
            //else if (drawMapData.WaferCols > pkgMaxCol)
            //    m_notifyMsg = "Too many Columns created. Only valid Columns displayed!";
            //else if (drawMapData.WaferRows > pkgMaxRow || drawMapData.WaferCols > pkgMaxCol)
            //    m_notifyMsg = "Too many Rows and Columns created. Only valid Rows and Columns displayed!";
            //else
            //{
            //    m_notifyMsg = string.Empty;
            //    PkgMapOversize = false;
            //}

            if ((drawMapData.WaferRows > pkgMaxRow) ||
                (drawMapData.WaferCols > pkgMaxCol) ||
                (drawMapData.WaferRows > pkgMaxRow || drawMapData.WaferCols > pkgMaxCol))
            {
                drawMapData.WaferRows = pkgMaxRow;
                drawMapData.WaferCols = pkgMaxCol;
                return false;
            }
            return true;
        }

        /// <summary>
        /// The GenerateRotatedWaferInfoData
        /// </summary>
        /// <param name="mapDataRow">The <see cref="int"/></param>
        /// <param name="mapDataCol">The <see cref="int"/></param>
        /// <param name="nullBinCode">The <see cref="char"/></param>
        private bool GenerateRotatedWaferInfoData(WaferMapInfo waferMapInfo, int mapDataRow, int mapDataCol)
        {
            //check if mapdata size exceeds pkg maximum row&col
            //bool isColExceeded = mapDataCol > m_pkgMaxCol; //IMPROVEMENT Always True?? not use
            //bool isRolExceeded = mapDataRow > m_pkgMaxRow;
            //bool isOversize = (isColExceeded || isRolExceeded) ? true : false;

            //draw the entire oversize mapdata or only the valid pkg area
            //m_bUseOversizeMapData = (m_bShowEntireOversizeMap) ? true : isOversize; //IMPROVEMENT: Always true??
            //m_bUseOversizeMapData = true;

            //if (m_bUseOversizeMapData)
            //{
            //    m_rowsToDraw = mapDataRow;
            //    m_colsToDraw = mapDataCol;
            //}
            //else //IMPROVEMENT: Always true?? uncreachable
            //{
            //    string oversizeItem;
            //    if (isColExceeded && isRolExceeded)
            //        oversizeItem = "ROWs and COLs";
            //    else if (isColExceeded)
            //        oversizeItem = "COLs";
            //    else if (isRolExceeded)
            //        oversizeItem = "ROWs";
            //    else
            //        oversizeItem = null;
            //    if (oversizeItem != null)
            //    {
            //        MessageBoxView msgBox = new MessageBoxView(string.Format("Too Many {0} Created! Only Valid Area Would Display.", oversizeItem));
            //        msgBox.ShowDialog();
            //    }

            //    //reset with pkg data in case the lase unmatched map size limits current map data
            //    m_rowsToDraw = m_pkgMaxRow;
            //    m_colsToDraw = m_pkgMaxCol;
            //}

            //if (isOversize)
            //    m_bUseOversizeMapData = m_bShowEntireOversizeMap; //IMPROVEMENT: Always true?? Repeat Logic

            //redefine valid die position based on configuration
            //MapRowColUnmatched = ((mapDataRow != WaferMapInfo.DefaultMap.Rows || mapDataCol != WaferMapInfo.DefaultMap.Cols)) ? true : false;
            //if (MapRowColUnmatched)
            //{
            //    //WaferMapInfo.MapData.device.rows = (m_bUseOversizeMapData) ? mapDataRow : Math.Min(m_pkgMaxRow, mapDataRow); //IMPROVEMENT: Always true??
            //    //WaferMapInfo.MapData.device.columns = (m_bUseOversizeMapData) ? mapDataCol : Math.Min(m_pkgMaxCol, mapDataCol); //IMPROVEMENT: Always true??
            //    WaferMapInfo.MapData.device.rows = mapDataRow;
            //    WaferMapInfo.MapData.device.rows = mapDataCol;
            //    return false;
            //}
            //else
            //{
            //    //reset with pkg data in case the lase unmatched map size limits current map data
            //    WaferMapInfo.MapData.device.rows = WaferMapInfo.DefaultMap.Rows;
            //    WaferMapInfo.MapData.device.columns = WaferMapInfo.DefaultMap.Cols;
            //}

            waferMapInfo.MapData.device.rows = mapDataRow;
            waferMapInfo.MapData.device.columns = mapDataCol;

            //reassign wafer map info with map file data
            //m_rotatedMapFileRows = mapDataRow;
            //m_rotatedMapFileCols = mapDataCol;

            return true;
        }

        /// <summary>
        /// Rotate BinCode matrix and convert matrix data between valid BinCodeMatrix and MatrixToDraw
        /// </summary>
        /// <param name="orgMatrix">The <see cref="List{List{char}}"/>source matrix</param>
        /// <param name="convertToMatrixToDraw">The <see cref="bool"/>
        /// true: convert map file BinCodeMatrix to matrixToDraw
        /// false: convert matrixToDraw to map file BinCodeMatrix for file generation
        /// </param>
        /// <param name="isRotate"></param>
        /// <returns>The <see cref="List{List{char}}"/>dest matrix</returns>
        public List<List<short>> RotateBinCodeMatrix(WaferMapInfo waferMapInfo, List<List<short>> orgMatrix)
        {
            int row = 0, col = 0;
            int rotateDegree = 0;

            row = orgMatrix.Count();
            col = orgMatrix[0].Count();
            //rotateDegree = (m_mapRotateDegree - waferMapInfo.MapData.NotchOrientation + 360) % 360;
            //rotateDegree = (waferMapInfo.DrawMapData.WaferRotateDegree - waferMapInfo.MapData.WaferRotateDegree + 360) % 360; ;
            rotateDegree = waferMapInfo.DrawMapData.WaferRotateDegree;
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

        public List<List<short>> AntiRotateBinCodeMatrix(WaferMapInfo waferMapInfo, List<List<short>> orgMatrix, bool isPackageSave)
        {
            int row = 0, col = 0;
            int rotateDegree = 0;

            row = orgMatrix.Count();
            col = orgMatrix[0].Count();
            //rotateDegree = (m_mapRotateDegree - waferMapInfo.MapData.NotchOrientation + 360) % 360;
            //rotateDegree = (waferMapInfo.DrawMapData.WaferRotateDegree - waferMapInfo.MapData.WaferRotateDegree + 360) % 360; ;
            //rotateDegree = waferMapInfo.DrawMapData.WaferRotateDegree;
            if (isPackageSave)
                rotateDegree = 0;
            else
                rotateDegree = (waferMapInfo.DefaultMap.NotchOrientation - waferMapInfo.MapData.NotchOrientation + 360) % 360;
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
                            newArray1D[(col - c - 1) * row + r] = oldArray1D[r * col + c];
                            break;

                        case (int)WaferOrientation.Degree_270:
                            newArray1D[c * row + (row - r - 1)] = oldArray1D[r * col + c];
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
        /// The ReverseScaleBasedOnMapDirection
        /// </summary>
        /// <param name="horizontalScale">The <see cref="List{ScaleNumber}"/></param>
        /// <param name="verticalScale">The <see cref="List{ScaleNumber}"/></param>
        private void ReverseScaleBasedOnMapDirection(WaferMapInfo waferMapInfo, List<ScaleNumber> horizontalScale, List<ScaleNumber> verticalScale)
        {
            int startHor = horizontalScale.FindIndex(a => a.Number != string.Empty);
            int startVer = verticalScale.FindIndex(a => a.Number != string.Empty);

            switch (waferMapInfo.RefDieDirection)
            {
                case (int)MapOriginPoint.DefaultOri:
                case (int)MapOriginPoint.TopLeft:
                    break;

                case (int)MapOriginPoint.TopRight:
                    horizontalScale.Reverse(startHor, waferMapInfo.MapData.device.columns);
                    break;

                case (int)MapOriginPoint.BottomLeft:
                    verticalScale.Reverse(startVer, waferMapInfo.MapData.device.rows);
                    break;

                case (int)MapOriginPoint.BottomRight:
                    horizontalScale.Reverse(startHor, waferMapInfo.MapData.device.columns);
                    verticalScale.Reverse(startVer, waferMapInfo.MapData.device.rows);
                    break;
            }
        }

        ///// <summary>
        ///// The ReadConfig
        ///// </summary>
        //private void ReadConfig()
        //{
        //    IniFile confinifile = new IniFile(IniConstData.CONFIG_INI);

        //    m_isBasedOnPickOri = confinifile.GetBool(IniConstData.WAFER_TABLE_SECTION_NAME, "Wafer Die size gap and Row Col Reference to Pick Degree", "Yes");
        //}

        ///// <summary>
        ///// The SwitchParameterValue
        ///// </summary>
        ///// <param name="par1">The <see cref="object"/></param>
        ///// <param name="par2">The <see cref="object"/></param>
        //private void SwitchParameterValue(object par1, object par2)
        //{
        //    object temp = par1;
        //    par1 = par2;
        //    par2 = temp;
        //}

        /// <summary>
        /// Conversion between row & col index of valid die position and whole map data(include invalid die position if any).
        /// </summary>
        /// <param name="rowCol"></param>
        /// <param name="fromMapDataToDrawingData">Indicate if convert index of map data collection to that of drawing data collection</param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        public Tuple<int, int> MapDataNDrawingDataConverter(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, Tuple<int, int> rowCol, bool fromMapDataToDrawingData)
        {
            int row, col;
            int drawingMatrixRow = waferMapDrawingInfo.BinCodeDrawingMatrix.Count;
            int drawingMatrixCol = waferMapDrawingInfo.BinCodeDrawingMatrix[0].Count;
            var halfRowsToDraw = drawingMatrixRow / 2 + ((drawingMatrixRow % 2 == 0) ? 0 : (float)0.5);
            var halfColsToDraw = drawingMatrixCol / 2 + ((drawingMatrixCol % 2 == 0) ? 0 : (float)0.5);
            var halfValidDieRows = waferMapInfo.DrawMapData.Device.rows / 2 + ((waferMapInfo.DrawMapData.Device.rows % 2 == 0) ? 0 : (float)0.5);
            var halfValidDieCols = waferMapInfo.DrawMapData.Device.columns / 2 + ((waferMapInfo.DrawMapData.Device.columns % 2 == 0) ? 0 : (float)0.5);

            if (fromMapDataToDrawingData)
            {
                row = (int)(halfRowsToDraw - halfValidDieRows) + rowCol.Item1;
                col = (int)(halfColsToDraw - halfValidDieCols) + rowCol.Item2;
            }
            else
            {
                row = rowCol.Item1 - (int)(halfRowsToDraw - halfValidDieRows);
                col = rowCol.Item2 - (int)(halfColsToDraw - halfValidDieCols);
            }
            return new Tuple<int, int>(row, col);
        }

        #endregion Private Methods

        public Tuple<int, int> MapDataNDrawingDataConverter2(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, Tuple<int, int> rowCol, bool fromMapDataToDrawingData)
        {
            int row, col;
            int drawingMatrixRow = waferMapInfo.DrawMapData.MaxRowCol.Item1;
            int drawingMatrixCol = waferMapInfo.DrawMapData.MaxRowCol.Item2;
            var centerOffsetFromMapX = (waferMapInfo.DrawMapData.MaxRowCol.Item2) - waferMapInfo.DrawMapData.WaferCols;
            centerOffsetFromMapX = centerOffsetFromMapX % 2 == 0 ? centerOffsetFromMapX / 2 : (int)Math.Floor((double)centerOffsetFromMapX / 2) + 1;
            var centerOffsetFromMapY = (waferMapInfo.DrawMapData.MaxRowCol.Item1) - waferMapInfo.DrawMapData.WaferRows;
            centerOffsetFromMapY = centerOffsetFromMapY % 2 == 0 ? centerOffsetFromMapY / 2 : (int)Math.Floor((double)centerOffsetFromMapY / 2) + 1;

            if (fromMapDataToDrawingData)
            {
                row = (int)centerOffsetFromMapY + rowCol.Item1;
                col = (int)centerOffsetFromMapX + rowCol.Item2;
            }
            else
            {
                row = rowCol.Item1 - centerOffsetFromMapY;
                col = rowCol.Item2 - centerOffsetFromMapX;
            }
          
            return new Tuple<int, int>(row, col);
        }

        #region Public Methods

        public int GetAmplificationFactor(DefaultMap defaultMap)
        {
            bool isXShorter = (defaultMap.MaxRows > defaultMap.MaxCols) ? false : true;
            int minDieShortEdgeNumberToDisplay = (Math.Min(defaultMap.MaxRows, defaultMap.MaxCols) > 20) ? 20 : Math.Min(defaultMap.MaxRows, defaultMap.MaxCols);

            return (isXShorter) ? (int)Math.Ceiling((double)defaultMap.MaxCols / minDieShortEdgeNumberToDisplay) : (int)Math.Ceiling((double)defaultMap.MaxRows / minDieShortEdgeNumberToDisplay);
        }

        public Size CalDrawingDieSize(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            if (waferMapDrawingInfo.DrawingMapSize == new Size(0, 0) || waferMapDrawingInfo.DrawingMapSize == Size.Empty)
                return Size.Empty;

            int dieHeight, dieWidth;
            double ratio = waferMapInfo.DefaultMap.DieSizeY / waferMapInfo.DefaultMap.DieSizeX;
            int shortEdgePixels = (waferMapInfo.DefaultMap.MaxRows > 400 || waferMapInfo.DefaultMap.MaxCols > 400) ? 5 : 10;
            shortEdgePixels = (waferMapInfo.DefaultMap.MaxRows > 800 || waferMapInfo.DefaultMap.MaxCols > 800) ? 3 : shortEdgePixels;

            if (ratio < 1)
            {
                dieWidth = shortEdgePixels;
                dieHeight = Convert.ToInt32(shortEdgePixels * ratio);
            }
            else
            {
                dieHeight = shortEdgePixels;
                dieWidth = Convert.ToInt32(shortEdgePixels / ratio);
            }

            return new Size(dieWidth + 1, dieHeight + 1); // Stroke = 1
        }

        public Size CalDrawingDieSize(MapData mapData)
        {
            int dieHeight, dieWidth;
            double ratio = mapData.device.devicesizeY / mapData.device.devicesizeX;
            int shortEdgePixels = (mapData.device.rows > 400 || mapData.device.columns > 400) ? 5 : 10;
            shortEdgePixels = (mapData.device.rows > 800 || mapData.device.columns > 800) ? 3 : shortEdgePixels;

            if (ratio < 1)
            {
                dieWidth = shortEdgePixels;
                dieHeight = Convert.ToInt32(shortEdgePixels * ratio);
            }
            else
            {
                dieHeight = shortEdgePixels;
                dieWidth = Convert.ToInt32(shortEdgePixels / ratio);
            }

            return new Size(dieWidth + 1, dieHeight + 1); // Stroke = 1
        }

        /// <summary>
        /// Rotate Bin Code Matrix
        /// </summary>
        /// <param name="mapInfo">The <see cref="WaferMapInfo"/></param>
        /// <returns>The <see cref="List{List{char}}"/></returns>
        public bool RotateMapDataNUpdateDataWithFile(WaferMapInfo mapInfo, bool isRotate = true)
        {
            if (isRotate)
                mapInfo.BinCodeMatrix = RotateBinCodeMatrix(mapInfo, mapInfo.BinCodeMatrix); //IMPROVEMENT: Can we make it a matrix Rotating utility?

            if (mapInfo.BinCodeMatrix.Count != mapInfo.DefaultMap.Rows || mapInfo.BinCodeMatrix[0].Count != mapInfo.DefaultMap.Cols)
                return false;

            return true;
        }

        public void RotateDrawingData(WaferMapInfo waferMapInfo)
        {
            var rotateDegree = waferMapInfo.DrawMapData.WaferRotateDegree;

            switch (rotateDegree)
            {
                case (int)WaferOrientation.Degree_0:
                case (int)WaferOrientation.Degree_180:
                    break;

                case (int)WaferOrientation.Degree_90:
                case (int)WaferOrientation.Degree_270:
                    {
                        var temp = waferMapInfo.DrawMapData.Device.columns;
                        waferMapInfo.DrawMapData.Device.columns = waferMapInfo.DrawMapData.Device.rows;
                        waferMapInfo.DrawMapData.Device.rows = temp;

                        temp = waferMapInfo.DrawMapData.WaferCols;
                        waferMapInfo.DrawMapData.WaferCols = waferMapInfo.DrawMapData.WaferRows;
                        waferMapInfo.DrawMapData.WaferRows = temp;

                    }
                    break;
            }
        }

        /// <summary>
        /// The DrawMapScaleAxes
        /// </summary>
        /// <returns>The <see cref="Tuple{List{ScaleNumber}, List{ScaleNumber}}"/></returns>
        public Tuple<List<ScaleNumber>, List<ScaleNumber>> GenerateMapScaleAxes(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            int drawingMatrixCol = waferMapDrawingInfo.BinCodeDrawingMatrix[0].Count;
            int drawingMatrixRow = waferMapDrawingInfo.BinCodeDrawingMatrix.Count;
            List<ScaleNumber> horiScale = new List<ScaleNumber>();
            List<ScaleNumber> VertiScale = new List<ScaleNumber>();
            string rowStr, colStr;
            int rowNum, colNum;
            int validRow, validCol;
            int rows, cols;
            var fakeRows = ((drawingMatrixRow - waferMapInfo.DrawMapData.Device.rows) % 2 == 0) ? drawingMatrixRow : drawingMatrixRow - 1;
            var fakeCols = ((drawingMatrixCol - waferMapInfo.DrawMapData.Device.columns) % 2 == 0) ? drawingMatrixCol : drawingMatrixCol - 1;
            var waferHalfEdgeRows = (fakeRows - waferMapInfo.DrawMapData.Device.rows) / 2;
            var waferHalfEdgeCols = (fakeCols - waferMapInfo.DrawMapData.Device.columns) / 2;

            for (int i = 0; i < drawingMatrixCol; i++)
            {
                cols = i + 1;
                if (cols > waferHalfEdgeCols && (cols <= (waferHalfEdgeCols + waferMapInfo.DrawMapData.WaferCols)))
                {
                    validCol = i - waferHalfEdgeCols;
                    colNum = (validCol % 10 != 0) ? validCol % 10 : validCol;
                    colStr = colNum.ToString();
                }
                else
                    colStr = string.Empty;

                horiScale.Add(new ScaleNumber(colStr));
            }
            for (int i = 0; i < drawingMatrixRow; i++)
            {
                rows = i + 1;
                if (rows > waferHalfEdgeRows && (rows <= (waferHalfEdgeRows + waferMapInfo.DrawMapData.WaferRows)))
                {
                    validRow = i - waferHalfEdgeRows;
                    rowNum = (validRow % 10 != 0) ? validRow % 10 : validRow;
                    rowStr = rowNum.ToString();
                }
                else
                    rowStr = string.Empty;

                VertiScale.Add(new ScaleNumber(rowStr));
            }
            ReverseScaleBasedOnMapDirection(waferMapInfo, horiScale, VertiScale);

            return new Tuple<List<ScaleNumber>, List<ScaleNumber>>(horiScale, VertiScale);
        }

        /// <summary>
        /// Draw 5 x 5 die Rectangle on Map with input position
        /// </summary>
        /// <param name="inputPosition">Input Position array, [0] = X , [1] = Y</param>
        //public Rect Cal5x5Rectangle(double[] inputPosition, double zoomedImageWidth, double zoomedImageHeight, Size ZoomedImageSize)
        public Rect Cal5x5Rectangle(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, double[] inputPosition)
        {
            Size drawingDieSize = waferMapDrawingInfo.DrawingMapDieSize; //1903
            int zoomedPerRowCount = waferMapInfo.ZoomedMapPerRowCol.Item1;
            int zoomedPerColCount = waferMapInfo.ZoomedMapPerRowCol.Item2;
            if (inputPosition == null || inputPosition.Count() < 2)
                return new Rect();

            int selectedRow, selectedCol, halfZoomedPerColCount, halfZoomedPerRowCount;
            double thisDieBoundaryX, thisDieBoundaryY, FiveDieStartingPointX, FiveDieStartingPointY;
            Point pos = new Point(inputPosition[0], inputPosition[1]);

            selectedCol = Convert.ToInt32(Math.Floor(pos.X / drawingDieSize.Width));
            selectedRow = Convert.ToInt32(Math.Floor(pos.Y / drawingDieSize.Height));

            thisDieBoundaryX = selectedCol * (drawingDieSize.Width);
            thisDieBoundaryY = selectedRow * (drawingDieSize.Height);
            halfZoomedPerColCount = Convert.ToInt32(Math.Floor(zoomedPerColCount / 2.0f));
            halfZoomedPerRowCount = Convert.ToInt32(Math.Floor(zoomedPerRowCount / 2.0f));
            FiveDieStartingPointX = thisDieBoundaryX - halfZoomedPerColCount * drawingDieSize.Width;
            FiveDieStartingPointY = thisDieBoundaryY - halfZoomedPerRowCount * drawingDieSize.Height;

            FiveDieStartingPointX = FiveDieStartingPointX < 0 ? 0 : FiveDieStartingPointX;
            FiveDieStartingPointX = FiveDieStartingPointX + drawingDieSize.Width * zoomedPerColCount > waferMapDrawingInfo.DrawingMapSize.Width ? waferMapDrawingInfo.DrawingMapSize.Width - drawingDieSize.Width * zoomedPerColCount : FiveDieStartingPointX;
            FiveDieStartingPointY = FiveDieStartingPointY < 0 ? 0 : FiveDieStartingPointY;
            FiveDieStartingPointY = FiveDieStartingPointY + drawingDieSize.Height * zoomedPerRowCount > waferMapDrawingInfo.DrawingMapSize.Height ? waferMapDrawingInfo.DrawingMapSize.Height - drawingDieSize.Height * zoomedPerRowCount : FiveDieStartingPointY;

            Rect zoomedRect = new Rect(FiveDieStartingPointX, FiveDieStartingPointY, (drawingDieSize.Width * zoomedPerColCount - 1), drawingDieSize.Height * zoomedPerRowCount - 1); //Compensate 1 pixel from last row stroke

            return zoomedRect;
        }

        public Tuple<int, int> CalSelectedRowCol(double[] cursorPosition, Tuple<int, int> mapTotalRowCol, Size drawingDieSize, Tuple<int, int> startRowCol = null, Tuple<double, double> enlargeRatio = null)
        {
            if (cursorPosition == null || cursorPosition.Count() < 2)
                return null;

            try
            {
                int row, column;
                int selectedRow, selectedCol;
                double dieSizeHeight = drawingDieSize.Height;
                double dieSizeWidth = drawingDieSize.Width;

                if (enlargeRatio != null)
                {
                    var strokeThickX = enlargeRatio.Item1;
                    var strokeThickY = enlargeRatio.Item2;
                    dieSizeHeight = (dieSizeHeight - 1) * enlargeRatio.Item2 + strokeThickY;
                    dieSizeWidth = (dieSizeWidth - 1) * enlargeRatio.Item1 + strokeThickX;
                }

                Point pos = new Point(cursorPosition[0], cursorPosition[1]);
                //selectedRow = Convert.ToInt32(Math.Floor(pos.Y / ((drawingDieSize.Height - 4) / mapTotalRowCol.Item1)));
                //selectedCol = Convert.ToInt32(Math.Floor(pos.X / ((drawingDieSize.Width - 4) / mapTotalRowCol.Item2)));
                selectedRow = Convert.ToInt32(Math.Floor(pos.Y / dieSizeHeight));
                selectedCol = Convert.ToInt32(Math.Floor(pos.X / dieSizeWidth));
                column = selectedCol + (startRowCol == null ? 0 : startRowCol.Item2);
                row = selectedRow + (startRowCol == null ? 0 : startRowCol.Item1);

                return new Tuple<int, int>(row, column);
            }
            catch (Exception e)
            {
                this.Log().ErrorFormat("UserImportListException: ", e.Message);
                return null;
            }
        }

        public Tuple<int, int> CalZoomedImageData(Size drawingDieSize)
        {
            var zoomedPerRowCount = 5;
            var zoomedPerColCount = 5;

            if (drawingDieSize.Width > drawingDieSize.Height)
            {
                double ratio = drawingDieSize.Width / drawingDieSize.Height;
                zoomedPerRowCount = Convert.ToInt32(Math.Floor(zoomedPerRowCount * ratio));
            }
            else if (drawingDieSize.Height > drawingDieSize.Width)
            {
                double ratio = drawingDieSize.Height / drawingDieSize.Width;
                zoomedPerColCount = Convert.ToInt32(Math.Floor(zoomedPerColCount * ratio));
            }

            return new Tuple<int, int>(zoomedPerRowCount, zoomedPerColCount);
        }

        public Point CalSelectedDieCenter(Tuple<int, int> selectedRowCol, Size dieSize, Tuple<int, int> mapTotalRowCol, double adjustedStroke)
        {
            //return new Point(Math.Abs((selectedRowCol.Item2 - mapTotalRowCol.Item2 + 0.5) * dieSize.Width), Math.Abs((selectedRowCol.Item1 - mapTotalRowCol.Item1 + 0.5) * dieSize.Height));
            return new Point((selectedRowCol.Item2 + 0.5) * dieSize.Width + (selectedRowCol.Item2 * adjustedStroke), (selectedRowCol.Item1 + 0.5) * dieSize.Height + (selectedRowCol.Item1 * adjustedStroke));
        }

        public Tuple<bool, List<Tuple<int, int>>> ExcludeInvalidDie(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, Tuple<int, int, int, int, short> rcDatas) //14Nov18 Prevent Advance Mapping Sending BinCode Update for Null Bin Code (Wafer Side)
        {
            bool isIncluded = false;
            List<Tuple<int, int>> startEndPerRowList = new List<Tuple<int, int>>();
            bool[] tempArray;
            Tuple<int, int> convertedValidMapEndRowCol;
            bool[][] validDiePos = waferMapInfo.ValidDiePos;

            Tuple<int, int> drawingStartRowCol = MapDataNDrawingDataConverter2(
                waferMapInfo,
                waferMapDrawingInfo,
                new Tuple<int, int>(rcDatas.Item1, rcDatas.Item2), true);

            Tuple<int, int> drawingEndRowCol = MapDataNDrawingDataConverter2(
                waferMapInfo,
                waferMapDrawingInfo,
                new Tuple<int, int>(rcDatas.Item3, rcDatas.Item4), true);

            for (int r = drawingStartRowCol.Item1; r <= drawingEndRowCol.Item1 && !isIncluded; r++)
            {
                for (int c = drawingStartRowCol.Item2; c <= drawingEndRowCol.Item2 && !isIncluded; c++)
                {
                    if (!validDiePos[r][c])
                    {
                        isIncluded = true;
                    }
                }
            }

            if (isIncluded)
            {
                int startCol = drawingStartRowCol.Item2;
                for (int r = drawingStartRowCol.Item1; r <= drawingEndRowCol.Item1; r++)
                {
                    int endPoint;
                    tempArray = new bool[drawingEndRowCol.Item2 - drawingStartRowCol.Item2 + 1];
                    Array.Copy(validDiePos[r], startCol, tempArray, 0, drawingEndRowCol.Item2 - drawingStartRowCol.Item2 + 1);
                    int index = MethodPool.FindIndexOfValueChangedInArray(tempArray, true, false);
                    if (index != -1)
                    {
                        endPoint = index + startCol;

                        if (validDiePos[r][endPoint]) //Right Half Of Circle
                        {
                            convertedValidMapEndRowCol = MapDataNDrawingDataConverter2(
                                waferMapInfo,
                                waferMapDrawingInfo,
                            new Tuple<int, int>(r, endPoint), false);
                            startEndPerRowList.Add(new Tuple<int, int>(rcDatas.Item2, convertedValidMapEndRowCol.Item2));
                        }
                        else //Left Half Of Circle
                        {
                            convertedValidMapEndRowCol = MapDataNDrawingDataConverter2(
                                waferMapInfo,
                                waferMapDrawingInfo,
                            new Tuple<int, int>(r, endPoint + 1), false);
                            startEndPerRowList.Add(new Tuple<int, int>(convertedValidMapEndRowCol.Item2, rcDatas.Item4));
                        }
                    }
                    else
                    {
                        startEndPerRowList.Add(new Tuple<int, int>(rcDatas.Item2, rcDatas.Item4));
                    }
                }
            }

            return new Tuple<bool, List<Tuple<int, int>>>(isIncluded, startEndPerRowList);
        }

        public void VerifyDiePos(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo)
        {
            var drawingMatrixRow = waferMapInfo.DrawMapData.MaxRowCol.Item1;
            var drawingMatrixCol = waferMapInfo.DrawMapData.MaxRowCol.Item2;
            var waferRows = waferMapInfo.DrawMapData.WaferRows;
            var waferCols = waferMapInfo.DrawMapData.WaferCols;

            var waferRowOffset = (int)((drawingMatrixRow - waferRows) / 2);
            var waferColOffset = (int)((drawingMatrixCol - waferCols) / 2);

            var validDiePos = new bool[drawingMatrixRow][];
            var validWaferArea = new bool[drawingMatrixRow][];

            for (int iRow = 0; iRow < drawingMatrixRow; iRow++)
            {
                validDiePos[iRow] = new bool[drawingMatrixCol];
                validWaferArea[iRow] = new bool[drawingMatrixCol];

                for (int iCol = 0; iCol < drawingMatrixCol; iCol++)
                {
                    // check within wafer ring
                    bool isWaferArea = true;
                    validWaferArea[iRow][iCol] = isWaferArea;

                    // calculate row/col of wafer. eg. a rectangular matrix panel type
                    var waferRow = iRow - waferRowOffset;
                    var waferCol = iCol - waferColOffset;
                    if (waferRow >= 0 && waferRow < waferRows
                        && waferCol >= 0 && waferCol < waferCols)
                    {
                        // set according to wafer area state
                        validDiePos[iRow][iCol] = isWaferArea;
                    }
                    else
                    {
                        // not within wafer Rows/Cols
                        validDiePos[iRow][iCol] = false;
                    }
                }
            }

            waferMapInfo.ValidDiePos = validDiePos;
            waferMapInfo.ValidWaferArea = validWaferArea;
        }

        public List<List<short>> GenerateBinCodeMatrixWithSingleBinCode(WaferMapInfo waferMapInfo, short bincode)
        {
            var binCodeMatrix = new List<List<short>>();
            var maxBinCodeMatrixRow = waferMapInfo.DrawMapData.WaferRows; //Remove Compensate 2 rows
            var maxBinCodeMatrixCol = waferMapInfo.DrawMapData.WaferCols;
            var centerOffsetFromMapX = (waferMapInfo.DrawMapData.MaxRowCol.Item2) - waferMapInfo.DrawMapData.WaferCols;
            centerOffsetFromMapX = centerOffsetFromMapX % 2 == 0 ? centerOffsetFromMapX / 2 : (int)(Math.Ceiling((double)centerOffsetFromMapX / 2));
            var centerOffsetFromMapY = (waferMapInfo.DrawMapData.MaxRowCol.Item1) - waferMapInfo.DrawMapData.WaferRows;
            centerOffsetFromMapY = centerOffsetFromMapY % 2 == 0 ? centerOffsetFromMapY / 2 : (int)(Math.Ceiling((double)centerOffsetFromMapY / 2));

            int row;
            int col;
            int maxRow = waferMapInfo.ValidDiePos.Length;
            int maxCol = waferMapInfo.ValidDiePos[0].Length;
            for (int i = 0; i < maxBinCodeMatrixRow; i++)
            {
                binCodeMatrix.Add(new List<short>());
                for (int j = 0; j < maxBinCodeMatrixCol; j++)
                {
                    row = i + centerOffsetFromMapY;
                    col = j + centerOffsetFromMapX;
                    if (row < 0
                        || col < 0
                        || row >= maxRow
                        || col >= maxCol)
                    {
                        continue;
                    }

                    if (waferMapInfo.ValidDiePos[row][col])
                    {
                        binCodeMatrix[i].Add(bincode);
                    }
                    else
                    {
                        // outside wafer
                        binCodeMatrix[i].Add(waferMapInfo.NullBinCode);
                    }
                }
            }

            return binCodeMatrix;
        }

        public List<List<short>> GenerateBinCodeDrawingMatrix(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, bool mergeFromMapFileData/*, short bincode = WaferMapInfo.NullBinCode*/)
        {
            short code;
            List<List<short>> binCodeDrawingMatrix = new List<List<short>>();
            int bcRow, bcCol;
            int rowOffset, colOffset;
            int drawingMatrixRow = waferMapInfo.DrawMapData.MaxRowCol.Item1;
            int drawingMatrixCol = waferMapInfo.DrawMapData.MaxRowCol.Item2;

            //rowOffset = mergeFromMapFileData ? (drawingMatrixRow - waferMapInfo.BinCodeMatrix.Count) / 2 : 0;
            //colOffset = mergeFromMapFileData ? (drawingMatrixCol - waferMapInfo.BinCodeMatrix[0].Count) / 2 : 0;

            rowOffset = (waferMapInfo.DrawMapData.MaxRowCol.Item1) - waferMapInfo.DrawMapData.WaferRows;
            rowOffset = rowOffset % 2 == 0 ? rowOffset / 2 : (int)Math.Floor((double)rowOffset / 2) + 1;
            colOffset = (waferMapInfo.DrawMapData.MaxRowCol.Item2) - waferMapInfo.DrawMapData.WaferCols;
            colOffset = colOffset % 2 == 0 ? colOffset / 2 : (int)Math.Floor((double)colOffset / 2) + 1;

            for (int row = 0; row < drawingMatrixRow; row++)
            {
                binCodeDrawingMatrix.Add(new List<short>());
                for (int col = 0; col < drawingMatrixCol; col++)
                {
                    bcRow = row - rowOffset;
                    bcCol = col - colOffset;
                    if (!waferMapInfo.ValidWaferArea[row][col])
                    {
                        code = WaferMapInfo.NonWaferCode;
                        if (mergeFromMapFileData)// update bincode from map file at outside wafer area
                        {
                            if (bcRow >= 0 && bcCol >= 0 && bcRow < waferMapInfo.BinCodeMatrix.Count && bcCol < waferMapInfo.BinCodeMatrix[0].Count)
                            {
                                if (waferMapInfo.BinCodeMatrix[bcRow][bcCol] != waferMapInfo.BinCodeMatrix[0][0])
                                {
                                    code = waferMapInfo.BinCodeMatrix[bcRow][bcCol];
                                    waferMapInfo.ValidWaferArea[row][col] = true;
                                    waferMapInfo.ValidDiePos[row][col] = true;
                                }
                            }
                        }
                    }
                    else if (!waferMapInfo.ValidDiePos[row][col])
                    {
                        // within wafer radius but not valid die
                        code = waferMapInfo.EmptyCode;
                        if (mergeFromMapFileData)// update bincode from map at invalid die pos
                        {
                            if (bcRow >= 0 && bcCol >= 0 && bcRow < waferMapInfo.BinCodeMatrix.Count && bcCol < waferMapInfo.BinCodeMatrix[0].Count)
                            {
                                if (waferMapInfo.BinCodeMatrix[bcRow][bcCol] != waferMapInfo.BinCodeMatrix[0][0])
                                {
                                    code = waferMapInfo.BinCodeMatrix[bcRow][col];
                                    waferMapInfo.ValidDiePos[row][col] = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        // if (mergeFromMapFileData)
                        // {
                            //bcRow = row - rowOffset;
                            //bcCol = col - colOffset;
                            if (((bcRow >= 0 && bcCol >= 0)
                                && (bcRow < waferMapInfo.BinCodeMatrix.Count 
                                    && bcCol < waferMapInfo.BinCodeMatrix[0].Count)))
                            {
                                // row / col within map boundary
                                code = waferMapInfo.BinCodeMatrix[bcRow][bcCol];
                            }
                            else
                            {
                                // row / col exceed map boundary
                                code = waferMapInfo.EmptyCode;
                            }
                        //}
                        //else
                        //{
                        //    /// Condition : ValidDiePos = true && ValidWaferArea == true
                        //    // init all to Empty code first if no map file
                        //    code = waferMapInfo.EmptyCode;
                        //}
                    }
                    binCodeDrawingMatrix[row].Add(code);
                }
            }
            return binCodeDrawingMatrix;
        }

        public SortedList<short, int> AssignBinCounter(WaferMapInfo waferMapInfo)
        {
            var binCounters = waferMapInfo.SelectedBinCounters;
            foreach (short bincode in binCounters.Keys.ToList()) //Jannex Decision Needed
                binCounters[bincode] = 0;

            for (int row = 0; row < waferMapInfo.BinCodeMatrix.Count; row++) //Do we need to use drawing instead of Map Matrix??
            {
                for (int col = 0; col < waferMapInfo.BinCodeMatrix[0].Count; col++)
                {
                    var bin = waferMapInfo.BinCodeMatrix[row][col];
                    if (binCounters.ContainsKey(bin))
                        binCounters[bin]++;
                }
            }

            return binCounters;
        }

        /// <summary>
        /// The EditMapBinCodeMatrix
        /// </summary>
        /// <param name="binCode">The <see cref="char"/></param>
        /// <param name="rowCols">The <see cref="Tuple{int, int}"/></param>
        /// <param name="binCodeMatrix">The <see cref="List{List{char}}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public Tuple<int, int, int, int, short> EditBatchOfDies(List<List<short>> binCodeMatrix, Tuple<int, int>[] rowCols, short binCode, short nullBinCode, MapEditMode mapEditMode)
        {

            Tuple<int, int> startRC, endRC;
            short newBinCode;

            //get start die position and end die position
            switch (mapEditMode)
            {
                case MapEditMode.SingleSet:
                case MapEditMode.SingleReset:
                    startRC = endRC = rowCols[0];
                    break;

                case MapEditMode.GroupSet:
                case MapEditMode.GroupReset:

                    int minR = Math.Min(rowCols[0].Item1, rowCols[1].Item1);
                    int maxR = Math.Max(rowCols[0].Item1, rowCols[1].Item1);
                    int minC = Math.Min(rowCols[0].Item2, rowCols[1].Item2);
                    int maxC = Math.Max(rowCols[0].Item2, rowCols[1].Item2);
                    startRC = new Tuple<int, int>(minR, minC);
                    endRC = new Tuple<int, int>(maxR, maxC);
                    break;

                case MapEditMode.LastUnitSet:
                case MapEditMode.LastUnitReset:
                    {
                        int lastrow = binCodeMatrix.Count;
                        int lastcolumn = binCodeMatrix[0].Count;

                        startRC = rowCols[0];
                        endRC = new Tuple<int, int>(lastrow - 1, lastcolumn - 1);
                        break;
                    }
                default:
                    return null;
            }

            //get bincode to update
            switch (mapEditMode)
            {
                //case MapEditMode.SingleReset:
                //case MapEditMode.GroupReset:
                //case MapEditMode.LastUnitReset:
                //    newBinCode = WaferMapInfo.MapData.device.nullbin;
                //    break;
                case MapEditMode.SingleSet:
                case MapEditMode.GroupSet:
                case MapEditMode.LastUnitSet:
                    newBinCode = binCode;
                    break;

                default:
                    newBinCode = nullBinCode;
                    break;
            }

            // revise to use new design (just set 1st and last point)
            //startRC = MapDataNDrawingDataConverter(new Tuple<int, int>(startRC.Item1, startRC.Item2), false);
            //endRC = MapDataNDrawingDataConverter(new Tuple<int, int>(endRC.Item1, endRC.Item2), false);
            //EditedAdvBincode = new Tuple<int, int, int, int, short>(startRC.Item1, startRC.Item2, endRC.Item1, endRC.Item2, newBinCode);

            //Rearranged results
            return new Tuple<int, int, int, int, short>(startRC.Item1, startRC.Item2, endRC.Item1, endRC.Item2, newBinCode);

            //SetBinCounter();
            //return true;
        }

        public List<Tuple<int, int>> UpdateBinCodeMatrix(WaferMapInfo waferMapInfo, WaferMapDrawingInfo waferMapDrawingInfo, short binCode, Tuple<int, int>[] rowCols, MapEditMode mapEditMode, bool bOverWriteRejectCode = true)
        {
            List<Tuple<int, int>> UpdatedRowCols = new List<Tuple<int, int>>();
            Tuple<int, int> startRC = null;
            Tuple<int, int> endRC = null;
            startRC = new Tuple<int, int>(rowCols[0].Item1, rowCols[0].Item2);
            endRC = new Tuple<int, int>(rowCols[1].Item1, rowCols[1].Item2);

            //update dies
            for (int r = startRC.Item1; r <= endRC.Item1; r++)
            {
                for (int c = startRC.Item2; c <= endRC.Item2; c++)
                {
                    var mapRowCol = MapDataNDrawingDataConverter2(
                        waferMapInfo,
                        waferMapDrawingInfo,
                        new Tuple<int, int>(r, c), true);

                    if (waferMapInfo.IsValidDiePos(mapRowCol.Item1, mapRowCol.Item2))
                    {
                        //oldBinCode = binCodeMatrix[r][c];
                        if (bOverWriteRejectCode)
                        {
                            waferMapInfo.BinCodeMatrix[r][c] = binCode;
                            UpdatedRowCols.Add(new Tuple<int, int>(r, c));
                        }
                        else
                        {
                            var oldBinCode = waferMapInfo.BinCodeMatrix[r][c];
                            var pickmode = waferMapInfo.DrawMapData.Bins[oldBinCode].Item2;
                            if ((pickmode[0x01] == true) || (pickmode[0x02] == true))
                            {
                                waferMapInfo.BinCodeMatrix[r][c] = binCode;
                                UpdatedRowCols.Add(new Tuple<int, int>(r, c));
                            }
                        }
                    }
                }

                if (mapEditMode == MapEditMode.LastUnitSet || mapEditMode == MapEditMode.LastUnitReset)
                {
                    int startRow = startRC.Item1;
                    startRC = new Tuple<int, int>(startRow, 0);
                }
            }

            return UpdatedRowCols;
        }

        #endregion Public Methods

        #region Events & Delegates

        public event PropertyChangedEventHandlerEx<object> PropertyChangedEx;

        #endregion Events & Delegates
    }
}
