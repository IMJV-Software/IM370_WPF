using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace MitLib.Modules.WaferMap.Data
{
    public class Device
    {
        /// <summary>
        /// MIT: BINCODE_FORMAT
        /// </summary>
        [DefaultValue(1)]
        public int bintype { get; set; }

        /// <summary>
        /// G85: SupplierName
        /// </summary>
        [DefaultValue("N/A")]
        public string suppliername { get; set; }

        /// <summary>
        /// MIT: LOT_NUM
        /// G85: LotId
        /// </summary>
        [DefaultValue("N/A")]
        public string lotid { get; set; }

        /// <summary>
        /// MIT:X_SIZE
        /// G85:DeviceSizeX
        /// </summary>
        [DefaultValue(1.0)]
        public double devicesizeX { get; set; }

        /// <summary>
        /// MIT:Y_SIZE
        /// G85:DeviceSizeY
        /// </summary>
        [DefaultValue(1.0)]
        public double devicesizeY { get; set; }

        /// <summary>
        /// MIT:NULLBINCODE
        /// G85:NullBin
        /// </summary>
        [DefaultValue(0xFF)]
        public short nullbin { get; set; }

        /// <summary>
        /// G85:ProductId
        /// </summary>
        [DefaultValue("N/A")]
        public string productid { get; set; }

        /// <summary>
        /// MIT:MAX ROW/COL
        /// </summary>
        [DefaultValue(0)]
        public int rows { get; set; }

        /// <summary>
        /// MIT:MAX ROW/COL
        /// </summary>
        [DefaultValue(0)]
        public int columns { get; set; }

        /// <summary>
        /// MIT:MAP_IDTYPE
        /// G85:MapType
        /// </summary>
        [DefaultValue(1)]// "Array"
        public short maptype { get; set; }

        /// <summary>
        /// MIT:REFCHIP_DIR
        /// G85:OriginLocation
        /// </summary>
        [DefaultValue(0)]
        public short originlocation { get; set; }

        /// <summary>
        /// from pkg
        /// </summary>
        [DefaultValue(0.0)]
        public double wafersize { get; set; }

        /// <summary>
        /// MIT:DUTMS
        /// </summary>
        [DefaultValue("mm")]
        public string dutms { get; set; }

        [DefaultValue(1.0)]
        public double stripsizeX { get; set; }

        [DefaultValue(1.0)]
        public double stripsizeY { get; set; }

        [DefaultValue(1.0)]
        public double devicegapX { get; set; }

        [DefaultValue(1.0)]
        public double devicegapY { get; set; }

        public Device()
        {
            bintype = 1;
            suppliername = productid = lotid = string.Empty;
            devicesizeX = devicesizeY = 1.0;
            stripsizeX = stripsizeY = 1.0;
            devicegapX = devicegapY = 1.0;
            originlocation = 0;
            wafersize = 0;
            rows = columns = 0;
            maptype = 1;
            dutms = "mm";
            nullbin = 0xFF;
        }
    }

    public class ReferenceDevice
    {
        [DefaultValue(0)]
        public short RefDieX { get; set; }

        [DefaultValue(0)]
        public short RefDieY { get; set; }

        public ReferenceDevice(short x = 0, short y = 0)
        {
            RefDieX = x;
            RefDieY = y;
        }
    }

    public class StartLocation
    {
        [DefaultValue(0)]
        public short StartDieX { get; set; }

        [DefaultValue(0)]
        public short StartDieY { get; set; }

        public StartLocation()
        {
            StartDieX = StartDieY = 0;
        }
    }

    public class Bin
    {
        private int m_binFormat;
        private string m_strBinCode = string.Empty;
        private short m_shBinCode;

        public string strBinCode
        {
            get
            {
                if (m_binFormat == 1)
                    m_strBinCode = ((char)m_shBinCode).ToString();
                else if (m_binFormat == 2)
                    m_strBinCode = m_shBinCode.ToString("X2");
                else if (m_binFormat == 3)
                    m_strBinCode = m_shBinCode.ToString("000");
                else if (m_binFormat == 4)
                    m_strBinCode = m_shBinCode.ToString("X4");
                return m_strBinCode;
            }
            set { m_strBinCode = value; }
        }

        public short shBinCode
        {
            get
            {
                if (m_strBinCode != string.Empty)
                {
                    if (m_binFormat == 1)
                        m_shBinCode = Convert.ToInt16(m_strBinCode[0]);
                    else if (m_binFormat == 2
                            || m_binFormat == 4)
                    {
                        //m_shBinCode = Convert.ToInt16(m_strBinCode, 16);
                        short.TryParse(m_strBinCode, System.Globalization.NumberStyles.HexNumber, null, out m_shBinCode);
                    }
                    else if (m_binFormat == 3)
                    {
                        //m_shBinCode = Convert.ToInt16(m_strBinCode);
                        short.TryParse(m_strBinCode, System.Globalization.NumberStyles.Number, null, out m_shBinCode);
                    }
                }
                return m_shBinCode;
            }
            set { m_shBinCode = value; }
        }

        public String binquality { get; set; }

        public String bindescription { get; set; }

        public String bincount { get; set; }

        public Bin(int binFormat = 2)
        {
            m_binFormat = binFormat;
            bindescription = "NA";
            binquality = bincount = "0";
        }
    }

    public class MapData
    {
        /// <summary>
        /// MIT: DEVICE_ID
        /// </summary>
        [DefaultValue("N/A")]
        public String devicename { get; set; }

        /// <summary>
        /// MIT: SCRIB_LOT
        /// </summary>
        [DefaultValue("N/A")]
        public String substratenumber { get; set; }

        /// <summary>
        /// G85: SubstrateType
        /// </summary>
        [DefaultValue("N/A")]
        public String substratetype { get; set; }

        /// <summary>
        /// MIT: WAFER_FAB
        /// </summary>
        [DefaultValue("N/A")]
        public String substrateid { get; set; }

        /// <summary>
        /// MIT: WAFER_NUM
        /// </summary>
        [DefaultValue("N/A")]
        public String mapname { get; set; }

        /// <summary>
        /// G85: MapVersion
        /// </summary>
        [DefaultValue("N/A")]
        public String mapversion { get; set; }

        public List<Bin> binlist { get; set; }

        public List<ReferenceDevice> referencedevicelist { get; set; }

        public Device device { get; set; }

        public StartLocation statLoc { get; set; }

        public List<short> shortarraymap { get; set; }

        /// <summary>
        /// MIT:ROT_ANGLE
        /// G85:Orientation
        /// </summary>
        [DefaultValue(0)]
        public int NotchOrientation { get; set; }

        public MapData()
        {
            substratenumber = substratetype = substrateid = mapname = mapversion = string.Empty;
            binlist = new List<Bin>();
            referencedevicelist = new List<ReferenceDevice>(1);
            device = new Device();
            statLoc = new StartLocation();
            shortarraymap = new List<short>();
        }
    }
}