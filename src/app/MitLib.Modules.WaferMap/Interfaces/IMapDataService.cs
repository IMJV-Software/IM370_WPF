using MitLib.Infrastructure.PackageDatas;
using System.Collections.Generic;

namespace MitLib.Modules.WaferMap.Interfaces
{
    public interface IMapDataService
    {
        List<List<char>> GenerateBinCodeMatrixForDrawing(PackageInfo pkg, char bincode = (char)32);
    }
}