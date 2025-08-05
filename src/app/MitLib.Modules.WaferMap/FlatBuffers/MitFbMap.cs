using FlatBuffers;
using MitLib.Modules.WaferMap.Data;
using System;
using System.IO;
using System.Linq;

namespace MitLib.Modules.WaferMap.FlatBuffers
{
    public class MitFbMap
    {
        #region Fields

        private const int FBBuffersize = 1024;

        private byte[] m_fbBuf;

        #endregion Fields

        #region Constructors and Destructors

        public MitFbMap()
        {
        }

        #endregion Constructors and Destructors

        #region public function

        /// <summary>
        /// Get <see cref="MapData"/> object from flatbuffer file
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public bool ReadFBMap(string strFileName, out MapData _mapdata)// need to Implement
        {
            //read from .txt file
            var mapdata = new MapData();
            _mapdata = mapdata;

            if (!LoadFbMap(strFileName))
            {
                return false;
            }

            var buffer = new ByteBuffer(m_fbBuf);
            var pMap = MAP.GetRootAsMAP(buffer);

            mapdata.substratenumber = pMap.ScribLot;
            mapdata.substratetype = "";
            mapdata.substrateid = pMap.ScribId;
            mapdata.mapname = pMap.WaferNum;

            mapdata.devicename = pMap.Device;

            mapdata.device.bintype = (int)pMap.BincodeFormat;
            mapdata.device.suppliername = "";
            mapdata.device.lotid = pMap.LotNum;
            mapdata.device.nullbin = pMap.NullBin;

            mapdata.device.productid = "";

            mapdata.device.devicesizeX = pMap.DieSizeX; // Convert.ToDouble(pMap.DieSizeX.ToString());
            mapdata.device.devicesizeY = pMap.DieSizeY; // Convert.ToDouble(pMap.DieSizeY.ToString());
            mapdata.device.rows = pMap.MaxRow;
            mapdata.device.columns = pMap.MaxCol;

            mapdata.device.maptype = pMap.MapId;
            mapdata.device.originlocation = pMap.RefChipDir;
            mapdata.NotchOrientation = pMap.RefNotch;
            mapdata.device.wafersize = pMap.Diameter; // Convert.ToDouble(pMap.Diameter.ToString());

            mapdata.statLoc.StartDieX = pMap.StartLoc.Value.X;
            mapdata.statLoc.StartDieY = pMap.StartLoc.Value.Y;

            if (pMap.RefDieLength > 0)
            {
                for (int i = 0; i < pMap.RefDieLength; i++)
                {
                    mapdata.referencedevicelist.Add(new ReferenceDevice(pMap.RefDie(i).Value.X, pMap.RefDie(i).Value.Y));
                }
            }

            mapdata.shortarraymap = pMap.GetMapArray().ToList();

            ///
            short [] bcequ = pMap.GetBcequArray();

            if (bcequ != null)
            {
                foreach (var bin in bcequ)
                {
                    Bin bc = new Bin((int)pMap.BincodeFormat);
                    bc.shBinCode = bin;
                    mapdata.binlist.Add(bc);
                }
            }
            if (mapdata.shortarraymap.Count != mapdata.device.rows * mapdata.device.columns)
            {
                _mapdata = null;
                return false;
            }
            ///
            return true;
        }

        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public bool CreateFBMap(string strFileName, MapData mapData)
        {
            //string filename = "FAILED";
            return WriteFbMap(strFileName, mapData);
            //filename = strFileName;
            //return filename;
        }

        #endregion public function

        #region private function

