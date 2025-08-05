using MitLib.InfrastructureModules.FlatBuffers.Methods;
using MitLib.Modules.Wafer.Data;
using MitMapType;
using System.Collections.Generic;
using System;

namespace MitLib.Modules.Wafer.Service
{
    public class ULTFbMapService
    {
        public ULTMapInfo GetULTMITWaferMapData(string filename)
        {
            ULTMapInfo uLTMapInfo = null;
            List<UltBinFbDTO> ultBinFbDTOs = new List<UltBinFbDTO>();
            //var buffer = Deserialize(filename);

            using (FbHelper<MapRoot> UltFbMapFbHelper = new FbHelper<MapRoot>("UltMapRoot2"))
            {
                var obj = UltFbMapFbHelper.DeserializeDataFromFile(filename);
                if (!obj.Equals(default(MapRoot)))
                {
                    uLTMapInfo = new ULTMapInfo();
                    try
                    {
                        WaferInfoFbDTO mitMapFbDTO = UltFbMapFbHelper.ConvertSinglePropertyFromFbByName<TblWaferInfo?, WaferInfoFbDTO>(obj.WaferInfo);

                        LotInfoFbDTO mitLotFbDTO = UltFbMapFbHelper.ConvertSinglePropertyFromFbByName<TblLotInfo?, LotInfoFbDTO>(obj.LotInfo);

                        for (int i = 0; i < obj.UltLength; i++)
                            ultBinFbDTOs.Add(UltFbMapFbHelper.ConvertSinglePropertyFromFbByName<stUnitInfo?, UltBinFbDTO>(obj.Ult(i)));

                        uLTMapInfo.MaxRows = (int)mitMapFbDTO.MaxRowCol.Y;
                        uLTMapInfo.MaxCols = (int)mitMapFbDTO.MaxRowCol.X;
                        uLTMapInfo.DeviceHeight = mitMapFbDTO.DieSize.Y;
                        uLTMapInfo.DeviceWidth = mitMapFbDTO.DieSize.X;
                        uLTMapInfo.Notch = mitMapFbDTO.Notch;
                        uLTMapInfo.ULTBins = RefactorUltBin(ultBinFbDTOs, uLTMapInfo.MaxRows, uLTMapInfo.MaxCols);
                        uLTMapInfo.PickDegree = mitMapFbDTO.PickDegree;
                        uLTMapInfo.LotId = mitLotFbDTO.LotNum;
                        uLTMapInfo.DeviceName = mitLotFbDTO.PackageName;
                        uLTMapInfo.WaferId = mitMapFbDTO.WaferId;
                        uLTMapInfo.MapIdType = mitMapFbDTO.MapId;
                        uLTMapInfo.DieGapX = mitMapFbDTO.DieGap.X;
                        uLTMapInfo.DieGapY = mitMapFbDTO.DieGap.Y;
                        uLTMapInfo.WaferFab = mitMapFbDTO.WaferFab;
                        uLTMapInfo.FabCode = mitMapFbDTO.FabCode;
                        uLTMapInfo.IntCode = mitMapFbDTO.IntCode;
                        uLTMapInfo.DesignId = mitMapFbDTO.DesignId;
                        uLTMapInfo.Layout = mitMapFbDTO.Layout;
                        uLTMapInfo.ScribLot = mitMapFbDTO.ScribLot;
                        uLTMapInfo.RefDie = mitMapFbDTO.RefDie;
                        uLTMapInfo.RefChipDir = mitMapFbDTO.RefChipDir;
                        uLTMapInfo.WaferSize = mitMapFbDTO.WaferSize;
                        uLTMapInfo.EdgeClearance = mitMapFbDTO.EdgeClearance;
                        uLTMapInfo.StartLoc = mitMapFbDTO.StartLoc;
                    }
                    catch (Exception)
                    {
                        //Invalid data format
                        uLTMapInfo = null;
                    }
                }
            }

            return uLTMapInfo;
        }

        private List<List<ULTBinInfo>> RefactorUltBin(List<UltBinFbDTO> ultBinFbDTOs, int maxRow, int maxCol)
        {
            var ultBins = new List<List<ULTBinInfo>>();
            for (int i = 0; i < maxRow; i++)
            {
                ultBins.Add(new List<ULTBinInfo>());
                for (int j = 0; j < maxCol; j++)
                {
                    ultBins[i].Add(new ULTBinInfo(ultBinFbDTOs[i * maxCol + j]));
                }
            }

            return ultBins;
        }
    }
}