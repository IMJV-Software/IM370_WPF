using MitLib.Modules.Wafer.Data;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MitLib.Modules.Wafer.Helpers
{
    public class ULTMapDrawingHelper
    {
        private WriteableBitmap wbm;

        public BitmapSource DrawMap(List<List<ULTBinInfo>> uLTBins, IDictionary<short, ULTModule> appsModules, IDictionary<string, ULTModule> goodAndNullModules, System.Drawing.Size mapSize, System.Drawing.Size drawingDieSize)
        {
            bool switchX = false;
            bool switchY = false;
            int imgWidth = (int)mapSize.Width;
            int imgHeight = (int)mapSize.Height;
            int binCodeDrawingMatrixRowElementCount = uLTBins.Count;
            int binCodeDrawingMatrixColElementCount = uLTBins[0].Count;

            int strideeeee = ((imgWidth * 32 + 31) & ~31) / 8;
            //Int32[,] pixels2d = new Int32[imgHeight,imgWidth];
            //Int32[] pixels1d = new int[imgHeight * imgWidth];
            byte[] pixels1d = new byte[imgHeight * strideeeee];
            //GCHandle gCHandle = GCHandle.Alloc(pixels1d, GCHandleType.Pinned);
            //IntPtr pointer = gCHandle.AddrOfPinnedObject();

            try
            {
                for (int row = 0; row < binCodeDrawingMatrixRowElementCount; row++)
                {
                    for (int col = 0; col < binCodeDrawingMatrixColElementCount; col++)
                    {
                        var sr = (int)(row * drawingDieSize.Height);
                        var sc = (int)(col * drawingDieSize.Width);
                        var er = (int)(row * drawingDieSize.Height + drawingDieSize.Height);
                        var ec = (int)(col * drawingDieSize.Width + drawingDieSize.Width);

                        int colorInt = 0;
                        var ultBin = uLTBins[row][col];
                        if (ultBin == null)
                        {
                            return null;
                        }
                        var dieType = GetULTDieType(uLTBins[row][col]);
                        switch (dieType)
                        {
                            case DieType.Null:
                                {
                                    colorInt = goodAndNullModules["Null"].MainColorInt;
                                }
                                break;

                            case DieType.GoodUnit:
                                {
                                    colorInt = goodAndNullModules["Good"].MainColorInt;
                                }
                                break;

                            case DieType.RejectUnit:
                                {
                                    short shKey = GetAppModuleIndex(appsModules, ultBin.PCNoInt, ultBin.AppCodeInt);

                                    if (appsModules[shKey].IsShow ||
                                        appsModules[shKey].RejectCodes[ultBin.RejectCodeInt].IsShow)
                                    {
                                        colorInt = appsModules[shKey].RejectCodes[ultBin.RejectCodeInt].ColorInt;
                                    }
                                    else
                                    {
                                        colorInt = goodAndNullModules["Good"].MainColorInt;
                                    }
                                }
                                break;
                        }

                        if (row != binCodeDrawingMatrixRowElementCount - 1 && col != binCodeDrawingMatrixColElementCount - 1)
                        {
                            var dieTypeX = GetULTDieType(uLTBins[row][col + 1]);
                            var dieTypeY = GetULTDieType(uLTBins[row + 1][col]);

                            switchX = dieType != dieTypeX;
                            switchY = dieType != dieTypeY;
                        }
                        else
                        {
                            switchX = false;
                            switchY = false;
                        }

                        for (int startRow = sr; startRow < er; startRow++)
                        {
                            for (int startCol = sc; startCol < ec; startCol++)
                            {
                                if (dieType != DieType.Null && startRow == er - 1)
                                {
                                    //pixels2d[startRow, startCol] = 0;
                                    //pixels1d[startRow * imgWidth + startCol] = 0;
                                    AssignValuesToArray(pixels1d, startRow, startCol, strideeeee, 0);
                                    continue;
                                }

                                if (dieType != DieType.Null && startCol == ec - 1)
                                {
                                    //pixels2d[startRow, startCol] = 0;
                                    //pixels1d[startRow * imgWidth + startCol] = 0;
                                    AssignValuesToArray(pixels1d, startRow, startCol, strideeeee, 0);

                                    continue;
                                }

                                if (switchY && startRow == er - 1)
                                {
                                    //pixels2d[startRow, startCol] = 0;
                                    //pixels1d[startRow * imgWidth + startCol] = 0;
                                    AssignValuesToArray(pixels1d, startRow, startCol, strideeeee, 0);

                                    continue;
                                }

                                if (switchX && startCol == ec - 1)
                                {
                                    //pixels2d[startRow, startCol] = 0;
                                    //pixels1d[startRow * imgWidth + startCol] = 0;
                                    AssignValuesToArray(pixels1d, startRow, startCol, strideeeee, 0);

                                    continue;
                                }

                                //pixels2d[startRow, startCol] = ColorToInt(bins[binCodeDrawingMatrix[row][col]].Item1.BinColor.Color);
                                //pixels2d[startRow, startCol] = bins[binCodeDrawingMatrix[row][col]].Item1.BinColorInt;
                                //pixels2d[startRow, startCol] = bcc.BinColorInt;
                                //pixels2d[startRow, startCol] = bins[bincode].Item1.BinColorInt;

                                //pixels2d[startRow, startCol] = colorInt;
                                //pixels1d[startRow * imgWidth + startCol] = colorInt;
                                AssignValuesToArray(pixels1d, startRow, startCol, strideeeee, colorInt);
                            }
                        }
                    }
                }

                //int index = 0;
                //for (int row = 0; row < pixels2d.GetLength(0); row++)
                //{
                //    for (int col = 0; col < pixels2d.GetLength(1); col++)
                //    {
                //        pixels1d[index++] = pixels2d[row, col];
                //    }
                //}
                //pixels2d = null;
                //GC.Collect();

                //BitmapSource bmps = BitmapSource.Create(imgWidth, imgHeight, 96, 96, PixelFormats.Bgr32, null, pixels1d, strideeeee);
                //return bmps;

                wbm = new WriteableBitmap(imgWidth, imgHeight, 96, 96, PixelFormats.Pbgra32, null);
                wbm.WritePixels(new Int32Rect(0, 0, imgWidth, imgHeight), pixels1d, strideeeee, 0);
                return wbm;

                /*jannex
                rGB32BitmapSource = new RGB32BitmapSource(imgWidth, imgHeight, pointer, pixels1d.Length, strideeeee);

                return rGB32BitmapSource;
                */
            }
            finally
            {
                pixels1d = null;
                //pixels2d = null;
                //if (gCHandle.IsAllocated)
                //    gCHandle.Free();
                //GC.Collect();
            }
        }

        public WriteableBitmap UpdateDiesColor(ULTMapInfo uLTMapInfo, ULTMapDrawingInfo uLTMapDrawingInfo, params Tuple<int, int, int>[] rowcolBinColorInts)
        {
            int bmsWidth = wbm.PixelWidth;
            int bmsHeight = wbm.PixelHeight;
            var dieHeight = uLTMapDrawingInfo.DrawingDieSize.Height;
            var dieWidth = uLTMapDrawingInfo.DrawingDieSize.Width;

            int stride = ((bmsWidth * 32 + 31) & ~31) / 8; //Width * byte/pixels

            try
            {
                wbm.Lock();

                foreach (var rowcolBinColor in rowcolBinColorInts)
                {
                    int row = rowcolBinColor.Item1;
                    int col = rowcolBinColor.Item2;
                    byte[] colorBytes = BitConverter.GetBytes(rowcolBinColor.Item3);

                    unsafe
                    {
                        int pBackBuffer = (int)wbm.BackBuffer;

                        var sr = (int)(row * dieHeight);
                        var sc = (int)(col * dieWidth);
                        var er = (int)(row * dieHeight + dieHeight - 1);//Exclude Stroke
                        var ec = (int)(col * dieWidth + dieWidth - 1);//Exclude Stroke

                        for (int y = sr; y < er; y++)
                        {
                            for (int x = sc; x < ec; x++)
                            {
                                byte* destPtr = (byte*)(pBackBuffer + y * wbm.BackBufferStride + x * 4);
                                *(destPtr++) = colorBytes[0];
                                *(destPtr++) = colorBytes[1];
                                *(destPtr++) = colorBytes[2];
                                *(destPtr++) = 255;
                            }
                        }
                    }
                }
                wbm.AddDirtyRect(new Int32Rect(0, 0, wbm.PixelWidth, wbm.PixelHeight));
                return wbm;
            }
            finally
            {
                wbm.Unlock();
            }
        }

        private DieType GetULTDieType(ULTBinInfo uLTBinInfo)
        {
            if (uLTBinInfo.RejectCodeInt == 0)
            {
                if ((uLTBinInfo.BinCodeInt == 0) &&
                    (uLTBinInfo.ReelNumberInt == 0) && (uLTBinInfo.PocketNumberInt == 0))
                {
                    return DieType.Null;
                }
                else
                {
                    return DieType.GoodUnit;
                }
            }
            else
            {
                return DieType.RejectUnit;
            }
        }

        private unsafe void AssignValuesToArray(Array pixels, int row, int col, int stride, int colorInt)
        {
            byte[] colorBytes = BitConverter.GetBytes(colorInt);
            fixed (byte* arrPtr = (byte[])pixels)
            {
                byte* ptrBegin = arrPtr + row * stride + col * 4;
                *(ptrBegin++) = colorBytes[0]; //b
                *(ptrBegin++) = colorBytes[1]; //g
                *(ptrBegin++) = colorBytes[2]; //r
                *(ptrBegin++) = 255;
            }
        }

        private short GetAppModuleIndex(IDictionary<short, ULTModule> AppModules, short shPCNo, short shAppNo)
        {
            // Search for index of correct module based on PC No and App No
            short shKey = 0;
            foreach (var appModule in AppModules)
            {
                if (((appModule.Value.PCNo - 1) == shPCNo) && (appModule.Value.AppNo == shAppNo))
                {
                    break;
                }

                shKey++;
            }
            //

            if (shKey >= AppModules.Count)
            {
                shKey = 0;
            }

            return shKey;
        }
    }

    public enum DieType
    {
        GoodUnit = 0,
        RejectUnit,
        Null
    }
}