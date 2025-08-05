// --------------------------------------------------------------------------------------------------------------------
// <copyright file="enums.cs" company="MIT">
// Copyright 2017 All Rights Reserved
// </copyright>
// <summary>
//
// </summary>
// <author> MIT-SGP\mqli </author>
// <date> 08-11-2017 </date>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Wafer.Data
{
    using MitLib.Infrastructure.Behavior;

    public enum GroupSetMode
    {
        [DisplayString(ResourceKey = "Group Disable")]
        Disable,

        [DisplayString(ResourceKey = "Group Set")]
        Set,

        [DisplayString(ResourceKey = "Group Reset")]
        Reset
    }

    public enum LastUnitSetMode
    {
        [DisplayString(ResourceKey = "LastUnit Disable")]
        Disable,

        [DisplayString(ResourceKey = "LastUnit Set")]
        Set,

        [DisplayString(ResourceKey = "LastUnit Reset")]
        Reset
    }

    public enum SingleUnitSetMode
    {
        [DisplayString(ResourceKey = "Single Disable")]
        Disable,

        [DisplayString(ResourceKey = "Single Set")]
        Set,

        [DisplayString(ResourceKey = "Single Reset")]
        Reset
    }

    public enum ColorMapInfo
    {
        /// <summary>
        /// The first provided color in color pool is used for nullBinCode color by default.
        /// </summary>
        //NullBinColorIndex =0,
        /// <summary>
        /// LightGray color by default. Indicate the area outside of wafer ring.
        /// </summary>
        NonWaferAreaColorIndex = DefaultMap.MaxBinProxy,

        /// <summary>
        /// White color by default. Indicate die with unrecognizaed bincode.
        /// </summary>
        EmptyOrInvalidBinCodeColorIndex,//wafer area without die color
    }

    public enum WaferOrientation
    {
        /// <summary>
        /// notch at bottom position
        /// </summary>
        Degree_0 = 0,

        /// <summary>
        /// nothc at left position
        /// </summary>
        Degree_90 = 90,

        /// <summary>
        /// notch at top position
        /// </summary>
        Degree_180 = 180,

        /// <summary>
        /// notch at right position
        /// </summary>
        Degree_270 = 270,
    }

    public enum MapOriginPoint
    {
        DefaultOri = 0,
        TopRight = 1,
        TopLeft = 2,
        BottomLeft = 3,
        BottomRight = 4,
    }
}