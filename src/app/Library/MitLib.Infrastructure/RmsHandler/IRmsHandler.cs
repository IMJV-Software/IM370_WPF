using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MitLib.Infrastructure.RmsHandler
{
    public interface IRmsHandler
    {
        /// <summary>
        /// initialize parameters
        /// </summary>
        void Initialize();

        /// <summary>
        /// check vision option
        /// </summary>
        /// <returns></returns>
        bool WithVisionOption();

        #region Export Recipe
        /// <summary>
        /// Export from MitPkg.mdb to [Recipe].mdb
        /// </summary>
        bool ExportMdb(string recipeName);

        /// <summary>
        /// Query Vision to export recipe
        /// </summary>
        bool ExportVision(string recipeName);

        /// <summary>
        /// Zip to [Recipe].zip
        /// - [Recipe].mdb
        /// - [Recipe]_GP.zip
        /// - GPINFO.zip
        /// </summary>
        bool ZipRecipe(string recipeName);
        #endregion


        #region Import Recipe
        /// <summary>
        /// UnZip from [Recipe].zip
        /// - [Recipe].mdb
        /// - [Recipe]_GP.zip
        /// - GPINFO.zip
        /// </summary>
        bool UnZipRecipe(string recipeName);
        
        /// <summary>
        /// import [Recipe].mdb to MitPkg.mdb
        /// </summary>
        bool ImportMdb(string recipeName);

        /// <summary>
        /// Inform Vision to import recipe
        /// </summary>
        bool ImportVision(string recipeName);
        #endregion

        #region Formatted Recipe
        /// <summary>
        /// Export from [Recipe]_Handler.rcp, [Recipe]_GP.rcp,GPINFO.rcp [Recipe].rcp
        /// </summary>
        bool ExportFormattedRcp(string recipeName);
        /// <summary>
        /// Extract from [Recipe].rcp
        /// - [Recipe]_Handler.rcp
        /// - [Recipe]_GP.rcp
        /// - GPINFO.rcp
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        bool ExtractFormattedRecipe(string recipeName);
        /// <summary>
        /// import [Recipe]_handler.rcp to MitPkg.mdb
        /// </summary>
        bool ImportFormattedRcp(string recipeName);
        #endregion

    }
}
