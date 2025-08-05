using MitLib.Infrastructure.PackageDatas;
using MitLib.Modules.WaferMap.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;

namespace MitLib.Modules.WaferMap.Service
{
    [Export(typeof(IMapDataService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class MapDataService : IMapDataService
    {
        #region Fields

        private int m_maxPkgRow, m_maxPkgCol;
        private double m_waferRadius;
        private double m_stripX;
        private double m_stripY;
        private bool[][] m_validDiePos, m_validWaferArea;
        private const char EmptyCode = (char)36;
        private const char NonWaferCode = (char)0;
        private List<List<char>> m_matrixToDraw = new List<List<char>>();

        #endregion Fields

        public List<List<char>> GenerateBinCodeMatrixForDrawing(PackageInfo pkg, char bincode = EmptyCode)
        {
            char code;
            List<List<char>> binCodeMatrix = new List<List<char>>();

            ResetPkgData(pkg);
            SetDrawingPosValidity(pkg);

            for (int row = 0; row < m_maxPkgRow; row++)
            {
                binCodeMatrix.Add(new List<char>());
                for (int col = 0; col < m_maxPkgCol; col++)
                {
                    if (!m_validWaferArea[row][col])
                        code = /*NonWaferCode;*/EmptyCode;
                    else if (!m_validDiePos[row][col])
                        code = EmptyCode;
                    else
                        code = bincode;
                    binCodeMatrix[row].Add(code);
                }
            }
            m_matrixToDraw = binCodeMatrix;

            return ExtractMapFileData(pkg);
        }

        #region Private Methods

        private void ResetPkgData(PackageInfo pkg)
        {
            /*
             m_waferRadius = (pkg.WaferSize - pkg.WaferEdgeClearance * 2) / 2;
             double radiusPower2 = Math.Pow(m_waferRadius, 2);
             m_maxPkgRow = (int)((Math.Sqrt(radiusPower2 - Math.Pow(pkg.DieSizeX / 2, 2)) * 2 + pkg.DieGapX) / (pkg.DieSizeY + pkg.DieGapY));
             m_maxPkgCol = (int)((Math.Sqrt(radiusPower2 - Math.Pow(pkg.DieSizeY / 2, 2)) * 2 + pkg.DieGapY) / (pkg.DieSizeX + pkg.DieGapX));
             */

            m_stripX = pkg.StripSizeX / pkg.NumOfIsland;
            m_stripY = pkg.StripSizeY;
            m_maxPkgCol = (int)(m_stripX / (pkg.DieSizeX + pkg.DieGapX));
            m_maxPkgRow = (int)(m_stripY / (pkg.DieSizeY + pkg.DieGapY));

            if (m_maxPkgCol <= 0 || m_maxPkgRow <= 0)
                return;

            //rectify row & col number in package if oversized
            pkg.NumofWaferRow = Math.Min(pkg.NumofWaferRow, m_maxPkgRow);
            pkg.NumofWaferCol = Math.Min(pkg.NumofWaferCol, m_maxPkgCol);
        }

        private void SetDrawingPosValidity(PackageInfo pkg)
        {
            double halfColsX, halfRowsY;
            double x1, x2, y1, y2, xToCenter, yToCenter;
            int fakeRows, fakeCols;
            int rows, cols;
            bool isWaferArea;
            double halfEdgeRows, halfEdgeCols;

            //init array
            m_validDiePos = new bool[m_maxPkgRow][];
            m_validWaferArea = new bool[m_maxPkgRow][];
            halfColsX = (m_maxPkgCol * (pkg.DieSizeX + pkg.DieGapX) - pkg.DieGapX) / 2;
            halfRowsY = (m_maxPkgRow * (pkg.DieSizeY + pkg.DieGapY) - pkg.DieGapY) / 2;

            fakeRows = ((m_maxPkgRow - pkg.NumofWaferRow) % 2 == 0) ? m_maxPkgRow : m_maxPkgRow - 1;
            fakeCols = ((m_maxPkgCol - pkg.NumofWaferCol) % 2 == 0) ? m_maxPkgCol : m_maxPkgCol - 1;

            halfEdgeRows = (fakeRows - pkg.NumofWaferRow) / 2;
            halfEdgeCols = (fakeCols - pkg.NumofWaferCol) / 2;

            for (int row = 0; row < m_maxPkgRow; row++)
            {
                m_validDiePos[row] = new bool[m_maxPkgCol];
                m_validWaferArea[row] = new bool[m_maxPkgCol];

                for (int col = 0; col < m_maxPkgCol; col++)
                {
                    x1 = Math.Abs(col * (pkg.DieSizeX + pkg.DieGapX) - halfColsX);
                    x2 = Math.Abs(col * (pkg.DieSizeX + pkg.DieGapX) + pkg.DieSizeX - halfColsX);
                    y1 = Math.Abs(row * (pkg.DieSizeY + pkg.DieGapY) - halfRowsY);
                    y2 = Math.Abs(row * (pkg.DieSizeY + pkg.DieGapY) + pkg.DieSizeY - halfRowsY);
                    xToCenter = (x1 > x2) ? x1 : x2;
                    yToCenter = (y1 > y2) ? y1 : y2;
                    isWaferArea = true;

                    rows = row + 1; cols = col + 1;
                    if (isWaferArea)
                    {
                        if (cols < fakeCols / 2 && cols > halfEdgeCols || cols >= fakeCols / 2 && (fakeCols - cols) >= halfEdgeCols)
                        {
                            if (rows < fakeRows / 2 && rows > halfEdgeRows || rows >= fakeRows / 2 && (fakeRows - rows) >= halfEdgeRows)
                                m_validDiePos[row][col] = true;
                            else
                                m_validDiePos[row][col] = false;
                        }
                        else
                            m_validDiePos[row][col] = false;
                    }
                    m_validWaferArea[row][col] = isWaferArea;
                }
            }
        }

        private List<List<char>> ExtractMapFileData(PackageInfo pkg)
        {
            if (!m_matrixToDraw.Any())
                return null;

            List<List<char>> bincodes = new List<List<char>>();
            int rowOffset = (m_maxPkgRow - pkg.NumofWaferRow) / 2;
            int colOffset = (m_maxPkgCol - pkg.NumofWaferCol) / 2;
            int bcRow, bcCol;

            for (int r = 0; r < pkg.NumofWaferRow; r++)
            {
                bincodes.Add(new List<char>());
                for (int c = 0; c < pkg.NumofWaferCol; c++)
                {
                    bcRow = r + rowOffset;
                    bcCol = c + colOffset;

                    bincodes[r].Add(m_matrixToDraw[bcRow][bcCol]);
                }
            }
            return bincodes;
        }

        #endregion Private Methods
    }
}