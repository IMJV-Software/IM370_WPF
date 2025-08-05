// --------------------------------------------------------------------------------------------------------------------
// <copyright file="G85WaferMap.cs" company="MIT">
//
// </copyright>
// <summary>
//   The G85WaferMap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Conversion
{
    using MitLib.Modules.WaferMap.Data;
    using MitLib.Modules.WaferMap.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using MitLib.Infrastructure.Enums.WaferMap;

    public class G85WaferMap : WaferMapBase
    {
        #region Constructors and Destructors

        public G85WaferMap()
        {
            Extension = ".xml";
        }

        #endregion Constructors and Destructors

        /// <summary>
        ///
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override MapData ReadCustomerMap(string strFileName)
        {
            //read from xmal file
            short shBin = 0;
            bool bnullbincode = false;
            var mapdata = new MapData();
            XmlTextReader reader = new XmlTextReader(strFileName);
            try
            {
                while (reader.Read())
                {
                    switch (reader.NodeType)
                    {
                        case XmlNodeType.Element: // The node is an element.
                            //Console.Write("<" + reader.Name);
                            //Console.WriteLine(">");
                            if (reader.Name == "Map")
                            {
                                mapdata.substratenumber = reader.GetAttribute("SubstrateNumber");
                                mapdata.substratetype = reader.GetAttribute("SubstrateType");
                                mapdata.substrateid = reader.GetAttribute("SubstrateId");
                            }

                            else if (reader.Name == "Data")
                            {
                                mapdata.mapversion = reader.GetAttribute("MapVersion");
                                mapdata.mapname = reader.GetAttribute("MapName");
                                mapdata.mapname = ((mapdata.mapname == null) ? "NA" : mapdata.mapname);
                            }
                            else if (reader.Name == "Device")
                            {
                                string bt = reader.GetAttribute("BinType");
                                mapdata.device.bintype = MitMap.BinFormatDict.FirstOrDefault(x => x.Value.ToLower() == bt.ToLower()).Key;
                                mapdata.device.suppliername = reader.GetAttribute("SupplierName");
                                mapdata.device.lotid = reader.GetAttribute("LotId");
                                string str = reader.GetAttribute("NullBin");
                                if (!String.IsNullOrEmpty(str))
                                {
                                    if (mapdata.device.bintype == (short)MAPBINTYPE.ASCII)
                                    {
                                        mapdata.device.nullbin = Convert.ToInt16((char)str[0]);
                                        bnullbincode = true;
                                    }
                                    else if (mapdata.device.bintype == (short)MAPBINTYPE.HEX)
                                    {
                                        mapdata.device.nullbin = System.Convert.ToInt16(str, 16);
                                        bnullbincode = true;
                                    }
                                    else if (mapdata.device.bintype == (short)MAPBINTYPE.INT2)
                                    {
                                        short.TryParse(str, System.Globalization.NumberStyles.HexNumber, null, out shBin);
                                        mapdata.device.nullbin = shBin;
                                        bnullbincode = true;
                                    }
                                    else
                                    {
                                        mapdata.device.nullbin = System.Convert.ToInt16(str);
                                        bnullbincode = true;
                                    }
                                }
                                mapdata.device.productid = reader.GetAttribute("ProductId");
                            
                                string diex = reader.GetAttribute("DeviceSizeX");
                                diex = (diex != null ? diex : "0");
                                mapdata.device.devicesizeX = Convert.ToDouble(diex) / 1000;// change to mm
                               
                                string diey = reader.GetAttribute("DeviceSizeY");
                                diey = (diey != null ? diey : "0");
                                mapdata.device.devicesizeY = Convert.ToDouble(diey) / 1000;// change to mm
                               
                                mapdata.device.rows = Convert.ToInt32(reader.GetAttribute("Rows"));
                                mapdata.device.columns = Convert.ToInt32(reader.GetAttribute("Columns"));

                                string strmaptype = reader.GetAttribute("MapType");
                                if (strmaptype == "Row")
                                {
                                    mapdata.device.maptype = 0;
                                }
                                else if (strmaptype == "Array")
                                {
                                    mapdata.device.maptype = 1;
                                }
                                else
                                {
                                    mapdata.device.maptype = 2;
                                }
                                mapdata.device.originlocation = Convert.ToInt16(reader.GetAttribute("OriginLocation"));
                                mapdata.NotchOrientation = Convert.ToInt16(reader.GetAttribute("Orientation"));
                                mapdata.device.wafersize = Convert.ToDouble(reader.GetAttribute("WaferSize"));
                                string Frameid = reader.GetAttribute("FrameId");
                                if (Frameid != null)
                                {
                                    if (mapdata.substrateid == null)
                                    {
                                        mapdata.substrateid = Frameid;
                                    }
                                }
                            }
                            else if (reader.Name == "ReferenceDevice")
                            {
                                var areference = new ReferenceDevice();
                                string RefDieX = reader.GetAttribute("ReferenceDeviceX");
                                string RefDieY = reader.GetAttribute("ReferenceDeviceY");
                                if ((RefDieX != string.Empty) && (RefDieY != string.Empty)
                                    && (RefDieX != null) && (RefDieY != null))
                                {
                                    areference.RefDieX = Convert.ToInt16(RefDieX);
                                    areference.RefDieY = Convert.ToInt16(RefDieY);
                                    mapdata.referencedevicelist.Add(areference);
                                }
                            }
                            else if (reader.Name == "Bin")
                            {
                                var abin = new Bin(mapdata.device.bintype);
                                abin.strBinCode = reader.GetAttribute("BinCode");
                                abin.binquality = reader.GetAttribute("BinQuality");
                                abin.bindescription = reader.GetAttribute("BinDescription");
                                abin.bincount = reader.GetAttribute("BinCount");
                                if ((abin.strBinCode != string.Empty) && (abin.strBinCode != null))
                                {
                                    mapdata.binlist.Add(abin);
                                }
                            }
                            else if (reader.Name == "Row")
                            {
                                //  String str = reader.ReadInnerXml();
                                //  mapdata.maprowlist.Add(str);
                            }
                            break;

                        case XmlNodeType.CDATA:
                            //Console.Write("<![CDATA[{0}]]>", reader.Value);
                            string str1 = reader.Value;
                            List<string> rowBinCodeList = new List<string>();
                            if (mapdata.device.bintype == 1)
                            {
                                mapdata.shortarraymap.AddRange(str1.ToList().Select(bc => Convert.ToInt16(bc)));
                            }
                            else if (mapdata.device.bintype == 2)
                            {
                                int start = 0;
                                for (int i = 0; i < str1.Length / 2; i++)
                                {
                                    rowBinCodeList.Add(str1.Substring(start, 2));
                                    start = start + 2;
                                }
                                mapdata.shortarraymap.AddRange(rowBinCodeList.Select(bc => Convert.ToInt16(bc, 16)).ToList());
                            }
                            else if (mapdata.device.bintype == 3)
                            {
                                int start = 0;
                                int icount = (str1.Length+1) / 4;
                                for (int i = 0; i < icount; i++)
                                {
                                    rowBinCodeList.Add(str1.Substring(start, 3));
                                    start = start + 4;
                                }
                                mapdata.shortarraymap.AddRange(rowBinCodeList.Select(bc => Convert.ToInt16(bc)).ToList());
                            }
                            break;

                        case XmlNodeType.Text: //Display the text in each element.
                            //Console.WriteLine(reader.Value);
                            break;

                        case XmlNodeType.EndElement: //Display the end of the element.
                            //Console.Write("</" + reader.Name);
                            //Console.WriteLine(">");
                            break;
                    }
                }
            }
            catch (XmlException e)
            {
                Console.WriteLine(e.Message);
                // this.Log().ErrorFormat("Read EPCOS Map error.");

                return null;
            }
            return mapdata;
        }

        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        public override bool CreateCustomerMap(string strFileName, MapData _mapdata)
        {
            string Currentdate = String.Format("{0}", DateTime.Now.ToString());
            // Create a new file   
            XmlTextWriter textWriter = new XmlTextWriter(strFileName, null);
            // Opens the document  
            textWriter.WriteStartDocument();
            // Write comments  
            textWriter.WriteComment("?xml version=\"1.0\" encoding=\"UTF-8\"?");

            //<Map xmlns="http://www.semi.org" SubstrateNumber="01" SubstrateType="Wafer" SubstrateId="20QW0381" FormatRevision="SEMI G85-0703">
            textWriter.WriteStartElement("Map");
            textWriter.WriteStartAttribute("xmlns");
            textWriter.WriteString("http://www.semi.org");
            textWriter.WriteStartAttribute("SubstrateNumber");
            textWriter.WriteString(_mapdata.substratenumber);
            textWriter.WriteStartAttribute("SubstrateType");
            textWriter.WriteString(_mapdata.substratetype);
            textWriter.WriteStartAttribute("SubstrateId");
            textWriter.WriteString(_mapdata.substrateid);
            textWriter.WriteStartAttribute("FormatRevision");
            textWriter.WriteString("SEMI G85-0703");

            /* <Device BinType="HexaDecimal" SupplierName="Maxim" LotId="EQWZEA282A" DeviceSizeX="2108.20"
            DeviceSizeY="2108.20" NullBin="F" ProductId="PR41Z" Rows="96" Columns="96" MapType="Array"
            OriginLocation="2" Orientation="0" WaferSize="200" CreateDate="20101028154315" LastModified="20101028154315">*/
            textWriter.WriteStartElement("Device");
            textWriter.WriteStartAttribute("BinType");
            string bintype = MitMap.BinFormatDict[_mapdata.device.bintype];
            textWriter.WriteString(bintype);
            textWriter.WriteStartAttribute("SupplierName");
            textWriter.WriteString(_mapdata.device.suppliername);
            textWriter.WriteStartAttribute("LotId");
            textWriter.WriteString(_mapdata.device.lotid);
            textWriter.WriteStartAttribute("DeviceSizeX");
            if (_mapdata.device.dutms == "mm")
            {
               int idiex = (int)(_mapdata.device.devicesizeX * 1000);// convert to micron
                textWriter.WriteString(idiex.ToString());
            }
            else
            {
                textWriter.WriteString(_mapdata.device.devicesizeX.ToString());
            }
            
            textWriter.WriteStartAttribute("DeviceSizeY");
            if (_mapdata.device.dutms == "mm")
            {
                int idiey = (int)(_mapdata.device.devicesizeY * 1000);// convert to micron
                textWriter.WriteString(idiey.ToString());
            }
            else
            {
                textWriter.WriteString(_mapdata.device.devicesizeY.ToString());
            }
            textWriter.WriteStartAttribute("NullBin");
            string nullbin = "";
            if (_mapdata.device.bintype == 1)
            {
                nullbin = Convert.ToChar(_mapdata.device.nullbin).ToString();
            }
            else if (_mapdata.device.bintype == 3)
            {
                nullbin = _mapdata.device.nullbin.ToString("000");
            }
            else
            {
                nullbin = _mapdata.device.nullbin.ToString("X2");
            }
            textWriter.WriteString(nullbin);
            textWriter.WriteStartAttribute("ProductId");
            textWriter.WriteString(_mapdata.device.productid);
            textWriter.WriteStartAttribute("Rows");
            textWriter.WriteString(_mapdata.device.rows.ToString());
            textWriter.WriteStartAttribute("Columns");
            textWriter.WriteString(_mapdata.device.columns.ToString());
            textWriter.WriteStartAttribute("MapType");
            textWriter.WriteString("Array");
            textWriter.WriteStartAttribute("OriginLocation");
            textWriter.WriteString(_mapdata.device.originlocation.ToString());
            textWriter.WriteStartAttribute("Orientation");
            textWriter.WriteString(_mapdata.NotchOrientation.ToString());
            textWriter.WriteStartAttribute("WaferSize");
            textWriter.WriteString(_mapdata.device.wafersize.ToString());
            textWriter.WriteStartAttribute("CreateDate");
            textWriter.WriteString(Currentdate);

            //<ReferenceDevice ReferenceDeviceX="17" ReferenceDeviceY="72" />
            foreach (ReferenceDevice refdevice in _mapdata.referencedevicelist)
            {
                textWriter.WriteStartElement("ReferenceDevice");//<ReferenceDevice>
                textWriter.WriteStartAttribute("ReferenceDeviceX");
                textWriter.WriteString(refdevice.RefDieX.ToString());
                textWriter.WriteStartAttribute("ReferenceDeviceY");
                textWriter.WriteString(refdevice.RefDieX.ToString());
                textWriter.WriteEndElement();//</ReferenceDevice>
            }
            //<Bin BinCode="01" BinQuality="Pass" BinDescription="Pass Composite Bin" BinCount="6235" />
            foreach (Bin bin in _mapdata.binlist)
            {
                textWriter.WriteStartElement("Bin");//<Bin>
                textWriter.WriteStartAttribute("BinCode");
                textWriter.WriteString(bin.strBinCode);
                textWriter.WriteStartAttribute("BinQuality");
                textWriter.WriteString(bin.binquality);
                textWriter.WriteStartAttribute("BinDescription");
                textWriter.WriteString(bin.bindescription);
                textWriter.WriteStartAttribute("BinCount");
                textWriter.WriteString(bin.bincount);
                textWriter.WriteEndElement();//</Bin>
            }
            //<Data MapName="INS_BUMP" MapVersion="QWZE">
            textWriter.WriteStartElement("Data");//<Data>
            textWriter.WriteStartAttribute("MapName");
            textWriter.WriteString(_mapdata.mapname);
            textWriter.WriteStartAttribute("MapVersion");
            textWriter.WriteString(_mapdata.mapversion);

            List<short> shRowBinCodeList = new List<short>();
            List<string> strRowBinCodeList = new List<string>();
            string strRowBinCodes;
            int rowStart = 0;
            for (int row = 0; row < _mapdata.device.rows; row++)
            {
                shRowBinCodeList = _mapdata.shortarraymap.GetRange(rowStart, _mapdata.device.columns);
                if (_mapdata.device.bintype == 2)
                    strRowBinCodeList = shRowBinCodeList.Select(bc => bc.ToString("X2")).ToList();
                else if (_mapdata.device.bintype == 1)
                    strRowBinCodeList = shRowBinCodeList.Select(bc => Convert.ToChar(bc).ToString()).ToList();
                else if (_mapdata.device.bintype == 3)
                    strRowBinCodeList = shRowBinCodeList.Select(s => s.ToString("000 ")).ToList();//

                strRowBinCodes = string.Join("", strRowBinCodeList.ToArray());
                textWriter.WriteStartElement("Row");//<Row>
                textWriter.WriteCData(strRowBinCodes);
                textWriter.WriteEndElement();//<Row>

                rowStart += _mapdata.device.columns;
            }

            textWriter.WriteEndElement();//</Data>
            textWriter.WriteEndElement();//</Device>
            textWriter.WriteEndElement();//</map>
            // Ends the document.  
            textWriter.WriteEndDocument();
            // close writer  
            textWriter.Close();

            //return strFileName;
            return true;
        }
    }
}