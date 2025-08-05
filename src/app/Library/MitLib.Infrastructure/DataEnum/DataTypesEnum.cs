// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataTypesEnum.cs" company="">
//
// </copyright>
// <summary>
//   The DataTypesEnum.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using MitLib.Infrastructure.Behavior;
namespace MitLib.Infrastructure.Data
{
    /// <summary>
    /// The DataTypesEnum.
    /// </summary>
    public enum DataTypesEnum
    {
        /// <summary>
        /// The int.
        /// </summary>
        [EnumMap("Long")]
        LONG = 0,

        /// <summary>
        /// The double.
        /// </summary>
        [EnumMap("Double")]
        DOUBLE,

        /// <summary>
        /// The string.
        /// </summary>
        [EnumMap("Text(255)")]
        TEXT,
        /// <summary>
        /// The Yes/No.
        /// </summary>
        [EnumMap("YESNO")]
        YESNO,
        /// <summary>
        /// the date Time
        /// </summary>
        [EnumMap("DATETIME")]
        DATETIME,

    }

    public struct TableColumnInfo
    {
        public string columnname;
        public DataTypesEnum datatype;
        public string defaultvalue;
        public TableColumnInfo(string _columnname, DataTypesEnum _datatype, string _defaultvalue = "0")
        {
            columnname = _columnname;
            datatype = _datatype;
            defaultvalue = _defaultvalue;
        }
    }
}