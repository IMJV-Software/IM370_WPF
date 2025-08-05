// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineService.cs" company="">
// </copyright>
// <summary>
//   The machine service.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Infrastructure.MMFServices
{
    using MitLib.Infrastructure.Interfaces;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.IO.MemoryMappedFiles;
    using System.Threading;

    /// <summary>
    ///     The machine service.
    /// </summary>
    [Export(typeof(IMMFDataService))]
    public class MMFDataService : IMMFDataService
    {
        #region Constants

        public const string MMF_LOTSPC_FILE_NAME = "Global/LotSPC";

        #endregion Constants



        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="MMFDataService" /> class.
        /// </summary>
        /// <param name="eventAggregator">
        ///     The event aggregator.
        /// </param>
        /// <param name="streamProvider"></param>
        [ImportingConstructor]
        public MMFDataService()
        {
        }

        ~MMFDataService()
        {
        }

        #endregion Constructors and Destructors



        #region Public Method and Functions

        /// <summary>
        /// write MMF
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <param name="offset"></param>
        /// <param name="size"></param>
        /// <param name="data"></param>
        public void WriteMMF(string filename, long filesize, long offset, long size, byte[] data)
        {
            if (offset < 0)
            {
                offset = 0;
            }
            MemoryMappedFile MemoryMapped = MemoryMappedFile.CreateOrOpen(filename, filesize, MemoryMappedFileAccess.ReadWrite);                  // Access type

            MemoryMappedViewAccessor WriteMap = MemoryMapped.CreateViewAccessor(offset, size, MemoryMappedFileAccess.ReadWrite);
            WriteMap.WriteArray(offset, data, 0, (int)size);
        }

        /// <summary>
        /// Read from MMF
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <param name="offset"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public byte[] ReadMMF(string filename, long filesize, long offset, long size, object canceltoken)
        {
            byte[] Buffer = new byte[size];

            CancellationToken token = (CancellationToken)canceltoken;

            if (offset < 0)
            {
                offset = 0;
            }

            //MemoryMappedFile MemoryMapped = MemoryMappedFile.CreateOrOpen(filename, filesize, MemoryMappedFileAccess.ReadWrite);                  // Access type

            //MemoryMappedViewAccessor ReadMap = MemoryMapped.CreateViewAccessor(offset, size, MemoryMappedFileAccess.Read);

            //ReadMap.ReadArray(offset, Buffer, 0, Buffer.Length);

            try
            {
                using (var mmf = MemoryMappedFile.OpenExisting(MMF_LOTSPC_FILE_NAME))
                {
                    using (var viewstream = mmf.CreateViewStream(offset, size, MemoryMappedFileAccess.ReadWrite))
                    {
                        if (viewstream.CanRead)
                        {
                            using (BinaryReader binaryReader = new BinaryReader(viewstream))
                            {
                                Buffer = binaryReader.ReadBytes((int)size);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (token.IsCancellationRequested)
                    return Buffer;
                else
                    this.Log().Error("An unhandled exception has occured", ex);
            }

            return Buffer;
        }

        /// <summary>
        /// Read all byte from file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="filesize"></param>
        /// <returns></returns>
        public Byte[] ReadMMFAllBytes(string filename, long filesize)
        {
            MemoryMappedFile MemoryMapped = MemoryMappedFile.CreateOrOpen(filename, filesize, MemoryMappedFileAccess.ReadWrite);                  // Access type

            using (var stream = MemoryMapped.CreateViewStream())
            {
                using (BinaryReader binReader = new BinaryReader(stream))
                {
                    return binReader.ReadBytes((int)stream.Length);
                }
            }
        }

        /// <summary>
        /// Convert Buyte to String
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public string BytesToStringConverted(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                using (var streamReader = new StreamReader(stream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// Copy byte
        /// </summary>
        /// <param name="source"></param>
        /// <param name="sourceOffset"></param>
        /// <param name="target"></param>
        /// <param name="targetOffset"></param>
        /// <param name="count"></param>
        public unsafe void CopyData(byte[] source, int sourceOffset, byte[] target,
           int targetOffset, int count)
        {
            // If either array is not instantiated, you cannot complete the copy.
            if ((source == null) || (target == null))
            {
                throw new System.ArgumentException();
            }

            // If either offset, or the number of bytes to copy, is negative, you
            // cannot complete the copy.
            if ((sourceOffset < 0) || (targetOffset < 0) || (count < 0))
            {
                throw new System.ArgumentException();
            }

            // If the number of bytes from the offset to the end of the array is
            // less than the number of bytes you want to copy, you cannot complete
            // the copy.
            if ((source.Length - sourceOffset < count) ||
                (target.Length - targetOffset < count))
            {
                throw new System.ArgumentException();
            }

            // The following fixed statement pins the location of the source and
            // target objects in memory so that they will not be moved by garbage
            // collection.
            fixed (byte* pSource = source, pTarget = target)
            {
                // Set the starting points in source and target for the copying.
                byte* ps = pSource + sourceOffset;
                byte* pt = pTarget + targetOffset;

                // Copy the specified number of bytes from source to target.
                for (int i = 0; i < count; i++)
                {
                    *pt = *ps;
                    pt++;
                    ps++;
                }
            }
        }

        #endregion Public Method and Functions

    }
}