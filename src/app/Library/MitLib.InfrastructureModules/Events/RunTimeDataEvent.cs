// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RunTimeDataEvent.cs" company="">
//
// </copyright>
// <summary>
//   The TRunTimeDataEvent.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.PackageDatas;
    using System;

    /// <summary>
    /// The SaveCalcaulatedMotorPosition Event.
    /// </summary>
    public class SaveCalculatedMotorPositionEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    /// WriteDbToIniFileEvent
    /// </summary>
    public class WriteDbToIniFileEvent : CompositePresentationEvent<Tuple<string, string>>
    {
    }

    /// <summary>
    /// WritePackageInfoEvent
    /// </summary>
    public class WritePackageInfoEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// InitParametersEvent
    /// </summary>
    public class InitParametersEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// save one MotorPos & all MotorSpeed
    /// </summary>
    //public class UpdateMotorSpeedPosInfo: CompositePresentationEvent<Tuple<string, MotorPositionDto>> { }
    /// <summary>
    /// UpdateCassetteInfoEvent
    /// </summary>
    public class UpdateCassetteInfoEvent : CompositePresentationEvent<PackageInfo>
    {
    }

    /// <summary>
    /// WritePackageDataEvent
    /// </summary>
    public class WritePackageDataEvent : CompositePresentationEvent<Tuple<string, string>>
    {
    }

    /// <summary>
    /// WritePackageDataEvent
    /// </summary>
    public class RunTimeDataUpdatedEvent : CompositePresentationEvent<string>
    {
    }
    /// <summary>
    /// LoaderSlotsChangedEvent
    /// </summary>
    public class LoaderSlotsChangedEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// UnloaderSlotsChangedEvent
    /// </summary>
    public class UnloaderSlotsChangedEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// LoaderSlotPitchChangedEvent
    /// </summary>
    public class LoaderSlotPitchChangedEvent : CompositePresentationEvent<double>
    {
    }

    /// <summary>
    /// UnloaderSlotPitchChangedEvent
    /// </summary>
    public class UnloaderSlotPitchChangedEvent : CompositePresentationEvent<double>
    {
    }
}