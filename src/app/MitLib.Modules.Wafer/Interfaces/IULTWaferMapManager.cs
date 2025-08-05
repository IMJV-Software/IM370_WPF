using MitLib.Modules.Wafer.Data;
using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace MitLib.Modules.Wafer.Interfaces
{
    internal interface IULTWaferMapManager
    {
        int MaxVisionCount { get; }
        int Notch { get; }
        int PickDegree { get; }
        string LotId { get; }
        string DeviceName { get; }
        SortedDictionary<short, ULTModule> AppModules { get; set; }
        List <UltAppSetting> GpUltAppSetting { get; set; }
        Dictionary<string, ULTModule> GoodandNullModules { get; set; }

        ImageSource DrawULTMap(string path);

        ImageSource EditAllRelatedDie(short parent, bool isParentDraw, short childPCNo, short childAppNo, bool isChildDraw);

        bool ValidatePosition(double[] position);

        string GenerateToolTipContent(double[] position);

        bool IsWithinZoomScale(double currentScaleX, double currentScaleY, double[] originalScale, bool isZoomIn);

        Tuple<List<ScaleNumber>, List<ScaleNumber>> GetScaleNumbersTuple();

        void ReadInitDataFromIniAndInitAppModules();

        void SaveIniData();

        int GetUltMapRotateDegree();

        void SetPickDegreeEnable(bool bPickDegreeEnable);

    }
}