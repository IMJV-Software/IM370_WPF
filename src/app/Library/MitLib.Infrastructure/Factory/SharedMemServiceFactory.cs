using MitLib.Infrastructure.Interfaces;
using MitLib.Infrastructure.MMFServices;
using nsLotSPC;

namespace MitLib.Infrastructure.Factory
{
    public class SharedMemServiceFactory
    {
        public ISharedMemService CreateC330iSharedMemService()
        {
            return new SharedMemService<eSpcDbl, eSpcLng, eSpcByte>();
        }

        public ISharedMemService CreateBaseSharedMemService() //Sample
        {
            return new SharedMemServiceBase();
        }
    }
}