using MitLib.Infrastructure.Enums.WaferMap;
using MitLib.Infrastructure.PackageDatas;
using MitLib.Modules.Wafer.Data;
using MitLib.Modules.Wafer.Delegates;
using MitLib.Modules.Wafer.MapManager;
using MitLib.Modules.WaferMap.Data;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Collections.Specialized;
using MitLib.Infrastructure.Data;

namespace MitLib.Modules.Wafer.Interfaces
{
    internal interface IWaferMapManager
    {
        event BinsChangedEventHandler BinsChanged;

        event BinCountersChangedEventHandler BinCountersChanged;

        event MapFileInfoChangedEventHandler MapFileInfoChanged;

        ProcessResult DrawWaferResult { get; }
        short NullBinCode { get; }
        double[] ZoomedRectangleCenter { set; }
        Size MapSize { set; }
        Size ZoomedMapSize { set; }
        Device WaferDevice { get; }
        Tuple<int, int> DefaultMapMaxRowCol { get; }

        //Tuple<int, int> TargetDie1 { set; }
        //Tuple<int, int> TargetDie2 { set; }
        Tuple<int, int> ZoomedRectangleStartRowCol { set; }

        List<List<short>> BinCodeMatrix { get; }
        Tuple<int, int> WaferRowsCols { get; }
        Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> PickBinCodeList { get; set; }
        int TargetDieCount { set; }
        Tuple<int, int> CurrentDieRowCol { get; }

        /// <summary>
        /// Calculate amplification factor for image scaling, the value is greater than or equals to 1.
        /// </summary>
        /// <param name="defaultMap"></param>
        /// <returns>Amplification factor value</returns>
        bool IsWithinZoomScale(double currentScaleX, double currentScaleY, double[] originalScale, bool isZoomIn);

        void OnPackageUpdate(PackageData packageData);

        bool ValidatePosition(double[] position);

        ImageSource EditAllDie(short bincode);

        Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> UpdateBinsFlags(Dictionary<short, Tuple<BinCodeColor, BitVector32, bool>> inputBins);

        Point GenerateDieCenterPositionOnMap(Size mapSize, Tuple<int, int> dieRowCol);

        Tuple<int, int> GetWaferRowCol(int drawingRow, int drawingCol);

        List<MatrixRange> FilterEditedMatrixData(Tuple<int, int> startRowCol, List<Tuple<int, int>> editRowCols, short bincodebool, bool bOverWriteRejectCode = true);

        string GenerateToolTipContent(double[] position, MapType mapType);

        Tuple<int, int> GetDrawingSelectedRowCol(Tuple<int, int> rowCol);

        Tuple<int, int> GetDrawingSelectedRowCol(double[] position, MapType mapType);

        Tuple<int, int> GetSelectedRowCol(Tuple<int, int> drawingRowCol);

        Tuple<List<ScaleNumber>, List<ScaleNumber>> GetScaleNumbersTuple();

        ImageSource DrawWaferMap(string filePath);

        ImageSource DrawWaferMap(DefaultMap defaultMap = null, bool isUseSelectedBinColor = false, params short[] bincodes);

        ImageSource DrawWaferMapWithoutPackage(string filePath);

        Tuple<ImageSource, Tuple<int, int>, List<Tuple<int, int>>, short> EditDie(ImageSource image, MapEditMode mapEditMode, short bincode, Tuple<int, int>[] drawingRowCols, bool bOverWriteRejectCode = true);

        bool DrawTargetDies();

        ImageSource UndoDrawTargetDies();

        bool DrawVerifyDies();

        bool IsVerifyDies(Tuple<int, int> CheckRowCol);

        ImageSource RevertTargetDieDrawing(ImageSource imageSource, int index);

        ImageSource RemoveAllTemporarilyDrawingOnImage();

        ImageSource UpdateMovingDie(Tuple<int, int> newRowCol);

        ImageSource DrawBlinkDie(bool isBlink);

        //void UpdateZoomedRectangleData(double[] centerXY);
        ImageSource DrawZoomedRectangle(double rectThickness);

        ImageSource DrawZoomedMap(ImageSource MapImg);

        ImageSource DrawSelectedMoveDieIndicator(ImageSource imageSource, Tuple<int, int> drawingRowCol);

        ProcessResult SaveMap(string filePath);

        int GetNotchOrientation();

        void UpdateBinCounter();

        void ReadInitDataFromIniAndInitAppModules();
    }
}