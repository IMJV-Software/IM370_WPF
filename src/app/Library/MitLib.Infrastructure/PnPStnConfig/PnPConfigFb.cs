using FlatBuffers;
using System;
using System.IO;
using System.Linq;

namespace nsPnPStnConfig
{
    public class PnPConfigFb
    {
        #region Fields

        private const int FBBuffersize = 1024;
        private byte[] m_fbBuf;

        #endregion Fields

        #region Constructors and Destructors

        public PnPConfigFb()
        {
        }

        #endregion Constructors and Destructors

        #region public function

        /// <summary>
        /// LoadPnPConfigFb
        /// </summary>
        /// <param name="strFilename"></param>
        public bool LoadPnPConfigFb(string strFilename, ref short[] shArray)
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
                PnPStnConfig stnconfig = PnPStnConfig.GetRootAsPnPStnConfig(buffer);
                shArray = stnconfig.GetPnPStnArray();
                bValid = true;
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Exception : Invalid Flatbuffers contents");
            }

            return bValid;
        }

        /// <summary>
        /// SavePnPConfigFb
        /// </summary>
        /// <param name="strFilename"></param>
        public bool SavePnPConfigFb(string strFilename, ref short[] shArray)
        {
            FlatBufferBuilder builder = new FlatBufferBuilder(FBBuffersize);
            
            // Create flatbuffer contents
            var vecOffset = PnPStnConfig.CreatePnPStnVector(builder, shArray);
            var PnPConfig = PnPStnConfig.CreatePnPStnConfig(builder, vecOffset);
            //

            // Finish building flatbuffer
            PnPStnConfig.FinishPnPStnConfigBuffer(builder, PnPConfig);

            // save / serialize to file
            Serialize(strFilename, builder);

            return true;
        }

        #endregion public function

        #region private function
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
}
