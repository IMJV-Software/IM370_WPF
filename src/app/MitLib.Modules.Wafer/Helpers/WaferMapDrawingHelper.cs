// --------------------------------------------------------------------------------------------------------------------
// <copyright file="wafermapdrawing.cs" company="MIT">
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
    using MitLib.Modules.Wafer.Data;
    using MitLib.Infrastructure.Logging;
    using MitLib.Utility;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;
    using System.Collections.Specialized;
    using MitLib.Infrastructure.Models;
    using System.Diagnostics;

    /// <summary>
    /// Defines the <see cref="WaferMapDrawingHelper" />
    /// </summary>
    public class WaferMapDrawingHelper
    {
        #region Fields & Constant

        #region Private Fields

        private Size m_drawingDieSize = new Size();

        private int m_mapRowStride, m_mapBytePerPixel;

        private WriteableBitmap wbm;

        #endregion Private Fields

        #endregion Fields & Constant

        #region Private Methods

        /// <summary>
        /// use WirteableBitmapEX to draw wafer: Draw by retangle until 800x800 map
        /// </summary>
        /// <param name="binCodeDrawingMatrix"></param>
        /// <param name="validDiePos"></param>
        /// <param name="bins"></param>
        /// <param name="mapSize"></param>
        /// <param name="drawingDieSize"></param>
        /// <param name="nullBinCode"></param>
        /// <returns></returns>

        public BitmapSource DrawMap(List<List<short>> binCodeDrawingMatrix,
                                    bool[][] validDiePos,
                                    Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> bins,
                                    Size mapSize,
                                    Size drawingDieSize,
                                    Tuple<int, int> DrawingOffsetSize,
                                    short nullBinCode = WaferMapInfo.NonWaferCode)
        {
            int imgWidth = (int)(mapSize.Width);
            int imgHeight = (int)(mapSize.Height);
            int binCodeDrawingMatrixRowElementCount = binCodeDrawingMatrix.Count + DrawingOffsetSize.Item1;
            int binCodeDrawingMatrixColElementCount = binCodeDrawingMatrix[0].Count + DrawingOffsetSize.Item2;

            wbm = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            wbm = BitmapFactory.New(imgWidth, imgHeight);
            var colorInt = 0;
            var binCode = 0;
            var isValid = false;
            byte[] colorBytes;
            Color colorRGB;
            System.Windows.Media.Color br = new System.Windows.Media.Color();

            try
            {
                using (wbm.GetBitmapContext())
                {
                    for (int row = 0; row < binCodeDrawingMatrixRowElementCount; row++)
                    {
                        for (int col = 0; col < binCodeDrawingMatrixColElementCount; col++)
                        {
                            br = new System.Windows.Media.Color();
                            isValid = false;
                            if (row >= DrawingOffsetSize.Item1 && col >= DrawingOffsetSize.Item2)
                            {
                                colorInt = bins[binCodeDrawingMatrix[row - DrawingOffsetSize.Item1][col - DrawingOffsetSize.Item2]].Item1.BinColorInt;
                                binCode = binCodeDrawingMatrix[row - DrawingOffsetSize.Item1][col - DrawingOffsetSize.Item2];
                                isValid = validDiePos[row - DrawingOffsetSize.Item1][col - DrawingOffsetSize.Item2];

                                colorBytes = BitConverter.GetBytes(colorInt);
                                colorRGB = Color.FromRgb(colorBytes[2], colorBytes[1], colorBytes[0]);
                                br = colorRGB;
                            }

                            int x = (int)(col * drawingDieSize.Width);
                            int y = (int)(row * drawingDieSize.Height);
                            /// draw a die rectangle pixels
                            //if (row < DrawingOffsetSize.Item1 || col < DrawingOffsetSize.Item2)
                            //{
                            //    wbm.FillRectangle(x, y, ((int)drawingDieSize.Width + x), ((int)drawingDieSize.Height + y), br);
                            //    wbm.DrawRectangle(x, y, ((int)drawingDieSize.Width - 1 + x), ((int)drawingDieSize.Height - 1 + y), br);
                            //}
                            if (isValid)
                            {
                                wbm.FillRectangle(x, y, ((int)drawingDieSize.Width - 1 + x), ((int)drawingDieSize.Height - 1 + y), br);
                                wbm.DrawRectangle(x, y, ((int)drawingDieSize.Width - 1 + x), ((int)drawingDieSize.Height - 1 + y), Colors.Black);
                            }
                            else 
                            {
                                wbm.FillRectangle(x, y, ((int)drawingDieSize.Width + x), ((int)drawingDieSize.Height + y),br);
                            }
                            ///
                        }
                    }
                }
                return wbm;
            }
            catch { return wbm; }

        }
        #endregion Wafermap Draw by Rectangle
        /// <summary>
        /// draw a pixel
        /// </summary>
        /// <param name="pixels"></param>
        /// <param name="rowPixel">pixel row</param>
        /// <param name="colPixel">pixel col</param>
        /// <param name="stride"></param>
        /// <param name="colorRGB">RGB color code</param>
        private unsafe void AssignValuesToArray(Array pixels, int rowPixel, int colPixel, int stride, Color colorRGB)
        {
            fixed (byte* arrPtr = (byte[])pixels)
            {
                byte* ptrBegin = arrPtr + rowPixel * stride + colPixel * 4;
                *(ptrBegin++) = colorRGB.B; // b
                *(ptrBegin++) = colorRGB.G; // g
                *(ptrBegin++) = colorRGB.R; // r
                *(ptrBegin++) = colorRGB.A;// 255;  // alpha
            }
        }

        #region Public Methods

        public WriteableBitmap UpdateDiesColor(WaferMapInfo wafermapinfo, params Tuple<int, int, Color>[] rowcolBinColors)
        {
            int iCount = 0;
            foreach (var rowcolBinColor in rowcolBinColors)
            {
                rowcolBinColors[iCount] = new Tuple<int, int, Color>(rowcolBinColor.Item1 + wafermapinfo.DrawMapData.DrawingOffsetSize.Item1, rowcolBinColor.Item2 + wafermapinfo.DrawMapData.DrawingOffsetSize.Item2, rowcolBinColor.Item3);
                ++iCount;
            }
           
            int bmsWidth = wbm.PixelWidth;
            int bmsHeight = wbm.PixelHeight;
            var dieHeight = wafermapinfo.DrawMapData.DrawingDieSize.Height;
            var dieWidth = wafermapinfo.DrawMapData.DrawingDieSize.Width;

            int stride = ((bmsWidth * 32 + 31) & ~31) / 8; //Width * byte/pixels

            //try
            {
                TimeSpan timeout = new TimeSpan(0, 0, 0, 0, 500);
                int nRetry = 1;
                int matrixRow = 0;
                int matrixCol = 0;
                if (rowcolBinColors != null && rowcolBinColors.Length > 0)
                {
                    matrixRow = rowcolBinColors[0].Item1;
                    matrixCol = rowcolBinColors[0].Item2;
                }
                else
                {
                    return wbm;
                }

                try
                {
                    while (!wbm.TryLock(timeout))
                    {
                        if (nRetry-- == 0)
                        {
                            // fail to lock, skip update
                            this.Log().DebugFormat("UpdateDiesColor({0},{1}) TryLock failed", matrixRow, matrixCol);
                            return wbm;
                        }
                        // retry lock
                        this.Log().DebugFormat("UpdateDiesColor({0},{1}) TryLock retry {2}", matrixRow, matrixCol, nRetry);
                    }

                }
                catch (Exception e)
                {
                    if (e.InnerException != null)
                    {
                        string err = e.InnerException.Message;
                    
                        this.Log().DebugFormat("TryLock Exception ({0},{1}): {2}", matrixRow, matrixCol, err);
                        // skip update
                        return wbm;
                    }
                }
                ///
                IntPtr pBackBuffer = wbm.BackBuffer;
                int Stride = wbm.BackBufferStride;
                ///
                int[] rItems = new int[rowcolBinColors.Length];
                int[] cItems = new int[rowcolBinColors.Length];

                int item = 0;

                foreach (var rowcolBinColor in rowcolBinColors)
                {
                    rItems[item] = rowcolBinColor.Item1;
                    cItems[item] = rowcolBinColor.Item2;

                    //byte[] colorBytes = BitConverter.GetBytes(MethodPool.ColorToInt(rowcolBinColor.Item3));
                    //var sr = (int)(rItems[item] * dieHeight);
                    //var sc = (int)(cItems[item] * dieWidth);
                    //var er = (int)(sr + dieHeight - 1);//Exclude Stroke
                    //var ec = (int)(sc + dieWidth - 1);//Exclude Stroke
                    //

                    var sr = (int)(rItems[item] * dieHeight+1);
                    var sc = (int)(cItems[item] * dieWidth+1);
                    var er = (int)(sr + dieHeight - 2);//Exclude Stroke
                    var ec = (int)(sc + dieWidth - 2);//Exclude Stroke
                    unsafe
                    {
                        // fill the rectangle die pixels
                        //  xxx
                        //  xxx
                        //  xxx
                        //
                        byte* destPtr = (byte*)pBackBuffer.ToPointer();
                        //
                        for (int y = sr; y < er; y++)
                        {
                            for (int x = sc; x < ec; x++)
                            {
                                int loc = (y * Stride) + (x * 4);

                                destPtr[loc] = rowcolBinColor.Item3.B;  // B
                                destPtr[loc + 1] = rowcolBinColor.Item3.G;  // G
                                destPtr[loc + 2] = rowcolBinColor.Item3.R;  // R
                                destPtr[loc + 3] = rowcolBinColor.Item3.A;  // Alpha
                            }
                        }
                    }

                    item++;
                }
                //
                int rMax = rItems.Max();
                int rMin = rItems.Min();
                int cMax = cItems.Max();
                int cMin = cItems.Min();
                //
                int numRow = rMax - rMin + 1;
                int numCol = cMax - cMin + 1;

                int yUpdate = (int)(rMin * dieHeight);
                int xUpdate = (int)(cMin * dieWidth);
                wbm.AddDirtyRect(new Int32Rect(xUpdate, yUpdate, (int)(dieWidth * numCol), (int)(dieHeight * numRow)));
            }
            //finally
            {
                wbm.Unlock();
            }
            return wbm;
        }
       
        /// <summary>
        /// Draw Rectangle On bmpSource
        /// </summary>
        /// <param name="bmpSource">bmpSource to be drawn</param>
        /// <param name="rect">input rectangle to be drawn on bmpSource</param>
        /// <returns>new WritableBitMap</returns>
        public BitmapSource DrawRectangle(ImageSource InputImgSource, Rect rect, float lineThickness)
        {
            try
            {
                var wb = new WriteableBitmap(InputImgSource as BitmapSource);
                wb.Lock();

                var bmp = new System.Drawing.Bitmap(wb.PixelWidth, wb.PixelHeight,
                                         wb.BackBufferStride,
                                         System.Drawing.Imaging.PixelFormat.Format32bppArgb,
                                         wb.BackBuffer);

                System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp);
                g.DrawRectangle(new System.Drawing.Pen(System.Drawing.Brushes.Red, lineThickness), (float)rect.X, (float)rect.Y, (float)rect.Width, (float)rect.Height);
                g.Dispose();
                bmp.Dispose();
                wb.AddDirtyRect(new Int32Rect((int)0, (int)0, (int)InputImgSource.Width, (int)InputImgSource.Height));
                wb.Unlock();
                return wb;
            }
            finally
            {
                GC.Collect();
            }
        }

        /// <summary>
        /// Draw Rectangle On bmpSource
        /// </summary>
        /// <param name="bmpSource">bmpSource to be drawn</param>
        /// <param name="rect">input rectangle to be drawn on bmpSource</param>
        /// <returns>new WritableBitMap</returns>
        public BitmapSource DrawInvisibleRectangle(ImageSource InputImgSource, Rect rect, float lineThickness)
        {
            try
            {
                var wb = new WriteableBitmap(InputImgSource as BitmapSource);
                wb.Lock();

                var bmp = new System.Drawing.Bitmap(wb.PixelWidth, wb.PixelHeight,
                                         wb.BackBufferStride,
                                         System.Drawing.Imaging.PixelFormat.Format32bppArgb,
                                         wb.BackBuffer);

                System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp);
                g.DrawRectangle(new System.Drawing.Pen(System.Drawing.Brushes.Green, lineThickness), (float)rect.X, (float)rect.Y, (float)rect.Width, (float)rect.Height);
                g.Dispose();
                bmp.Dispose();
                wb.AddDirtyRect(new Int32Rect((int)0, (int)0, (int)InputImgSource.Width, (int)InputImgSource.Height));
                wb.Unlock();

                return wb;
            }
            finally
            {
                GC.Collect();
            }
        }

        /// <summary>
        /// Crop bmpSource
        /// </summary>
        /// <param name="bmpSource">Image to be cropped</param>
        /// <param name="rect">Crop rectangle</param>
        /// <returns>new WriteableBitMap</returns>
        public BitmapSource CropZoomedMap(ImageSource InputImgSource, Rect rect, double scaleRatio)
        {
            var bmp = new CroppedBitmap(InputImgSource as BitmapSource, new Int32Rect((int)(rect.X), (int)(rect.Y), (int)rect.Width, (int)rect.Height)) as BitmapSource;
            bmp = new TransformedBitmap(bmp, new ScaleTransform(1 / scaleRatio, 1 / scaleRatio));

            return bmp;

        }

        public WriteableBitmap DrawCross(ImageSource InputImgSource, Point inputCenterPoint, double length)
        {
            try
            {
                WriteableBitmap wb = new WriteableBitmap(InputImgSource as BitmapSource);
                wb.Lock();
                var bmp = new System.Drawing.Bitmap(wb.PixelWidth, wb.PixelHeight,
                                         wb.BackBufferStride,
                                         System.Drawing.Imaging.PixelFormat.Format32bppPArgb,
                                         wb.BackBuffer);

                System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp);
                g.PageUnit = System.Drawing.GraphicsUnit.Pixel;
                g.DrawLine(System.Drawing.Pens.Red, (float)(inputCenterPoint.X - length / 2), (float)(inputCenterPoint.Y), (float)(inputCenterPoint.X + length / 2), (float)(inputCenterPoint.Y));
                //g.DrawLine(System.Drawing.Pens.Red, (float)2, (float)4.5, (float)6, (float)4.5);
                g.DrawLine(System.Drawing.Pens.Red, (float)(inputCenterPoint.X), (float)(inputCenterPoint.Y - length / 2), (float)(inputCenterPoint.X), (float)(inputCenterPoint.Y + length / 2));

                g.Dispose();
                bmp.Dispose();
                wb.AddDirtyRect(new Int32Rect(0, 0, (int)InputImgSource.Width, (int)InputImgSource.Height));
                wb.Unlock();

                return wb;
            }
            finally
            {
                //GC.Collect();
            }
        }

        #endregion Public Methods
    }
}

