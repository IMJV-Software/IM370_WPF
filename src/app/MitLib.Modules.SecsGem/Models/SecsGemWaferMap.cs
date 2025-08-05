// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemWaferMap.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem wafer map.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Models
{
    /// <summary>
    ///     The secs gem wafer map.
    /// </summary>
    public class SecsGemWaferMap
    {
        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="SecsGemWaferMap" /> class.
        /// </summary>
        public SecsGemWaferMap()
        {
            this.sWaferMapID = string.Empty;
            this.strType = "2";
            this.strFormat = "1";
            this.strFNLoc = "0";
            this.strRotAngle = "0";
            this.strOrgLoc = "0";
            this.strBinCodeEq = string.Empty;
            this.strNullBinCodeEq = string.Empty;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        ///     Gets or sets the s wafer map id.
        /// </summary>
        public string sWaferMapID { get; set; }

        /// <summary>
        ///     Gets or sets the str bin code eq.
        /// </summary>
        public string strBinCodeEq { get; set; }

        /// <summary>
        ///     Gets or sets the str fn loc.
        /// </summary>
        public string strFNLoc { get; set; }

        /// <summary>
        ///     Gets or sets the str format.
        /// </summary>
        public string strFormat { get; set; }

        /// <summary>
        ///     Gets or sets the str null bin code eq.
        /// </summary>
        public string strNullBinCodeEq { get; set; }

        /// <summary>
        ///     Gets or sets the str org loc.
        /// </summary>
        public string strOrgLoc { get; set; }

        /// <summary>
        ///     Gets or sets the str rot angle.
        /// </summary>
        public string strRotAngle { get; set; }

        /// <summary>
        ///     Gets or sets the str type.
        /// </summary>
        public string strType { get; set; }

        #endregion Public Properties
    }
}