        /// <summary>
        /// generate flatbuffer object to serialise
        /// </summary>
        /// <param name="strFilename"></param>
        private bool WriteFbMap(string strFilename, MapData mapData)
        {
            FlatBufferBuilder builder = new FlatBufferBuilder(FBBuffersize);
            // building flatbuffer contents
            var waferFab = builder.CreateString("Mit Binary Map");
            var wafernum = builder.CreateString(mapData.mapname);

            var fabCode = builder.CreateString("");
            var intCode = builder.CreateString("");
            var lotNum = builder.CreateString(mapData.device.lotid == null ? "" : mapData.device.lotid);
            var device = builder.CreateString(mapData.devicename == null ? "" : mapData.devicename);
            var layout = builder.CreateString("");
            var designId = builder.CreateString("");
            var scribId = builder.CreateString(mapData.substrateid);
            var scribLot = builder.CreateString("");
            var binFormat = (format)mapData.device.bintype;// format.Hex;

            var map_info = MAP.CreateMapVector(builder, mapData.shortarraymap.ToArray());
            //
            short[] bcequ = new short[mapData.binlist.Count];
            short ni = 0;
            foreach (var bin in mapData.binlist)
            {
                bcequ[ni] = bin.shBinCode;
                ni++;
            }
            var vecBcequ = MAP.CreateBcequVector(builder, bcequ);
            //
            int iNumOfTargetDie = 0;
            MAP.StartTargetDieVector(builder, iNumOfTargetDie);
            if (iNumOfTargetDie > 0)
            {
                Offset<stXY>[] targdie = new Offset<stXY>[iNumOfTargetDie];
                int starttar = iNumOfTargetDie - 1;
                for (int t = starttar; t >= 0; t--)
                {
                    targdie[t] = stXY.CreatestXY(builder, 0, 0);
                }
            }
            var targetDieOffset = builder.EndVector();

            int iNumOfRefDie = mapData.referencedevicelist.Count;
            MAP.StartRefDieVector(builder, iNumOfRefDie);
            if (iNumOfRefDie > 0)
            {
                Offset<stXY>[] vecRefDie = new Offset<stXY>[iNumOfRefDie];
                int startref = iNumOfRefDie - 1;
                for (int i = startref; i >= 0; i--)
                {
                    vecRefDie[i] = stXY.CreatestXY(builder, mapData.referencedevicelist[i].RefDieX, mapData.referencedevicelist[i].RefDieY);
                }
            }
            var fbRefDie = builder.EndVector();

            // create flatbuffers for WaferMap
            MAP.StartMAP(builder);
            MAP.AddMaxRow(builder, (short)mapData.device.rows);
            MAP.AddMaxCol(builder, (short)mapData.device.columns);

            // MAP.StartMapVector(builder, vecMap.Length);
            // generate map matrix content
            MAP.AddMap(builder, map_info);
            //
            MAP.AddBcequ(builder, vecBcequ);
            //
            MAP.AddTargetDie(builder, targetDieOffset);

            MAP.AddRefDie(builder, fbRefDie);

            MAP.AddRefChipDir(builder, mapData.device.originlocation);
            MAP.AddRefNotch(builder, (short)mapData.NotchOrientation);
            MAP.AddDegRotated(builder, 0);// not use m_info.shOrientation);
            MAP.AddDieSizeX(builder, (float)mapData.device.devicesizeX);
            MAP.AddDieSizeY(builder, (float)mapData.device.devicesizeY);
            MAP.AddDieGapX(builder, 0);
            MAP.AddDieGapY(builder, 0);
            MAP.AddEdgeClearance(builder, 0);
            MAP.AddDiameter(builder, (float)mapData.device.wafersize);
            MAP.AddWaferNum(builder, wafernum);
            MAP.AddWaferFab(builder, waferFab);
            MAP.AddFabCode(builder, fabCode);
            MAP.AddIntCode(builder, intCode);
            MAP.AddLotNum(builder, lotNum);
            MAP.AddDevice(builder, device);
            MAP.AddDesignId(builder, designId);
            MAP.AddLayout(builder, layout);
            MAP.AddScribId(builder, scribId);
            MAP.AddScribLot(builder, scribLot);
            MAP.AddMapId(builder, mapData.device.maptype);
            // for start die pos
            var startLoc = stXY.CreatestXY(builder, mapData.statLoc.StartDieX, mapData.statLoc.StartDieY);
            MAP.AddStartLoc(builder, startLoc);
            MAP.AddNullBin(builder, mapData.device.nullbin);
            MAP.AddBincodeFormat(builder, binFormat);

            var mitMap = MAP.EndMAP(builder);

            // Finish building flatbuffer
            MAP.FinishMAPBuffer(builder, mitMap);  // Serialize the root of the object.

            var buffersize = builder.DataBuffer;

            // save / serialize to file
            Serialize(strFilename, builder);

            return true;
        }

        /// <summary>
        /// Read Flat buffer file
        /// </summary>
        /// <param name="strFilename"></param>
        /// <param name="vecMap"></param>
        /// <returns></returns>
        private bool LoadFbMap(string strFilename)
        {
            // read / deserialize from file
            m_fbBuf = Deserialize(strFilename);
            if (m_fbBuf == null)
            {
                // fail to read file
                return false;
            }

            bool bValid = false;
            // test the buffer to ensure is valid
            try
            {
                var buffer = new ByteBuffer(m_fbBuf);
                var pMap = MAP.GetRootAsMAP(buffer);

                short shBinFormat = (short)pMap.BincodeFormat;

                bValid = true;
            }
            catch (ArgumentOutOfRangeException)//(Exception e)
            {
                Console.WriteLine("Exception : Invalid Flatbuffers contents");
                //this.Log().Error("An unhandled exception has occurred");
            }

            return bValid;
        }

        /// <summary>
        /// write to file
        /// </summary>
        /// <param name="strFilename"></param>
        /// <param name="fbb"></param>
        private void Serialize(string strFilename, FlatBufferBuilder fbb)
        {
            FileStream writeStream;
            writeStream = new FileStream(strFilename, FileMode.Create);
            BinaryWriter writeBinay = new BinaryWriter(writeStream);
            byte[] savebuf = fbb.SizedByteArray();
            writeBinay.Write(savebuf);
            writeBinay.Close();
        }

        /// <summary>
        /// read from file
        /// </summary>
        /// <param name="strFilename"></param>
        /// <returns></returns>
        private byte[] Deserialize(string strFilename)
        {
            byte[] buffer = null;

            if (!File.Exists(strFilename))
            {
                return buffer;
            }
            BinaryReader reader = new BinaryReader(File.Open(strFilename, FileMode.Open));

            int length = (int)reader.BaseStream.Length;

            //Console.WriteLine("binary read buffer");
            buffer = reader.ReadBytes(length);
            reader.Close();

            return buffer;
        }

        #endregion private function
    }

    /// <summary>
    /// FPoint
    /// </summary>
    public class FPoint
    {
        public float fX;
        public float fY;

        public FPoint(float x, float y)
        {
            fX = x;
            fY = y;
        }
    }

    public class SPoint
    {
        public short shX;
        public short shY;

        public SPoint(short x, short y)
        {
            shX = x;
            shY = y;
        }
    }
}