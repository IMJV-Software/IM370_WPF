using MitLib.Infrastructure.Logging;
using MitLib.Modules.Wafer.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MitLib.Modules.Wafer.Helpers
{
    public class ULTMapDataHelper
    {
        private bool m_bPickDegree = false;
        public Size CalDrawingDieSize(ULTMapInfo uLTMapInfo)
        {
            int dieHeight, dieWidth;
            
            if (uLTMapInfo.DeviceHeight == 0.0)
            {
                // force a value to avoid crash
                uLTMapInfo.DeviceHeight = 0.8;
            }

            if (uLTMapInfo.DeviceWidth == 0.0)
            {
                // force a value to avoid crash
                uLTMapInfo.DeviceWidth = 0.8;
            }

            double ratio = uLTMapInfo.DeviceHeight / uLTMapInfo.DeviceWidth;
      
            int shortEdgePixels = (uLTMapInfo.MaxRows > 400 || uLTMapInfo.MaxCols > 400) ? 5 : 10;
            shortEdgePixels = (uLTMapInfo.MaxRows > 800 || uLTMapInfo.MaxCols > 800) ? 3 : shortEdgePixels;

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

        public Size RotateDrawingDieSize(ULTMapInfo uLTMapInfo, ULTMapDrawingInfo uLTMapDrawingInfo)
        {
            var rotateDegree = GetRotatedegree(uLTMapInfo);
            if (rotateDegree == 90 || rotateDegree == 270)
                return new Size(uLTMapDrawingInfo.DrawingDieSize.Height, uLTMapDrawingInfo.DrawingDieSize.Width);

            return uLTMapDrawingInfo.DrawingDieSize;
        }

        public Size CalDrawingMapSize(ULTMapInfo uLTMapInfo, ULTMapDrawingInfo uLTMapDrawingInfo)
        {
            int maxrow = uLTMapInfo.MaxRows;
            int maxcol = uLTMapInfo.MaxCols;
            var rotateDegree = GetRotatedegree(uLTMapInfo);
            if (rotateDegree == 90 || rotateDegree == 270)
            {
                maxrow = uLTMapInfo.MaxCols;
                maxcol = uLTMapInfo.MaxRows;
            }
           return new Size(maxcol * uLTMapDrawingInfo.DrawingDieSize.Width,
                maxrow * uLTMapDrawingInfo.DrawingDieSize.Height);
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

                System.Windows.Point pos = new System.Windows.Point(cursorPosition[0], cursorPosition[1]);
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

        public int GetAmplificationFactor(ULTMapInfo uLTMapInfo)
        {
            bool isXShorter = (uLTMapInfo.MaxRows > uLTMapInfo.MaxCols) ? false : true;
            int minDieShortEdgeNumberToDisplay = (Math.Min(uLTMapInfo.MaxRows, uLTMapInfo.MaxCols) > 20) ? 20 : Math.Min(uLTMapInfo.MaxRows, uLTMapInfo.MaxCols);

            return (isXShorter) ? (int)Math.Ceiling((double)uLTMapInfo.MaxCols / minDieShortEdgeNumberToDisplay) : (int)Math.Ceiling((double)uLTMapInfo.MaxRows / minDieShortEdgeNumberToDisplay);
        }

        public Tuple<List<ScaleNumber>, List<ScaleNumber>> GenerateMapScaleAxes(ULTMapInfo uLTMapInfo)
        {
            int drawingMatrixCol = uLTMapInfo.MaxCols;
            int drawingMatrixRow = uLTMapInfo.MaxRows;
            List<ScaleNumber> horiScale = new List<ScaleNumber>();
            List<ScaleNumber> VertiScale = new List<ScaleNumber>();

            for (int i = 0; i < drawingMatrixCol; i++)
            {
                horiScale.Add(new ScaleNumber(i.ToString()));
            }
            for (int i = 0; i < drawingMatrixRow; i++)
            {
                VertiScale.Add(new ScaleNumber(i.ToString()));
            }

            return new Tuple<List<ScaleNumber>, List<ScaleNumber>>(horiScale, VertiScale);
        }
        /// <summary>
        /// UltRotateBinCodeMatrix
        /// </summary>
        /// <param name="orgMatrix"></param>
        /// <param name="_rotatedegree"></param>
        /// <returns></returns>
        public List<List<ULTBinInfo>> UltRotateBinCodeMatrix(ULTMapInfo uLTMapInfo)
        {
            int row = 0, col = 0;
            int rotateDegree = 0;
            var orgMatrix = uLTMapInfo.ULTBins;
            row = orgMatrix.Count();
            col = orgMatrix[0].Count();

            rotateDegree = GetRotatedegree(uLTMapInfo);
            //rotate old bincode to create new 1D bincode array
            ULTBinInfo[] oldArray1D = orgMatrix.Select(Enumerable.ToArray).ToArray().SelectMany(item => item).ToArray();
            ULTBinInfo[] newArray1D = new ULTBinInfo[row * col];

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
            ULTBinInfo[][] newArray = new ULTBinInfo[row][];
            for (int i = 0; i < row; i++)
                newArray[i] = new ULTBinInfo[col];

            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < col; c++)
                    newArray[r][c] = newArray1D[r * col + c];
            }

            //map bincode matrix
            List<List<ULTBinInfo>> rotatedMatrix = newArray.Select(a => a.ToList()).ToList();
            return rotatedMatrix;
        }

        public void SetPickDegreeEnable(bool bPickDegreeEnable = false)
        {
            m_bPickDegree = bPickDegreeEnable;
        }

        private int GetRotatedegree(ULTMapInfo uLTMapInfo)
        {
            int pickdeg = m_bPickDegree ? uLTMapInfo.PickDegree : 0;
            return Math.Abs(uLTMapInfo.Notch - pickdeg);
        }
    }
}