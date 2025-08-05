using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MitLib.Modules.Wafer.BitMapSourceClass
{
    public class RGB32BitmapSource : BitmapSource
    {
        private byte[] _data;
        private int _stride;
        private int _pixelWidth;
        private int _pixelHeight;

        public RGB32BitmapSource(int pixelWidth, int pixelHeight, IntPtr data, int dataLength, int stride)
        {
            if (dataLength != 0 && data != null && data.ToInt64() != 0)
            {
                //_data = null;
                _data = new byte[dataLength];
                Marshal.Copy(data, _data, 0, dataLength);
            }
            _stride = stride;
            _pixelWidth = pixelWidth;
            _pixelHeight = pixelHeight;
        }

        private RGB32BitmapSource(int pixelWidth, int pixelHeight, byte[] data, int stride)
        {
            _data = data;
            _stride = stride;
            _pixelWidth = pixelWidth;
            _pixelHeight = pixelHeight;
        }

        public override unsafe void CopyPixels(Int32Rect sourceRect, Array pixels, int stride, int offset)
        {
            if (_data != null)
            {
                fixed (byte* source = _data, destination = (byte[])pixels)
                {
                    byte* dstPtr = destination + offset;
                    for (int y = sourceRect.Y; y < sourceRect.Y + sourceRect.Height; y++)
                    {
                        for (int x = sourceRect.X; x < sourceRect.X + sourceRect.Width; x++)
                        {
                            byte* srcPtr = source + _stride * y + 4 * x;
                            byte a = *(srcPtr + 3);
                            //*(dstPtr++) = (byte)((*(srcPtr + 0)) * a / 256); // pre-multiplied B
                            //*(dstPtr++) = (byte)((*(srcPtr + 1)) * a / 256); // pre-multiplied G
                            //*(dstPtr++) = (byte)((*(srcPtr + 2)) * a / 256); // pre-multiplied R
                            *(dstPtr++) = (byte)((*(srcPtr + 0))); // pre-multiplied B
                            *(dstPtr++) = (byte)((*(srcPtr + 1))); // pre-multiplied G
                            *(dstPtr++) = (byte)((*(srcPtr + 2))); // pre-multiplied R
                            *(dstPtr++) = a;

                            //byte* srcPtr = source + _stride * y + 3 * x;
                            //byte a = 255;
                            //*(dstPtr++) = (byte)((*(srcPtr + 2)) * a / 256);
                            //*(dstPtr++) = (byte)((*(srcPtr + 1)) * a / 256);
                            //*(dstPtr++) = (byte)((*(srcPtr + 0)) * a / 256);
                            //*(dstPtr++) = a;
                        }
                    }
                }
            }
            //_data = null; // it was copied for render, so next GC cycle could theoretically reclaim this memory. This is the magic fix.
        }

        public unsafe void EditPixels(int row, int col, int height, int width, int stride, byte b, byte g, byte r)
        {
            if (_data != null)
            {
                fixed (byte* dest = _data)
                {
                    for (int y = row; y < row + height; y++)
                    {
                        for (int x = col; x < col + width; x++)
                        {
                            byte* destPtr = dest + y * stride + 4 * x;

                            byte a = *(destPtr + 3);
                            *(destPtr++) = b;
                            *(destPtr++) = g;
                            *(destPtr++) = r;
                            *(destPtr++) = a;
                        }
                    }
                }
            }
        }

        //    public override void CopyPixels(
        //Int32Rect sourceRect, Array pixels, int stride, int offset)
        //    {
        //        for (int y = sourceRect.Y; y < sourceRect.Y + sourceRect.Height; y++)
        //        {
        //            for (int x = sourceRect.X; x < sourceRect.X + sourceRect.Width; x++)
        //            {
        //                int i = stride * y + 4 * x;
        //                byte a = _data[i + 3];
        //                byte r = (byte)(_data[i] * a / 256); // pre-multiplied R
        //                byte g = (byte)(_data[i + 1] * a / 256); // pre-multiplied G
        //                byte b = (byte)(_data[i + 2] * a / 256); // pre-multiplied B

        //                pixels.SetValue(b, i + offset);
        //                pixels.SetValue(g, i + offset + 1);
        //                pixels.SetValue(r, i + offset + 2);
        //                pixels.SetValue(a, i + offset + 3);
        //            }
        //        }
        //    }

        protected override Freezable CreateInstanceCore()
        {
            return new RGB32BitmapSource(_pixelWidth, _pixelHeight, _data, _stride);
        }

        // DO. NOT. COMMENT. THESE. OUT. IF YOU DO, CRASHES HAPPEN!
#pragma warning disable 0067 // disable unused warnings

        public override event EventHandler<DownloadProgressEventArgs> DownloadProgress;

        public override event EventHandler DownloadCompleted;

        public override event EventHandler<ExceptionEventArgs> DownloadFailed;

        public override event EventHandler<ExceptionEventArgs> DecodeFailed;

#pragma warning restore 0067

        public override double DpiX
        {
            get { return 96; }
        }

        public override double DpiY
        {
            get { return 96; }
        }

        public override System.Windows.Media.PixelFormat Format
        {
            get { return PixelFormats.Pbgra32; }
        }

        //public override BitmapPalette Palette
        //{
        //    get { return BitmapPalettes.WebPalette; }
        //}

        public override int PixelWidth
        {
            get { return _pixelWidth; }
        }

        public override int PixelHeight
        {
            get { return _pixelHeight; }
        }

        public override double Width
        {
            get { return _pixelWidth; }
        }

        public override double Height
        {
            get { return _pixelHeight; }
        }
    }
}