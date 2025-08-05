namespace MitLib.Modules.Wafer.Data
{
    using InfrastructureModules.DataConversion;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.IniFile;
    using MitLib.Infrastructure.PackageDatas;
    using MitLib.Utility;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Windows;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;
    using WaferMap.Data;
    using System.Collections.Specialized;
    using MitLib.Infrastructure.Enums.WaferMap;

    /// <summary>
    /// Store wafer map related data from package
    /// </summary>
    public class DefaultMap
    {
        public const int MaxBinProxy = 50;

        public double WaferSize { get; set; }
        public double StripSizeX { get; set; }
        public double StripSizeY { get; set; }
        public int StripIsland { get; set; }
        public double WaferEdgeClearance { get; set; }
        public double DieGapX { get; set; }
        public double DieGapY { get; set; }
        public double DieSizeX { get; set; }
        public double DieSizeY { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }
        public int MaxRows { get; set; }
        public int MaxCols { get; set; }
        public int NotchOrientation { get; set; }
        public List<BitVector32> PickBinModes { get; set; }
        public List<short> PickBinCodes { get; set; }
        public List<bool> BinShows { get; set; }
        public WAFERTYPE WaferType { get; set; }

        public DefaultMap(int maxBinProxy = MaxBinProxy)
        {
            PickBinModes = new List<BitVector32>(maxBinProxy);
            PickBinCodes = new List<short>(maxBinProxy);
            BinShows = new List<bool>(maxBinProxy);
        }

        public DefaultMap(PackageData pkg)
        {
            WaferSize = pkg.PackageInfo.WaferSize;
            StripSizeX = pkg.PackageInfo.StripSizeX;
            StripSizeY = pkg.PackageInfo.StripSizeY;
            StripIsland = pkg.PackageInfo.NumOfIsland;
            WaferEdgeClearance = pkg.PackageInfo.WaferEdgeClearance;
            DieGapX = pkg.PackageInfo.DieGapX;
            DieGapY = pkg.PackageInfo.DieGapY;
            DieSizeX = pkg.PackageInfo.DieSizeX;
            DieSizeY = pkg.PackageInfo.DieSizeY;
            Rows = pkg.PackageInfo.NumofWaferRow;
            Cols = pkg.PackageInfo.NumofWaferCol;
            NotchOrientation = 0;
            WaferType = (WAFERTYPE)1;

            var _PickBinModes = BinCodeConversion.GetPickModeList(pkg.PackageInfo.PickBin);
            var _PickBinCodes = BinCodeConversion.GetPickBinCodeList(pkg.PackageInfo.BinConversion);

            PickBinModes = new List<BitVector32>();
            PickBinCodes = new List<short>();
            if ((_PickBinModes.Count > pkg.BinCodeShowCount) && (_PickBinCodes.Count > pkg.BinCodeShowCount))
            {
                for (int i = 0; i < pkg.BinCodeShowCount; i++)
                {
                    PickBinModes.Add(_PickBinModes[i]);
                    PickBinCodes.Add(_PickBinCodes[i]);
                }
            }
            else
            {
                PickBinModes = _PickBinModes;
                PickBinCodes = _PickBinCodes;
            }
        }
    }

    /// <summary>
    /// Defines the <see cref="WaferMapInfo" />
    /// </summary>
    public class WaferMapInfo
    {
        #region Fields & Constant

        #region Constants

        public const int MaxRefDie = 4;

        /// <summary>
        /// for representation row / col outside wafer diameter
        /// </summary>
        public const short NonWaferCode = 0xFF;  // standardise to FF to avoid conflict with pick bin = 0. original was 0

        /// <summary>
        /// Default Empty Code
        /// for initial init map only
        /// during drawing creation
        /// also can be used as default non-existence die within wafer
        /// </summary>
        public readonly short EmptyCode = 36;
        
        /// <summary>
        /// Default nullbincode
        /// changeable according to customer original map
        /// </summary>
        public short NullBinCode = NonWaferCode;

        #endregion Constants

        #endregion Fields & Constant

        #region Constructor & Destructor

        /// <summary>
        /// the wafer map info
        /// </summary>
        public WaferMapInfo()
        {
            SelectedBinCounters = new SortedList<short, int>();
            BinCodeMatrix = new List<List<short>>();
            ULTBinCodeMatrix = new List<List<string>>();// for ult map only
            DefaultMap = new DefaultMap();
            MapData = new MapData();
            DrawMapData = new DrawMapData();
            TargetDies = new List<Tuple<int, int>>
            {
                new Tuple<int, int>(-1, -1),
                new Tuple<int, int>(-1, -1)
            };
            VerifyDies = new List<Tuple<int, int>>();
        }

        public WaferMapInfo DeepCopy()
        {
            WaferMapInfo TargetObj = new WaferMapInfo();
            foreach (var prop in typeof(WaferMapInfo).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public MapData MapData { get; set; }

        public DefaultMap DefaultMap { get; set; }

        public DrawMapData DrawMapData { get; set; }

        /// <summary>
        /// list of number of each bincode. Key = bincode; Value = binCodeCounter
        /// </summary>
        public SortedList<short, int> SelectedBinCounters { get; set; }

        /// <summary>
        /// bincode matrix of the entire map
        /// </summary>
        public List<List<short>> BinCodeMatrix { get; set; }

        /// <summary>
        /// Die Validity Matrix
        /// </summary>
        public bool[][] ValidDiePos { get; set; }

        /// <summary>
        /// Valid Wafer Area
        /// </summary>
        public bool[][] ValidWaferArea { get; set; }

        /// <summary>
        /// ULT bincode matrix of the entire map
        /// </summary>
        public List<List<string>> ULTBinCodeMatrix { get; set; }

        public int RefDieDirection { get; set; }

        public List<Tuple<int, int>> TargetDies { get; set; }

        public List<Tuple<int, int>> VerifyDies { get; set; }

        public Tuple<int, int> zoomedMapRectStartRowCol { get; set; }

        public Tuple<int, int> ZoomedMapPerRowCol { get; set; }

        public Tuple<int, int> CurrentDieRowCol { get; set; }

        #endregion Public Properties

        /// <summary>
        /// Get row and column visual information of specific die based on wafer map direction and die amount.
        /// </summary>
        /// <param name="orgRowColBincode">The row and column index with map origin located at top-left corner.</param>
        /// <returns></returns>
        public DieBinInfo GetSpecificVisualDieInfo(Tuple<int, int, short> orgRowColBincode)
        {
            Tuple<int, int> mapRowsCols = new Tuple<int, int>(DefaultMap.Rows, DefaultMap.Cols);
            return new DieBinInfo(orgRowColBincode, mapRowsCols, RefDieDirection);
        }
        /// <summary>
        /// IsValidDiePos for full map
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="bClusterEnable"></param>
        /// <returns></returns>
        public bool IsValidDiePos(int row, int col)
        {
            int _row = row;
            int _col = col;
           
            if (ValidDiePos[_row][_col])
            {
                return true;
            }
            return false;
        }
    }

    public class WaferMapDrawingInfo
    {
        public WaferMapDrawingInfo DeepCopy()
        {
            WaferMapDrawingInfo TargetObj = new WaferMapDrawingInfo();
            foreach (var prop in typeof(WaferMapDrawingInfo).GetProperties())
            {
                var strValue = prop.GetValue(this, null);
                prop.SetValue(TargetObj, strValue, null);
            }

            return TargetObj;
        }

        /// <summary>
        /// Matrix to draw
        /// </summary>
        public List<List<short>> BinCodeDrawingMatrix { get; set; }

        public Size DrawingMapDieSize { get; set; }

        public Size DrawingMapSize { get; set; }

        public Size DrawingZoomedMapDieSize { get; set; }

        public Size DrawingZoomedMapSize { get; set; }

        public WriteableBitmap WaferMapWBM { get; set; }

        public Rect ZoomedRectangle { get; set; }
    }

    /// <summary>
    /// Defines the <see cref="DieBinInfo" />
    /// </summary>
    public class DieBinInfo
    {
        #region Constructor & Destructor

        public DieBinInfo(Tuple<int, int, short> rowColBincode, Tuple<int, int> mapRowsCols, int mapOrientation)
        {
            Row = rowColBincode.Item1;
            Col = rowColBincode.Item2;
            BinCode = rowColBincode.Item3;
            VisualCol = ((mapOrientation == (int)MapOriginPoint.TopRight) || (mapOrientation == (int)MapOriginPoint.BottomRight)) ? mapRowsCols.Item2 - 1 - Col : Col;
            VisualRow = ((mapOrientation == (int)MapOriginPoint.BottomLeft) || (mapOrientation == (int)MapOriginPoint.BottomRight)) ? mapRowsCols.Item1 - 1 - Row : Row;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        /// <summary>
        /// Map Rows
        /// </summary>
        public int Row { get; set; }

        /// <summary>
        ///  map columns
        /// </summary>
        public int Col { get; set; }

        /// <summary>
        /// bin code
        /// </summary>
        public short BinCode { get; set; }

        public int VisualRow { get; set; }

        public int VisualCol { get; set; }

        #endregion Public Properties
    }

    /// <summary>
    /// Defines the <see cref="DieColorInfo" />
    /// </summary>
    public class DieColorInfo
    {
        #region Constructor & Destructor

        public DieColorInfo(int row, int col, Color color)
        {
            Row = row;
            Col = col;
            DieColor = color;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public int Row { get; set; }

        public int Col { get; set; }

        public Color DieColor { get; set; }

        #endregion Public Properties
    }

    /// <summary>
    /// Defines the <see cref="DrawingInfo" />
    /// </summary>
    public class DrawingInfo
    {
        #region Global Variables

        public static int Stroke = 1;

        /// <summary>
        /// The number of color should equals to MaxBinProxy plus 2.
        /// [0]-nullbin;
        /// [1]-[9]-other bin;
        /// [10]-invalid die position
        /// [11]-unrecognized binCode
        /// </summary>
        public static Color[] ColorPool = new Color[DefaultMap.MaxBinProxy + 2]
        {
            Colors.LightCyan,
            Colors.Yellow,
            Colors.Turquoise,
            Colors.OrangeRed,
            Colors.Blue,
            Colors.Brown,
            Colors.AliceBlue,
            Colors.CadetBlue,
            Colors.DarkBlue,
            Colors.OliveDrab,

            Colors.LightCyan,
            Colors.Yellow,
            Colors.Turquoise,
            Colors.OrangeRed,
            Colors.Blue,
            Colors.Brown,
            Colors.AliceBlue,
            Colors.CadetBlue,
            Colors.DarkBlue,
            Colors.OliveDrab,

            Colors.LightCyan,
            Colors.Yellow,
            Colors.Turquoise,
            Colors.OrangeRed,
            Colors.Blue,
            Colors.Brown,
            Colors.AliceBlue,
            Colors.CadetBlue,
            Colors.DarkBlue,
            Colors.OliveDrab,

            Colors.LightCyan,
            Colors.Yellow,
            Colors.Turquoise,
            Colors.OrangeRed,
            Colors.Blue,
            Colors.Brown,
            Colors.AliceBlue,
            Colors.CadetBlue,
            Colors.DarkBlue,
            Colors.OliveDrab,

            Colors.LightCyan,
            Colors.Yellow,
            Colors.Turquoise,
            Colors.OrangeRed,
            Colors.Blue,
            Colors.Brown,
            Colors.AliceBlue,
            Colors.CadetBlue,
            Colors.DarkBlue,
            Colors.OliveDrab,

            Colors.Silver ,//non-wafer area
            Colors.White//empty die/ null/ invalid bin code color
        };

        #endregion Global Variables

        #region Constructor & Destructor

        public DrawingInfo(int rowNo, int colNo, double pkgDieX, double pkgDieY, bool baseOnPkg = true)
        {
            double ratio = (baseOnPkg) ? pkgDieY / pkgDieX : (double)colNo / (double)rowNo;
            int shortEdgePixels = (rowNo > 400 || colNo > 400) ? 5 : 10;
            if (ratio < 1)
            {
                DieHeight = shortEdgePixels;
                DieWidth = Convert.ToInt32(shortEdgePixels / ratio);
            }
            else
            {
                DieWidth = shortEdgePixels;
                DieHeight = Convert.ToInt32(shortEdgePixels * ratio);
            }

            RectWidth = DieWidth + Stroke;
            RectHeight = DieHeight + Stroke;
            MapHeight = rowNo * RectHeight;
            MapWidth = colNo * RectWidth;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public int MapWidth { get; private set; }

        public int MapHeight { get; private set; }

        public int DieHeight { get; private set; }

        public int DieWidth { get; private set; }

        public int RectWidth { get; private set; }

        public int RectHeight { get; private set; }

        #endregion Public Properties

        #region Private Methods

        #endregion Private Methods

        #region Public Methods

        /// <summary>
        /// The UpdateBinColor
        /// </summary>
        /// <param name="i">The <see cref="int"/></param>
        /// <param name="_color">The <see cref="Color"/></param>
        public static void UpdateBinColor(int i, Color _color)
        {
            ColorPool[i] = _color;
        }

        /// <summary>
        /// ConvertColorToInt32
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static int ConvertColorToInt32(Color color)
        {
            int colorCodeWithAlpha = BitConverter.ToInt32(new byte[] { color.B, color.G, color.R, color.A }, 0);
            return colorCodeWithAlpha;
        }

        /// <summary>
        /// Convert int32 To Color
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Color ConvertInt32ToColor(int data)
        {
            var myColor = System.Drawing.Color.FromArgb(data);
            return System.Windows.Media.Color.FromArgb(myColor.A, myColor.R, myColor.G, myColor.B);
        }

        /// <summary>
        /// The WpfBrushToMediaColor
        /// </summary>
        /// <param name="br">The <see cref="System.Windows.Media.SolidColorBrush"/></param>
        /// <returns>The <see cref="Color"/></returns>
        public static Color WpfBrushToMediaColor(System.Windows.Media.SolidColorBrush br)
        {
            return System.Windows.Media.Color.FromArgb(
                br.Color.A,
                br.Color.R,
                br.Color.G,
                br.Color.B);
        }

        #endregion Public Methods
    }

    /// <summary>
    /// Defines the <see cref="SubMapInfo" />
    /// </summary>
    public struct SubMapInfo
    {
        #region Fields & Constant

        #region Constants

        private const int mapWidth = 350;

        private const int mapHeight = 200;

        #endregion Constants

        #endregion Fields & Constant

        #region Global Variables

        public static int Rows;

        public static int Cols;

        public static int HalfRows;

        public static int HalfCols;

        public static DrawingInfo SubMapDrawInfo;

        #endregion Global Variables

        #region Constructor & Destructor

        public SubMapInfo(double rectX, double rectY, int minRow, int minCol)
        {
            Cols = Convert.ToInt32(mapWidth / rectX);
            Rows = Convert.ToInt32(mapHeight / rectY);

            Cols = Math.Min(Cols, minCol);
            Rows = Math.Min(Rows, minRow);

            Cols = (Cols % 2 == 0) ? Cols + 1 : Cols;
            Rows = (Rows % 2 == 0) ? Rows + 1 : Rows;

            HalfRows = (Rows - 1) / 2;
            HalfCols = (Cols - 1) / 2;
            SubMapDrawInfo = new DrawingInfo(Rows, Cols, rectX, rectY);
        }

        #endregion Constructor & Destructor
    }

    /// <summary>
    /// Defines the <see cref="WaferInfoGridItems" />
    /// </summary>
    public static class WaferInfoGridItems
    {
        #region Global Variables

        public static string WaferSize = "Wafer Size(mm)";

        public static string EdgeClearance = "Edge Clearance(mm)";

        public static string MapOrigin = "Map Origin";

        public static string RowNums = "Row Nums";

        public static string ColNums = "Column Nums";

        public static string DieX = "Die X(mm)";

        public static string DieY = "Die Y(mm)";

        public static string DieGapX = "Die Gap X(mm)";

        public static string DieGapY = "Die Gap Y(mm)";

        public static string NotchOri = "Notch Orientation";

        public static string SelectRow = "SelecteDie Row";

        public static string SelectCol = "SelecteDie Col";

        public static string TotleGoodDie = "Total Good Dies";

        public static List<string> WaferInfoItemNames = new List<string>()
        {
            WaferSize,
            EdgeClearance,
            MapOrigin,
            RowNums,
            ColNums,
            DieX,
            DieY,
            DieGapX,
            DieGapY,
            NotchOri,
            SelectRow,
            SelectCol,
            TotleGoodDie,
        };

        #endregion Global Variables
    }

    /// <summary>
    /// Defines the <see cref="MapInfoItem" />
    /// </summary>
    public class MapInfoItem : ViewModelBase
    {
        #region Constructor & Destructor

        public MapInfoItem(string name, string value)
        {
            ItemName = name;
            ItemValue = value;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public string ItemName
        {
            get { return (GetValue(() => ItemName)); }
            set { SetValue(() => ItemName, value); }
        }

        public string ItemValue
        {
            get { return (GetValue(() => ItemValue)); }
            set { SetValue(() => ItemValue, value); }
        }

        #endregion Public Properties
    }

    /// <summary>
    /// Defines the <see cref="BinCodeColor" />
    /// </summary>
    public class BinCodeColor : ViewModelBase, ICloneable
    {
        #region Fields & Constant

        #region Private Fields

        private short m_binCode;

        private bool m_isDecimal;

        #endregion Private Fields

        #endregion Fields & Constant

        #region Constructor & Destructor

        public BinCodeColor(Color color, short code, int counter, BitVector32 isPick = new BitVector32())
        {
            BinColor = color;
            BinCode = code;
            BinCounter = counter;
            IsDecimal = false;
            IsPick = isPick;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public Color BinColor
        {
            get { return GetValue(() => this.BinColor); }
            set
            {
                SetValue(() => this.BinColor, value);
                BinColorInt = MethodPool.ColorToInt(value);
            }
        }

        public int BinColorInt
        {
            get { return GetValue(() => this.BinColorInt); }
            set { SetValue(() => this.BinColorInt, value); }
        }

        public int BinCounter
        {
            get { return GetValue(() => this.BinCounter); }
            set { SetValue(() => this.BinCounter, value); }
        }

        public string BinCodeString
        {
            get { return GetValue(() => this.BinCodeString); }
            set { SetValue(() => this.BinCodeString, value); }
        }

        public BitVector32 IsPick
        {
            get { return GetValue(() => this.IsPick); }
            set { SetValue(() => this.IsPick, value); }
        }

        public bool IsDecimal
        {
            get { return m_isDecimal; }
            set
            {
                m_isDecimal = value;
                BinCodeString = value ? ((int)BinCode).ToString() : BinCode.ToString();
            }
        }

        public short BinCode
        {
            get { return m_binCode; }
            set { m_binCode = value; }
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        #endregion Public Properties
    }

    /// <summary>
    /// Defines the <see cref="ScaleNumber" />
    /// </summary>
    public class ScaleNumber : ViewModelBase
    {
        #region Constructor & Destructor

        public ScaleNumber(string number)
        {
            Number = number;
        }

        #endregion Constructor & Destructor

        #region Public Properties

        public string Number
        {
            get { return GetValue(() => Number); }
            set { SetValue(() => Number, value); }
        }

        #endregion Public Properties
    }

    public class DrawMapData : ViewModelBase
    {
        // public List<Bin> Bins { get; set; }

        public List<ReferenceDevice> ReferenceDevices { get; set; }

        public Device Device { get; set; }

        public double WaferRadius { get; set; }

        public double WaferSize { get; set; }

        public double StripSizeX { get; set; }

        public double StripSizeY { get; set; }

        public int StripIsland { get; set; }

        public double WaferEdgeClearance { get; set; }

        public double DieGapX { get; set; }

        public double DieGapY { get; set; }

        public Size DieSize { get; set; }

        public Size DrawingDieSize { get; set; }

        public int WaferRows { get; set; }

        public int WaferCols { get; set; }

        public int WaferRotateDegree { get; set; }

        //bincode -> bincodecolor, ispick, isshow
        public Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> Bins { get; set; }

        public Tuple<int, int> MaxRowCol { get; set; }

        public WAFERTYPE WaferType { get; set; }

        public Tuple<int, int> DrawingOffsetSize { get; set; }

        public Tuple<int, int> ClusterOffsetSize { get; set; }
    }
}