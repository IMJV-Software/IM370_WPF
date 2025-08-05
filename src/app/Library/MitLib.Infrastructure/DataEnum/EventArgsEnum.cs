using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MitLib.Infrastructure.DataEnum
{
    public enum PackageUpdateType
    {
        /// <summary>
        /// Update packageInfoDto parameter
        /// </summary>
        UPDATE_DATA =0,
        /// <summary>
        /// Update packageInfoDto collection, or update one entire packageInfoDto object
        /// </summary>
        UPDATE_LIST=1
    }
}
