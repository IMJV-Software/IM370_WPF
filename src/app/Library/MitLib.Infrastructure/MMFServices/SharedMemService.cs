using MitLib.Infrastructure.Interfaces;
using System;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;

namespace MitLib.Infrastructure.MMFServices
{
    public class SharedMemService<TDblEnum, TLngEnum, TByteEnum> : ISharedMemService
        where TDblEnum : struct, IConvertible, IFormattable
        where TLngEnum : struct, IConvertible, IFormattable
        where TByteEnum : struct, IConvertible, IFormattable
    {
        [Import(typeof(IMMFDataService), AllowRecomposition = true)]
        private IMMFDataService mMFDataService;

        private CancellationTokenSource cts = new CancellationTokenSource();
        private int dblBlockOffset;
        private int lngBlockOffset;
        private int byteBlockOffset;

        [ImportingConstructor]
        public SharedMemService()
        {
            InitDblBlockOffset();
            InitLngBlockOffset();
            InitByteBlockOffset();
        }

        private void InitDblBlockOffset()
        {
            dblBlockOffset = 0;
        }

        private void InitLngBlockOffset()
        {
            var lastDblEnum = Enum.GetValues(typeof(TDblEnum)).Cast<TDblEnum>().Last();
            int TotalDoubleLength = Convert.ToInt32(lastDblEnum);
            int dblSize = sizeof(double);
            int dblBlockEndOffset = TotalDoubleLength * dblSize;
            lngBlockOffset = dblBlockEndOffset;
        }

        private void InitByteBlockOffset()
        {
            var lastDblEnum = Enum.GetValues(typeof(TDblEnum)).Cast<TDblEnum>().Last();
            int TotalDoubleLength = Convert.ToInt32(lastDblEnum);
            int dblSize = sizeof(double);
            int dblBlockEndOffset = TotalDoubleLength * dblSize;

            var lastLngEnum = Enum.GetValues(typeof(TLngEnum)).Cast<TLngEnum>().Last();
            int TotalLngLength = Convert.ToInt32(lastLngEnum);
            int lngSize = sizeof(int);
            int lngBlockEndOffset = TotalLngLength * lngSize;

            byteBlockOffset = dblBlockEndOffset + lngBlockEndOffset;
        }

        public byte GetByteValue(int blockOffset)
        {
            byte[] values = new byte[1];
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, byteBlockOffset + blockOffset * sizeof(byte), sizeof(byte), cts.Token);
            Buffer.BlockCopy(buffer, 0, values, 0, sizeof(byte));

            return values[0];
        }

        public double GetDoubleValue(int blockOffset)
        {
            double[] values = new double[1];
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, dblBlockOffset + blockOffset * sizeof(double), sizeof(double), cts.Token);
            Buffer.BlockCopy(buffer, 0, values, 0, sizeof(double));

            return values[0];
        }

        public int GetIntValue(int blockOffset)
        {
            int[] values = new int[1];
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, lngBlockOffset + blockOffset * sizeof(int), sizeof(int), cts.Token);
            Buffer.BlockCopy(buffer, 0, values, 0, sizeof(int));

            return values[0];
        }

        public byte[] GetIntBuffer(int blockOffset, int byteSize = sizeof(int))
        {
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, lngBlockOffset + blockOffset * sizeof(int), byteSize, cts.Token);

            return buffer;
        }

        public byte[] GetDoubleBuffer(int blockOffset, int byteSize = sizeof(double))
        {
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, dblBlockOffset + blockOffset * sizeof(double), byteSize, cts.Token);

            return buffer;
        }

        public byte[] GetByteBuffer(int blockOffset, int byteSize = sizeof(byte))
        {
            byte[] buffer;
            buffer = mMFDataService.ReadMMF("", 0, byteBlockOffset + blockOffset * sizeof(byte), byteSize, cts.Token);

            return buffer;
        }
    }

    public class SharedMemServiceBase : ISharedMemService
    {
        public byte[] GetByteBuffer(int blockOffset, int byteSize = sizeof(byte))
        {
            throw new NotImplementedException();
        }

        public byte GetByteValue(int blockOffset)
        {
            throw new NotImplementedException();
        }

        public byte[] GetDoubleBuffer(int blockOffset, int byteSize = sizeof(double))
        {
            throw new NotImplementedException();
        }

        public double GetDoubleValue(int blockOffset)
        {
            throw new NotImplementedException();
        }

        public byte[] GetIntBuffer(int blockOffset, int byteSize = sizeof(int))
        {
            throw new NotImplementedException();
        }

        public int GetIntValue(int blockOffset)
        {
            throw new NotImplementedException();
        }
    }
}