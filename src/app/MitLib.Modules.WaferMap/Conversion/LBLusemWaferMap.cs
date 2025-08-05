using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Modules.WaferMap.Interfaces;
using System.IO;
using MitLib.Modules.WaferMap.Data;

namespace MitLib.Modules.WaferMap.Conversion
{
    public class LBLusemWaferMap : WaferMapBase
    {
        #region Constants
        enum MAP_TYPE
        {
            MAP_TYPE_UNKNOWN = -1,
            MAP_TYPE01,
            MAP_TYPE02,
        }
        #endregion

        #region Fields
        private MAP_TYPE m_mapFmt;
        private List<string> m_ExtensionMap;
        #region Map 01 Fields
        #endregion

        #region Map 02 Fields
        private string m_strMap02LotName = "";
        private string m_strMap02OriLotName = "";
        private string m_strMap02SlotNo = "";
        private string m_strMap02DeviceName = "";
        private int m_nMap02WaferSize = 0;
        private int m_nMap02CSX = 0;
        private int m_nMap02CSY = 0;
        private int m_nMap02FlatDir = 0;
        private int m_nMap02MapColSize = 0;
        private int m_nMap02MapRowSize = 0;
        private string m_strMap02WaferOCRID = "";
        private int m_nMap02CasetNo = 0;
        private string m_strMap02TSX = "";
        private string m_strMap02TSY = "";
        private string m_strMap02ESX = "";
        private string m_strMap02ESY = "";
        private int m_nMap02NetDie = 0;
        private int m_nMap02PassDie = 0;
        private int m_nMap02FailDie = 0;
        private string m_strMap02Operator = "";
        private string m_strMap02FileName = "";
        private string m_strMap02FileType = "";
        private string m_strMap02ProgramName = "";
        private string m_strMap02TesterID = "";
        private string m_strMap02ProbeCardNo = "";
        private string m_strMap02WorkType = "";
        private string m_strMap02ChipSize = "";
        private string m_strMap02StartDate = "";
        private string m_strMap02EndDate = "";
        private string m_strMap02CustomLotNo = "";
        #endregion
        #endregion

        #region Constructors and Destructors

        Dictionary<string, int> dictFlatStringToAngle = new Dictionary<string, int>
            { 
              { "BOTTOM", 0},
              { "RIGHT", 270},
              { "UP", 180},
              { "LEFT", 90},
            };

        public LBLusemWaferMap()
        {
            Extension = "";
            m_mapFmt = MAP_TYPE.MAP_TYPE_UNKNOWN;
            m_ExtensionMap = new List<string>();
            m_ExtensionMap.Add(".wmap_a");
            m_ExtensionMap.Add(".MAP");
        }
        #endregion Constructors and Destructors

        /// <summary>
        /// validation of file
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public override string ValidateFile(string filename)
        {
            string extension = Path.GetExtension(filename);
            string strErrorMsg = "Error: This is not ";
            bool bFirstExtension = true;
            foreach (string strCustExtension in m_ExtensionMap)
            {
                if (!bFirstExtension)
                    strErrorMsg = strErrorMsg + " or ";
                if (extension.ToLower() != strCustExtension.ToLower())
                    strErrorMsg = strErrorMsg + strCustExtension;
                else
                    return "";
                bFirstExtension = false;

            }

            return strErrorMsg + " file. Please select correct file";
        }

        /// <summary>
        /// ChipExWaferMap map for C340
        ///  
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        /// 
        public override MapData ReadCustomerMap(string fileName)
        {
            m_mapFmt = DecodeMapType(fileName);

            MapData mapdata = null;

            switch (m_mapFmt)
            {
                case MAP_TYPE.MAP_TYPE01:
                    mapdata = ReadType01Map(fileName);
                    break;

                case MAP_TYPE.MAP_TYPE02:
                    mapdata = ReadType02Map(fileName);
                    break;
            }

            if (mapdata != null)
                Extension = "";

            return mapdata;
        }

        /// <summary>
        /// decode file type
        /// </summary>
        /// <param name="pathToFile"></param>
        /// <returns></returns>
        private MAP_TYPE DecodeMapType(string pathToFile)
        {
            m_mapFmt = MAP_TYPE.MAP_TYPE_UNKNOWN;
            // search thru each line for unique identifier
            foreach (var line in File.ReadAllLines(pathToFile))
            {
                if (line.Contains("<< Wafer Map Data >>"))
                {
                    m_mapFmt = MAP_TYPE.MAP_TYPE01;
                    break;
                }
                else if (line.Contains("[HEADER_START]"))
                {
                    m_mapFmt = MAP_TYPE.MAP_TYPE02;
                    break;
                }
            }
            //
            return m_mapFmt;
        }

