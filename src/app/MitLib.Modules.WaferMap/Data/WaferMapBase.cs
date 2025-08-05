// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IWaferMap.cs" company="">
//
// </copyright>
// <summary>
//   The IWaferMap interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.WaferMap.Data
{

    using System.Collections.Generic;


    public abstract class WaferMapBase
    {
        public abstract string GetMitMapFile(string mapfilename);

        public abstract string GetCustomerMap(string filename, string mitmapfile);

        public virtual bool ConvertMasterMapFile(string lotNumber, bool checkRowCol)
        {
            return false;
        }

    }
}
