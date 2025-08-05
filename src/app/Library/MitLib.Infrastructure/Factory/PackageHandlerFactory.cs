using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.PackageDatas;
using MitLib.Infrastructure.PackageHandlers;

namespace MitLib.Infrastructure.Factory
{
    public class PackageHandlerFactory
    {
        public IPackageHandler CreateC330iPackageHandler()
        {
            return new PackageHandler<PackageInfoDto, PackageData, PackageInfo>();
        }

        public IPackageHandler CreateBasePackageHandler() //Sample
        {
            return new PackageHandlerBase();
        }
    }
}