using MitLib.Infrastructure.Data;
using MitLib.Infrastructure.RaCPackageDatas;
using MitLib.Infrastructure.RaCPackageHandlers;

namespace MitLib.Infrastructure.Factory
{
    public class RaCPackageHandlerFactory
    {
        public IRaCPackageHandler CreateC330iRaCPackageHandler()
        {
            return new RaCPackageHandler<ReelAutoChangerDto, RaCPackageData, RaCPackageInfo>();
        }

        public IRaCPackageHandler CreateBaseRaCPackageHandler() //Sample
        {
            return new RaCPackageHandlerBase();
        }
    }
}