        /// <summary>
        /// source file : 8 inch
        /// Contents
        /// << Wafer Map Data >>
        /// $#HEADER#$
        /// Tester-ID               : A#28
        /// Station-Number          : 1
        /// Handler/Prober-Name     : UF2000
        /// Test-Program-Name       : P61D1364N23CD0_08R_R00.pds
        /// Device-Name             : P61D1364N23CD0
        /// Lot-Number              : PJ19430
        /// Wafer-Number            : 01
        /// Title                   : N1
        /// MC                      : 
        /// Probe Card No           : P-E1901-C067O_B
        /// OPERATOR                : 
        /// $#DATE#$
        /// Test-Start-Date 2019/10/06_09:45:59
        /// Test-End-Date   2019/10/06_09:58:53
        /// $#SUBHEADER#$
        ///     Sample	Pass	Pass%	Fail	Fail%	Xmin	Ymin	Xmax	Ymax	D-contact
        ///       3713  3590    96.69    123     3.31      1      1       56      85
        /// $#CATMAP#$
        ///               10        20        30        40        50
        ///      ----+----+----+----+----+----+----+----+----+----+----+---
        ///     |                        .2.3.4.5.6                        
        ///     |                     7..............8                     
        ///     |                   .........9..........                   
        ///     |                 ........................                 
        ///     |                 .23456789.ABCDEFGGH.....                 
        ///     |                 ........................                 
        ///     |              ..... ..... ..... ..... .....               
        ///     |             .234............................             
        ///     |            .....567..........................            
        ///     |           .........89A........................           
        ///     |          .............BCD..EFG..H23..4565......          
        ///     |         ........................................         
        ///     |         ........................................         
        ///     |        .7....................8.................9.        
        ///     |       ............................................       
        ///     |        ....2 ....3 4...5 ..... 6.... 7.... .8... .       
        ///     |      ..............................................      
        ///     |      ..........................................9...      
        ///     |     ................................................     
        ///     |     ................................................     
        ///     |     A.......................B......................C     
        ///     |     ................................................     
        ///     |     ................................................     
        ///     |     ................................................     
        ///     |   .... ..... ..... ..... ..... ..... ..... ..... .....   
        ///     |  DEF.................................................GH  
        ///     |  ......................................................  
        ///     |  ......................................................  
        ///     |  ......................................................  
        ///     | ....2....3....4....5....6....7....8....9....A....B....C. 
        ///     | ...D....E....F....G....H................................ 
        ///     | ........................................................ 
        ///     | ........................................................ 
        ///     |  ..... ..... ..... ..... ..... ..... ..... ..... ..... . 
        ///     |..........................................................
        ///     |2.3.4.5.6.7.8.9.A.B.C.D.E.F.G.GH..........................
        ///     |..........................................................
        ///     |..........................................................
        ///     |................................23456789ABCDEFGH..........
        ///     |..........................................................
        ///     |..........................................................
        ///     |.2...............................2........................
        ///     |. 3.... ..... ..H.. ..... ..... ..3.. ..... ....H ..... ..
        ///     |...4...........G...................4...........G..........
        ///     |....5.........F.....................5.........F...........
        ///     |.....6.......E.......................6.......E............
        ///     |......7.....D.........................7.....D.............
        ///     |.......8...C...........................8...C..............
        ///     |........9.B.............................9.B...............
        ///     |.........A...............................A................
        ///     |..........................................................
        ///     |. ..... ..... ..... ..... ..... ..... ..... ..... ..... ..
        ///     |23..45..67..89..AB..CD..EF..GH..23..45..67..89..AB..CD..EF
        ///     |..........................................................
        ///     |G........................................................H
        ///     |3........................................................2
        ///     | 4......................................................5 
        ///     | 6......................................................7 
        ///     | 9......................................................8 
        ///     | ..........ABCDEFGH............23456789.................. 
        ///     |  ..... ..... ..... ..... ..... ..... ..... ..... .....   
        ///     |  ......................................................  
        ///     |  ....2.................................................  
        ///     |  ........3.................................4...........  
        ///     |   ..............................................5.....   
        ///     |   ....................................................   
        ///     |   .......................6............................   
        ///     |    ..................................................    
        ///     |    .......7..........................................    
        ///     |     .. ..... ..... ..... ..... ..... ..... ..... ...     
        ///     |     ................................................     
        ///     |      ..............................................      
        ///     |      ...8...........9.........A..........B.......C.      
        ///     |       ............................................       
        ///     |       ............................................       
        ///     |        ........E.....................D...........        
        ///     |        ..........................................        
        ///     |         ..........F.............................         
        ///     |           .. ..... ..... ..... ..... ..... ...           
        ///     |           ..........G.........................           
        ///     |           .................H..................           
        ///     |             ................................             
        ///     |              .2..........................34              
        ///     |               5.............6............7               
        ///     |                ..........................                
        ///     |                   89..................                   
        ///     |                       ..........AB                       
        /// $#MAPCHR#$
        ///                  1    1    2    2    3    3    4    4   4
        ///   Cat :0    5    0    5    0    5    0    5    0    5   9
        ///   Chr :.123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmn
        ///        5    5    6    6    7    7    8    8    9    9   9
        ///   Cat :0    5    0    5    0    5    0    5    0    5   9
        ///   Chr :opqrstuvwxyz????????????????????????????????????$@
        /// $#END#$
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private MapData ReadType01Map(string fileName)
        {
            int cols = 0;
            int rows = 0;
            int row1Cols = 0;
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(fileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;

            bool mapSection = false;
            int mapSectionSkipLine = 2;

            //
            mapdata.mapname = Path.GetFileNameWithoutExtension(fileName);
            //
            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                    {
                        continue;
                    }

                    if (textLine.IndexOf("Lot-Number") >= 0)
                    {
                        int separatorIndex = textLine.IndexOf(':');
                        mapdata.device.lotid = textLine.Substring(separatorIndex + 1);
                        continue;
                    }
                    else if (textLine.IndexOf("$#CATMAP#$") >= 0)
                    {
                        // start of map section
                        mapSection = true;
                        continue;
                    }
                    else if (textLine.IndexOf("$#MAPCHR#$") >= 0)
                    {
                        // end of map section
                        mapSection = false;
                        continue;
                    }
                    else if (mapSection)
                    {
                        if (mapSectionSkipLine-- > 0)
                        {
                            continue;
                        }
                        else
                        {
                            // start decode
                            //
                            int separatorIndex = textLine.IndexOf('|');
                            if (separatorIndex < 0)
                            {
                                // skip
                                continue;
                            }
                            textLine = textLine.Substring(separatorIndex + 1);
                            //
                            rows++;
                            cols = textLine.Length;
                            if (rows == 1)
                            {
                                // track 1st row col for validation
                                row1Cols = cols;
                            }
                            else
                            {
                                if (row1Cols != cols)
                                {
                                    // invalid content
                                    return null;
                                }
                            }

                            // decode individual col
                            foreach (char bin in textLine)
                            {
                                mapdata.shortarraymap.Add((short)bin);
                            }
                        }
                    }
                    //else if (textLine.IndexOf("Flat_Notch :") >= 0)
                    //{
                    //    splitLine = textLine.Split(':');

                    //    int intValue = 0;
                    //    if (!dictFlatStringToAngle.TryGetValue(splitLine[1].Trim(), out intValue))
                    //    {
                    //        intValue = 0;
                    //    }
                    //    mapdata.NotchOrientation = intValue;
                    //    continue;
                    //}


                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            mapdata.device.rows = rows;
            mapdata.device.columns = cols;
            // to be review as customer map don't have dieX & dieY info
            if (PkgMapData != null)
            {
                // use loaded pkg info
                mapdata.device.devicesizeX = PkgMapData.device.devicesizeX;
                mapdata.device.devicesizeY = PkgMapData.device.devicesizeY;
            }
            else
            {
                // set some value for viewer to generate ui
                mapdata.device.devicesizeX = 0.8;
                mapdata.device.devicesizeY = 0.8;
            }
            //
            mapdata.device.nullbin = mapdata.shortarraymap[0];
            //
            mapdata.device.bintype = 2;
            mapdata.NotchOrientation = 0;
            mapdata.device.originlocation = 0;

            return mapdata;
        }


        /// <summary>
        /// source file : 8 inch
        /// Contents
        /// [HEADER_START]
        ///LOTNAME=
        ///ORIGINAL_LOTNAME=
        ///SLOTNO=01
        ///DEVICENAME=SW1828D
        ///WAFERSIZE=8
        ///CSX=1460
        ///CSY=31896
        ///ANGLE=180
        ///MAPCOLSIZE=134
        ///MAPROWSIZE=5
        ///WAFEROCRID=SW1828-03
        ///CASETNO=1
        ///TSX=29
        ///TSY=1
        ///ESX=-1
        ///ESY=1
        ///NETDIE=506
        ///PASSDIE=506
        ///FAILDIE=0
        ///OPERATOR=101700
        ///FILENAME=SW1828D_Standard.MAP
        ///FILETYPE=P-TEST
        ///PROGRAM_NAME=SW1815_PE_A3_2D_R18
        ///TESTER_ID=lpta24
        ///PROBECARDNO=
        ///WORK_TYPE=E2
        ///CHIPSIZE=1460*31896
        ///START_DATE=
        ///END_DATE=
        ///CUSTOMLOTNO=
        ///[HEADER_END]

        ///[DATA_START]
        ///X=1,Y=3,B=4,C=0
        ///X=2,Y=3,B=4,C=0
        ///X=3,Y=3,B=4,C=0
        ///X=4,Y=3,B=4,C=0
        ///X=5,Y=3,B=4,C=0
        ///X=6,Y=3,B=4,C=0
        ///X=7,Y=3,B=4,C=0
        ///X=8,Y=3,B=4,C=0
        ///X=9,Y=2,B=4,C=0
        ///X=9,Y=3,B=4,C=0
        ///X=9,Y=4,B=4,C=0
        ///X=10,Y=2,B=4,C=0
        ///X=10,Y=3,B=4,C=0
        ///X=10,Y=4,B=4,C=0
        ///X=11,Y=2,B=4,C=0
        ///X=11,Y=3,B=4,C=0
        ///X=11,Y=4,B=4,C=0
        ///X=12,Y=2,B=4,C=0
        ///X=12,Y=3,B=4,C=0
        ///X=12,Y=4,B=4,C=0
        ///X=13,Y=2,B=4,C=0
        ///X=13,Y=3,B=4,C=0
        ///X=13,Y=4,B=4,C=0
        ///X=14,Y=2,B=4,C=0
        ///X=14,Y=3,B=4,C=0
        ///X=14,Y=4,B=4,C=0
        ///X=15,Y=2,B=4,C=0
        ///X=15,Y=3,B=4,C=0
        ///X=15,Y=4,B=4,C=0
        ///X=16,Y=2,B=4,C=0
        ///X=16,Y=3,B=4,C=0
        ///X=16,Y=4,B=4,C=0
        ///X=17,Y=2,B=4,C=0
        ///X=17,Y=3,B=4,C=0
        ///X=17,Y=4,B=4,C=0
        ///X=18,Y=2,B=4,C=0
        ///X=18,Y=3,B=4,C=0
        ///X=18,Y=4,B=4,C=0
        ///X=19,Y=2,B=4,C=0
        ///X=19,Y=3,B=4,C=0
        ///X=19,Y=4,B=4,C=0
        ///X=20,Y=2,B=4,C=0
        ///X=20,Y=3,B=4,C=0
        ///X=20,Y=4,B=4,C=0
        ///X=21,Y=2,B=4,C=0
        ///X=21,Y=3,B=4,C=0
        ///X=21,Y=4,B=4,C=0
        ///X=22,Y=2,B=4,C=0
        ///X=22,Y=3,B=4,C=0
        ///X=22,Y=4,B=4,C=0
        ///X=23,Y=2,B=4,C=0
        ///X=23,Y=3,B=4,C=0
        ///X=23,Y=4,B=4,C=0
        ///X=24,Y=2,B=4,C=0
        ///X=24,Y=3,B=4,C=0
        ///X=24,Y=4,B=4,C=0
        ///X=25,Y=2,B=4,C=0
        ///X=25,Y=3,B=4,C=0
        ///X=25,Y=4,B=4,C=0
        ///X=26,Y=2,B=4,C=0
        ///X=26,Y=3,B=4,C=0
        ///X=26,Y=4,B=4,C=0
        ///X=27,Y=2,B=4,C=0
        ///X=27,Y=3,B=4,C=0
        ///X=27,Y=4,B=4,C=0
        ///X=28,Y=2,B=4,C=0
        ///X=28,Y=3,B=4,C=0
        ///X=28,Y=4,B=4,C=0
        ///X=29,Y=1,B=4,C=0
        ///X=29,Y=2,B=4,C=0
        ///X=29,Y=3,B=4,C=0
        ///X=29,Y=4,B=4,C=0
        ///X=29,Y=5,B=4,C=0
        ///X=30,Y=1,B=4,C=0
        ///X=30,Y=2,B=4,C=0
        ///X=30,Y=3,B=4,C=0
        ///X=30,Y=4,B=4,C=0
        ///X=30,Y=5,B=4,C=0
        ///X=31,Y=1,B=4,C=0
        ///X=31,Y=2,B=4,C=0
        ///X=31,Y=3,B=4,C=0
        ///X=31,Y=4,B=4,C=0
        ///X=31,Y=5,B=4,C=0
        ///X=32,Y=1,B=4,C=0
        ///X=32,Y=2,B=4,C=0
        ///X=32,Y=3,B=4,C=0
        ///X=32,Y=4,B=4,C=0
        ///X=32,Y=5,B=4,C=0
        ///X=33,Y=1,B=4,C=0
        ///X=33,Y=2,B=4,C=0
        ///X=33,Y=3,B=4,C=0
        ///X=33,Y=4,B=4,C=0
        ///X=33,Y=5,B=4,C=0
        ///X=34,Y=1,B=4,C=0
        ///X=34,Y=2,B=4,C=0
        ///X=34,Y=3,B=4,C=0
        ///X=34,Y=4,B=4,C=0
        ///X=34,Y=5,B=4,C=0
        ///X=35,Y=1,B=4,C=0
        ///X=35,Y=2,B=4,C=0
        ///X=35,Y=3,B=4,C=0
        ///X=35,Y=4,B=4,C=0
        ///X=35,Y=5,B=4,C=0
        ///X=36,Y=1,B=4,C=0
        ///X=36,Y=2,B=4,C=0
        ///X=36,Y=3,B=4,C=0
        ///X=36,Y=4,B=4,C=0
        ///X=36,Y=5,B=4,C=0
        ///X=37,Y=1,B=4,C=0
        ///X=37,Y=2,B=4,C=0
        ///X=37,Y=3,B=4,C=0
        ///X=37,Y=4,B=4,C=0
        ///X=37,Y=5,B=4,C=0
        ///X=38,Y=1,B=4,C=0
        ///X=38,Y=2,B=4,C=0
        ///X=38,Y=3,B=4,C=0
        ///X=38,Y=4,B=4,C=0
        ///X=38,Y=5,B=4,C=0
        ///X=39,Y=1,B=4,C=0
        ///X=39,Y=2,B=4,C=0
        ///X=39,Y=3,B=4,C=0
        ///X=39,Y=4,B=4,C=0
        ///X=39,Y=5,B=4,C=0
        ///X=40,Y=1,B=4,C=0
        ///X=40,Y=2,B=4,C=0
        ///X=40,Y=3,B=4,C=0
        ///X=40,Y=4,B=4,C=0
        ///X=40,Y=5,B=4,C=0
        ///X=41,Y=1,B=4,C=0
        ///X=41,Y=2,B=4,C=0
        ///X=41,Y=3,B=4,C=0
        ///X=41,Y=4,B=4,C=0
        ///X=41,Y=5,B=4,C=0
        ///X=42,Y=1,B=4,C=0
        ///X=42,Y=2,B=4,C=0
        ///X=42,Y=3,B=4,C=0
        ///X=42,Y=4,B=4,C=0
        ///X=42,Y=5,B=4,C=0
        ///X=43,Y=1,B=4,C=0
        ///X=43,Y=2,B=4,C=0
        ///X=43,Y=3,B=4,C=0
        ///X=43,Y=4,B=4,C=0
        ///X=43,Y=5,B=4,C=0
        ///X=44,Y=1,B=4,C=0
        ///X=44,Y=2,B=4,C=0
        ///X=44,Y=3,B=4,C=0
        ///X=44,Y=4,B=4,C=0
        ///X=44,Y=5,B=4,C=0
        ///X=45,Y=1,B=4,C=0
        ///X=45,Y=2,B=4,C=0
        ///X=45,Y=3,B=4,C=0
        ///X=45,Y=4,B=4,C=0
        ///X=45,Y=5,B=4,C=0
        ///X=46,Y=1,B=4,C=0
        ///X=46,Y=2,B=4,C=0
        ///X=46,Y=3,B=4,C=0
        ///X=46,Y=4,B=4,C=0
        ///X=46,Y=5,B=4,C=0
        ///X=47,Y=1,B=4,C=0
        ///X=47,Y=2,B=4,C=0
        ///X=47,Y=3,B=4,C=0
        ///X=47,Y=4,B=4,C=0
        ///X=47,Y=5,B=4,C=0
        ///X=48,Y=1,B=4,C=0
        ///X=48,Y=2,B=4,C=0
        ///X=48,Y=3,B=4,C=0
        ///X=48,Y=4,B=4,C=0
        ///X=48,Y=5,B=4,C=0
        ///X=49,Y=1,B=4,C=0
        ///X=49,Y=2,B=4,C=0
        ///X=49,Y=3,B=4,C=0
        ///X=49,Y=4,B=4,C=0
        ///X=49,Y=5,B=4,C=0
        ///X=50,Y=1,B=4,C=0
        ///X=50,Y=2,B=4,C=0
        ///X=50,Y=3,B=4,C=0
        ///X=50,Y=4,B=4,C=0
        ///X=50,Y=5,B=4,C=0
        ///X=51,Y=1,B=4,C=0
        ///X=51,Y=2,B=4,C=0
        ///X=51,Y=3,B=4,C=0
        ///X=51,Y=4,B=4,C=0
        ///X=51,Y=5,B=4,C=0
        ///X=52,Y=1,B=4,C=0
        ///X=52,Y=2,B=4,C=0
        ///X=52,Y=3,B=4,C=0
        ///X=52,Y=4,B=4,C=0
        ///X=52,Y=5,B=4,C=0
        ///X=53,Y=1,B=4,C=0
        ///X=53,Y=2,B=4,C=0
        ///X=53,Y=3,B=4,C=0
        ///X=53,Y=4,B=4,C=0
        ///X=53,Y=5,B=4,C=0
        ///X=54,Y=1,B=4,C=0
        ///X=54,Y=2,B=4,C=0
        ///X=54,Y=3,B=4,C=0
        ///X=54,Y=4,B=4,C=0
        ///X=54,Y=5,B=4,C=0
        ///X=55,Y=1,B=4,C=0
        ///X=55,Y=2,B=4,C=0
        ///X=55,Y=3,B=4,C=0
        ///X=55,Y=4,B=4,C=0
        ///X=55,Y=5,B=4,C=0
        ///X=56,Y=1,B=4,C=0
        ///X=56,Y=2,B=4,C=0
        ///X=56,Y=3,B=4,C=0
        ///X=56,Y=4,B=4,C=0
        ///X=56,Y=5,B=4,C=0
        ///X=57,Y=1,B=4,C=0
        ///X=57,Y=2,B=4,C=0
        ///X=57,Y=3,B=4,C=0
        ///X=57,Y=4,B=4,C=0
        ///X=57,Y=5,B=4,C=0
        ///X=58,Y=1,B=4,C=0
        ///X=58,Y=2,B=4,C=0
        ///X=58,Y=3,B=4,C=0
        ///X=58,Y=4,B=4,C=0
        ///X=58,Y=5,B=4,C=0
        ///X=59,Y=1,B=4,C=0
        ///X=59,Y=2,B=4,C=0
        ///X=59,Y=3,B=4,C=0
        ///X=59,Y=4,B=4,C=0
        ///X=59,Y=5,B=4,C=0
        ///X=60,Y=1,B=4,C=0
        ///X=60,Y=2,B=4,C=0
        ///X=60,Y=3,B=4,C=0
        ///X=60,Y=4,B=4,C=0
        ///X=60,Y=5,B=4,C=0
        ///X=61,Y=1,B=4,C=0
        ///X=61,Y=2,B=4,C=0
        ///X=61,Y=3,B=4,C=0
        ///X=61,Y=4,B=4,C=0
        ///X=61,Y=5,B=4,C=0
        ///X=62,Y=1,B=4,C=0
        ///X=62,Y=2,B=4,C=0
        ///X=62,Y=3,B=4,C=0
        ///X=62,Y=4,B=4,C=0
        ///X=62,Y=5,B=4,C=0
        ///X=63,Y=1,B=4,C=0
        ///X=63,Y=2,B=4,C=0
        ///X=63,Y=3,B=4,C=0
        ///X=63,Y=4,B=4,C=0
        ///X=63,Y=5,B=4,C=0
        ///X=64,Y=1,B=4,C=0
        ///X=64,Y=2,B=4,C=0
        ///X=64,Y=3,B=4,C=0
        ///X=64,Y=4,B=4,C=0
        ///X=64,Y=5,B=4,C=0
        ///X=65,Y=1,B=4,C=0
        ///X=65,Y=2,B=4,C=0
        ///X=65,Y=3,B=4,C=0
        ///X=65,Y=4,B=4,C=0
        ///X=65,Y=5,B=4,C=0
        ///X=66,Y=1,B=4,C=0
        ///X=66,Y=2,B=4,C=0
        ///X=66,Y=3,B=4,C=0
        ///X=66,Y=4,B=4,C=0
        ///X=66,Y=5,B=4,C=0
        ///X=67,Y=1,B=4,C=0
        ///X=67,Y=2,B=4,C=0
        ///X=67,Y=3,B=4,C=0
        ///X=67,Y=4,B=4,C=0
        ///X=67,Y=5,B=4,C=0
        ///X=68,Y=1,B=4,C=0
        ///X=68,Y=2,B=4,C=0
        ///X=68,Y=3,B=4,C=0
        ///X=68,Y=4,B=4,C=0
        ///X=68,Y=5,B=4,C=0
        ///X=69,Y=1,B=4,C=0
        ///X=69,Y=2,B=4,C=0
        ///X=69,Y=3,B=4,C=0
        ///X=69,Y=4,B=4,C=0
        ///X=69,Y=5,B=4,C=0
        ///X=70,Y=1,B=4,C=0
        ///X=70,Y=2,B=4,C=0
        ///X=70,Y=3,B=4,C=0
        ///X=70,Y=4,B=4,C=0
        ///X=70,Y=5,B=4,C=0
        ///X=71,Y=1,B=4,C=0
        ///X=71,Y=2,B=4,C=0
        ///X=71,Y=3,B=4,C=0
        ///X=71,Y=4,B=4,C=0
        ///X=71,Y=5,B=4,C=0
        ///X=72,Y=1,B=4,C=0
        ///X=72,Y=2,B=4,C=0
        ///X=72,Y=3,B=4,C=0
        ///X=72,Y=4,B=4,C=0
        ///X=72,Y=5,B=4,C=0
        ///X=73,Y=1,B=4,C=0
        ///X=73,Y=2,B=4,C=0
        ///X=73,Y=3,B=4,C=0
        ///X=73,Y=4,B=4,C=0
        ///X=73,Y=5,B=4,C=0
        ///X=74,Y=1,B=4,C=0
        ///X=74,Y=2,B=4,C=0
        ///X=74,Y=3,B=4,C=0
        ///X=74,Y=4,B=4,C=0
        ///X=74,Y=5,B=4,C=0
        ///X=75,Y=1,B=4,C=0
        ///X=75,Y=2,B=4,C=0
        ///X=75,Y=3,B=4,C=0
        ///X=75,Y=4,B=4,C=0
        ///X=75,Y=5,B=4,C=0
        ///X=76,Y=1,B=4,C=0
        ///X=76,Y=2,B=4,C=0
        ///X=76,Y=3,B=4,C=0
        ///X=76,Y=4,B=4,C=0
        ///X=76,Y=5,B=4,C=0
        ///X=77,Y=1,B=4,C=0
        ///X=77,Y=2,B=4,C=0
        ///X=77,Y=3,B=4,C=0
        ///X=77,Y=4,B=4,C=0
        ///X=77,Y=5,B=4,C=0
        ///X=78,Y=1,B=4,C=0
        ///X=78,Y=2,B=4,C=0
        ///X=78,Y=3,B=4,C=0
        ///X=78,Y=4,B=4,C=0
        ///X=78,Y=5,B=4,C=0
        ///X=79,Y=1,B=4,C=0
        ///X=79,Y=2,B=4,C=0
        ///X=79,Y=3,B=4,C=0
        ///X=79,Y=4,B=4,C=0
        ///X=79,Y=5,B=4,C=0
        ///X=80,Y=1,B=4,C=0
        ///X=80,Y=2,B=4,C=0
        ///X=80,Y=3,B=4,C=0
        ///X=80,Y=4,B=4,C=0
        ///X=80,Y=5,B=4,C=0
        ///X=81,Y=1,B=4,C=0
        ///X=81,Y=2,B=4,C=0
        ///X=81,Y=3,B=4,C=0
        ///X=81,Y=4,B=4,C=0
        ///X=81,Y=5,B=4,C=0
        ///X=82,Y=1,B=4,C=0
        ///X=82,Y=2,B=4,C=0
        ///X=82,Y=3,B=4,C=0
        ///X=82,Y=4,B=4,C=0
        ///X=82,Y=5,B=4,C=0
        ///X=83,Y=1,B=4,C=0
        ///X=83,Y=2,B=4,C=0
        ///X=83,Y=3,B=4,C=0
        ///X=83,Y=4,B=4,C=0
        ///X=83,Y=5,B=4,C=0
        ///X=84,Y=1,B=4,C=0
        ///X=84,Y=2,B=4,C=0
        ///X=84,Y=3,B=4,C=0
        ///X=84,Y=4,B=4,C=0
        ///X=84,Y=5,B=4,C=0
        ///X=85,Y=1,B=4,C=0
        ///X=85,Y=2,B=4,C=0
        ///X=85,Y=3,B=4,C=0
        ///X=85,Y=4,B=4,C=0
        ///X=85,Y=5,B=4,C=0
        ///X=86,Y=1,B=4,C=0
        ///X=86,Y=2,B=4,C=0
        ///X=86,Y=3,B=4,C=0
        ///X=86,Y=4,B=4,C=0
        ///X=86,Y=5,B=4,C=0
        ///X=87,Y=1,B=4,C=0
        ///X=87,Y=2,B=4,C=0
        ///X=87,Y=3,B=4,C=0
        ///X=87,Y=4,B=4,C=0
        ///X=87,Y=5,B=4,C=0
        ///X=88,Y=1,B=4,C=0
        ///X=88,Y=2,B=4,C=0
        ///X=88,Y=3,B=4,C=0
        ///X=88,Y=4,B=4,C=0
        ///X=88,Y=5,B=4,C=0
        ///X=89,Y=1,B=4,C=0
        ///X=89,Y=2,B=4,C=0
        ///X=89,Y=3,B=4,C=0
        ///X=89,Y=4,B=4,C=0
        ///X=89,Y=5,B=4,C=0
        ///X=90,Y=1,B=4,C=0
        ///X=90,Y=2,B=4,C=0
        ///X=90,Y=3,B=4,C=0
        ///X=90,Y=4,B=4,C=0
        ///X=90,Y=5,B=4,C=0
        ///X=91,Y=1,B=4,C=0
        ///X=91,Y=2,B=4,C=0
        ///X=91,Y=3,B=4,C=0
        ///X=91,Y=4,B=4,C=0
        ///X=91,Y=5,B=4,C=0
        ///X=92,Y=1,B=4,C=0
        ///X=92,Y=2,B=4,C=0
        ///X=92,Y=3,B=4,C=0
        ///X=92,Y=4,B=4,C=0
        ///X=92,Y=5,B=4,C=0
        ///X=93,Y=1,B=4,C=0
        ///X=93,Y=2,B=4,C=0
        ///X=93,Y=3,B=4,C=0
        ///X=93,Y=4,B=4,C=0
        ///X=93,Y=5,B=4,C=0
        ///X=94,Y=1,B=4,C=0
        ///X=94,Y=2,B=4,C=0
        ///X=94,Y=3,B=4,C=0
        ///X=94,Y=4,B=4,C=0
        ///X=94,Y=5,B=4,C=0
        ///X=95,Y=1,B=4,C=0
        ///X=95,Y=2,B=4,C=0
        ///X=95,Y=3,B=4,C=0
        ///X=95,Y=4,B=4,C=0
        ///X=95,Y=5,B=4,C=0
        ///X=96,Y=1,B=4,C=0
        ///X=96,Y=2,B=4,C=0
        ///X=96,Y=3,B=4,C=0
        ///X=96,Y=4,B=4,C=0
        ///X=96,Y=5,B=4,C=0
        ///X=97,Y=1,B=4,C=0
        ///X=97,Y=2,B=4,C=0
        ///X=97,Y=3,B=4,C=0
        ///X=97,Y=4,B=4,C=0
        ///X=97,Y=5,B=4,C=0
        ///X=98,Y=1,B=4,C=0
        ///X=98,Y=2,B=4,C=0
        ///X=98,Y=3,B=4,C=0
        ///X=98,Y=4,B=4,C=0
        ///X=98,Y=5,B=4,C=0
        ///X=99,Y=1,B=4,C=0
        ///X=99,Y=2,B=4,C=0
        ///X=99,Y=3,B=4,C=0
        ///X=99,Y=4,B=4,C=0
        ///X=99,Y=5,B=4,C=0
        ///X=100,Y=1,B=4,C=0
        ///X=100,Y=2,B=4,C=0
        ///X=100,Y=3,B=4,C=0
        ///X=100,Y=4,B=4,C=0
        ///X=100,Y=5,B=4,C=0
        ///X=101,Y=1,B=4,C=0
        ///X=101,Y=2,B=4,C=0
        ///X=101,Y=3,B=4,C=0
        ///X=101,Y=4,B=4,C=0
        ///X=101,Y=5,B=4,C=0
        ///X=102,Y=1,B=4,C=0
        ///X=102,Y=2,B=4,C=0
        ///X=102,Y=3,B=4,C=0
        ///X=102,Y=4,B=4,C=0
        ///X=102,Y=5,B=4,C=0
        ///X=103,Y=2,B=4,C=0
        ///X=103,Y=3,B=4,C=0
        ///X=103,Y=4,B=4,C=0
        ///X=104,Y=2,B=4,C=0
        ///X=104,Y=3,B=4,C=0
        ///X=104,Y=4,B=4,C=0
        ///X=105,Y=2,B=4,C=0
        ///X=105,Y=3,B=4,C=0
        ///X=105,Y=4,B=4,C=0
        ///X=106,Y=2,B=4,C=0
        ///X=106,Y=3,B=4,C=0
        ///X=106,Y=4,B=4,C=0
        ///X=107,Y=2,B=4,C=0
        ///X=107,Y=3,B=4,C=0
        ///X=107,Y=4,B=4,C=0
        ///X=108,Y=2,B=4,C=0
        ///X=108,Y=3,B=4,C=0
        ///X=108,Y=4,B=4,C=0
        ///X=109,Y=2,B=4,C=0
        ///X=109,Y=3,B=4,C=0
        ///X=109,Y=4,B=4,C=0
        ///X=110,Y=2,B=4,C=0
        ///X=110,Y=3,B=4,C=0
        ///X=110,Y=4,B=4,C=0
        ///X=111,Y=2,B=4,C=0
        ///X=111,Y=3,B=4,C=0
        ///X=111,Y=4,B=4,C=0
        ///X=112,Y=2,B=4,C=0
        ///X=112,Y=3,B=4,C=0
        ///X=112,Y=4,B=4,C=0
        ///X=113,Y=2,B=4,C=0
        ///X=113,Y=3,B=4,C=0
        ///X=113,Y=4,B=4,C=0
        ///X=114,Y=2,B=4,C=0
        ///X=114,Y=3,B=4,C=0
        ///X=114,Y=4,B=4,C=0
        ///X=115,Y=2,B=4,C=0
        ///X=115,Y=3,B=4,C=0
        ///X=115,Y=4,B=4,C=0
        ///X=116,Y=2,B=4,C=0
        ///X=116,Y=3,B=4,C=0
        ///X=116,Y=4,B=4,C=0
        ///X=117,Y=2,B=4,C=0
        ///X=117,Y=3,B=4,C=0
        ///X=117,Y=4,B=4,C=0
        ///X=118,Y=2,B=4,C=0
        ///X=118,Y=3,B=4,C=0
        ///X=118,Y=4,B=4,C=0
        ///X=119,Y=2,B=4,C=0
        ///X=119,Y=3,B=4,C=0
        ///X=119,Y=4,B=4,C=0
        ///X=120,Y=2,B=4,C=0
        ///X=120,Y=3,B=4,C=0
        ///X=120,Y=4,B=4,C=0
        ///X=121,Y=2,B=4,C=0
        ///X=121,Y=3,B=4,C=0
        ///X=121,Y=4,B=4,C=0
        ///X=122,Y=2,B=4,C=0
        ///X=122,Y=3,B=4,C=0
        ///X=122,Y=4,B=4,C=0
        ///X=123,Y=3,B=4,C=0
        ///X=124,Y=3,B=4,C=0
        ///X=125,Y=3,B=4,C=0
        ///X=126,Y=3,B=4,C=0
        ///X=127,Y=3,B=4,C=0
        ///X=128,Y=3,B=4,C=0
        ///X=129,Y=3,B=4,C=0
        ///X=130,Y=3,B=4,C=0
        ///[DATA_END]

        
        
        /// <summary>
        /// CreateCustomerMap
        /// </summary>
        /// <param name="strFileName"></param>
        /// <param name="_mapdata"></param>
        /// <returns></returns>
        private MapData ReadType02Map(string fileName)
        {
            bool bReadHeader = false;
            bool bReadData = false;
            string strPattern = @"\w=";
            //read from .MAP file
            var mapdata = new MapData();
            StreamReader objReader = new StreamReader(fileName, System.Text.Encoding.Default);  // !! MUST use Default encoding for proper decode bincode > 127 !!
            string textLine = String.Empty;
            List<List<char>> TempMapData = new List<List<char>>();
            try
            {
                do
                {
                    textLine = objReader.ReadLine();
                    if (String.IsNullOrEmpty(textLine))
                        continue;

                    if (textLine.Contains("HEADER_START"))
                    {
                        bReadHeader = true;
                        continue;
                    }
                    else if (textLine.Contains("HEADER_END"))
                    {
                        bReadHeader = false;
                        continue;
                    }
                    else if (textLine.Contains("DATA_START"))
                    {
                        bReadData = true;
                        //Generate full Map with non valid based on row and col first
                        for (int i = 0; i < m_nMap02MapRowSize; ++i)
                        {
                            List<char> cListRowData = new List<char>();
                            for (int j = 0; j < m_nMap02MapColSize; ++j)
                                cListRowData.Add('0');
                            TempMapData.Add(cListRowData);
                        }
                        continue;
                    }
                    else if (textLine.Contains("DATA_END"))
                    {
                        bReadData = false;
                        continue;
                    }
                    else if (bReadHeader)
                    {
                        DecipherWaferDetailsForMap02(textLine);
                        continue;
                    }
                    else if (bReadData)
                    {
                        textLine = textLine.Replace(",", string.Empty);
                        string[] strElements = System.Text.RegularExpressions.Regex.Split(textLine, strPattern);
                        if (strElements.Length < 5)
                            return null;
                        TempMapData[Int32.Parse(strElements[2]) - 1][Int32.Parse(strElements[1]) - 1] = strElements[3].ToCharArray()[0];
                    }

                } while (objReader.Peek() != -1);
                objReader.Close();
            }
            catch
            {
                return null;
            }

            for (int i = 0; i < m_nMap02MapRowSize; ++i)
            {
                foreach (char bin in TempMapData[i])
                    mapdata.shortarraymap.Add((short)bin);
            }

            //foreach (char bin in MapData[])
            //mapdata.shortarraymap.Add((short)bin);
            mapdata.device.rows = m_nMap02MapRowSize;
            mapdata.device.columns = m_nMap02MapColSize;
            // to be review as customer map don't have dieX & dieY info
            if (PkgMapData != null)
            {
                // use loaded pkg info
                mapdata.device.devicesizeX = PkgMapData.device.devicesizeX;
                mapdata.device.devicesizeY = PkgMapData.device.devicesizeY;
            }
            else
            {
                // set some value for viewer to generate ui
                mapdata.device.devicesizeX = 0.8;
                mapdata.device.devicesizeY = 0.8;
            }
            //
            mapdata.device.nullbin = mapdata.shortarraymap[0];
            //
            mapdata.device.bintype = 2;
            mapdata.NotchOrientation = m_nMap02FlatDir;
            mapdata.device.originlocation = 0;

            return mapdata;
        }

        private void DecipherWaferDetailsForMap02(string strTextLine)
        {
            if (strTextLine.Contains("LOTNAME"))
            {
                m_strMap02LotName = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("ORIGINAL_LOTNAME"))
            {
                m_strMap02OriLotName = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("SLOTNO"))
            {
                m_strMap02SlotNo = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("DEVICENAME"))
            {
                m_strMap02DeviceName = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("WAFERSIZE"))
            {
                m_nMap02WaferSize = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("CSX"))
            {
                m_nMap02CSX = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("CSY"))
            {
                m_nMap02CSY = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("ANGLE"))
            {
                m_nMap02FlatDir = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("MAPCOLSIZE"))
            {
                m_nMap02MapColSize = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("MAPROWSIZE"))
            {
                m_nMap02MapRowSize = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("WAFEROCRID"))
            {
                m_strMap02WaferOCRID = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("CASETNO"))
            {
                m_nMap02CasetNo = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("TSX"))
            {
                m_strMap02TSX = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("TSY"))
            {
                m_strMap02TSY = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("ESX"))
            {
                m_strMap02ESX = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("ESY"))
            {
                m_strMap02ESY = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("NETDIE"))
            {
                m_nMap02NetDie = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("PASSDIE"))
            {
                m_nMap02PassDie = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("FAILDIE"))
            {
                m_nMap02FailDie = DecodeStringWaferInformationForMap02ToInt(strTextLine);
            }
            else if (strTextLine.Contains("OPERATOR"))
            {
                m_strMap02Operator = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("FILENAME"))
            {
                m_strMap02FileName = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("FILETYPE"))
            {
                m_strMap02FileType = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("PROGRAM_NAME"))
            {
                m_strMap02ProgramName = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("TESTER_ID"))
            {
                m_strMap02TesterID = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("PROBECARDNO"))
            {
                m_strMap02ProbeCardNo = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("WORK_TYPE"))
            {
                m_strMap02WorkType = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("CHIPSIZE"))
            {
                m_strMap02ChipSize = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("START_DATE"))
            {
                m_strMap02StartDate = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("END_DATE"))
            {
                m_strMap02EndDate = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
            else if (strTextLine.Contains("CUSTOMLOTNO"))
            {
                m_strMap02CustomLotNo = DecodeStringWaferInformationForMap02ToString(strTextLine);
            }
        }

        private string DecodeStringWaferInformationForMap02ToString(string strTextLine)
        {
            return strTextLine.Split('=')[1].Trim();
        }

        private int DecodeStringWaferInformationForMap02ToInt(string strTextLine)
        {
            return Int32.Parse(strTextLine.Split('=')[1].Trim().Replace(" ", string.Empty));
        }

        private double DecodeStringWaferInformationForMap02ToDouble(string strTextLine)
        {
            return double.Parse(strTextLine.Split('=')[1].Trim().Replace(" ", string.Empty));
        }

        public override bool CreateCustomerMap(string strFileName, MapData mapdata)
        {
            if (m_mapFmt == MAP_TYPE.MAP_TYPE_UNKNOWN && Extension.Length <= 0)
                return false; // Dont know which map to generate

            //Clear original extension
            
            string extension = Path.GetExtension(strFileName);
            if(extension.Length>0)
                strFileName = strFileName.Replace(extension, string.Empty);

            switch (m_mapFmt)
            {
                case MAP_TYPE.MAP_TYPE01:
                    strFileName = strFileName + m_ExtensionMap[(int)MAP_TYPE.MAP_TYPE01];
                    if (CreateMap01CustomerMap(strFileName, mapdata))
                    {
                        _outputFilename = strFileName;
                        return true;
                    }
                    break;

                case MAP_TYPE.MAP_TYPE02:
                    strFileName = strFileName + m_ExtensionMap[(int)MAP_TYPE.MAP_TYPE02];
                    if (CreateMap02CustomerMap(strFileName, mapdata))
                    {
                        _outputFilename = strFileName;
                        return true;
                    }
                    break;
            }
            return false;
        }

        private bool CreateMap01CustomerMap(string strFileName, MapData mapdata)
        {

            return false;
        }

        private bool CreateMap02CustomerMap(string strFileName, MapData mapdata)
        {

            return false;
        }

    }
}
