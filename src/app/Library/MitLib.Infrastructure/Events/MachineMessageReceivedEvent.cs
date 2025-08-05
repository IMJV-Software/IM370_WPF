// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MachineMessageReceivedEvent.cs" company="">
//
// </copyright>
// <summary>
//   The machine message received event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using MitLib.Infrastructure.Models;
    using System;
    using System.Collections.Generic;
    using System.Collections.Concurrent;

    /// <summary>
    /// The machine message received event.
    /// </summary>
    public class MachineMessageReceivedEvent : CompositePresentationEvent<MachineMessage>
    {
    }

    /// <summary>
    /// The machine run mode event.
    /// </summary>
    public class MachineRunModeUpdateEvent : CompositePresentationEvent<RunModeEnum>
    {
    }

    /// <summary>
    /// The machine operation mode event.
    /// </summary>
    public class MachineOperationModeUpdateEvent : CompositePresentationEvent<int>
    {
    }

    public class MachineEngineerModeTriggerEvent : CompositePresentationEvent<bool> { }

    /// <summary>
    /// The machine message disply event.
    /// </summary>

    public class MachineMessageDisplayEvent : CompositePresentationEvent<ConcurrentQueue<PostMessageDisplay>>
    {
    }

    public class MachineMessageOthersDisplayEvent : CompositePresentationEvent<PostMessageDisplay>
    {
    }

    public class MachineMessageUpdateDisplayEvent : CompositePresentationEvent<PostMessageDisplay>
    {
    }

    public class MachineWaferMapLoadedEvent : CompositePresentationEvent<Tuple<LoadFileInfo, int, bool>>
    {
    }

    public class MachineRejectTrayMapLoadedEvent : CompositePresentationEvent<LoadFileInfo>
    {
    }

    /// <summary>
    /// The machine wafer map unloaded event.
    /// </summary>
    public class MachineWaferMapUnloadedEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The machine job page display event.
    /// </summary>
    public class MachineJobPageDisplayEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The machine job page display event.
    /// </summary>
    public class MachineSecsgemMainPageDisplayEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// The maintenance message display event.
    /// </summary>
    public class MaintenanceMessageDisplayEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Button Start event.
    /// </summary>
    public class MachineButtonStartEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Button Stop event.
    /// </summary>
    public class MachineButtonStopEvent : CompositePresentationEvent<string>
    {
    }

    public class MachineAutoRejectEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Button Reset event.
    /// </summary>
    public class MachineButtonResetEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Button Restart event.
    /// </summary>
    public class MachineButtonRestartEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Button Reset event.
    /// </summary>
    public class MachineButtonPurgeProcessEvent : CompositePresentationEvent<string>
    {
    }

    public class MachinePurgeCompletedEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Main Message update event.
    /// </summary>
    public class MachineMainMessageUpdateEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine  Main Display update event.
    /// </summary>
    public class MachineMainDiplayUpdateEvent : CompositePresentationEvent<Tuple<bool, string>>
    {
    }

    public class MachineMainButtonUpdateEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Door Switch sensor update event.
    /// </summary>
    public class MachineDoorSwitchSensorEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Door Switch sensor update event.
    /// </summary>
    public class MachineDoorSwitchCheckEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Machine Operator Process Begin Event.
    /// </summary>
    public class MachineOperatorProcessBeginEvent : CompositePresentationEvent<string>
    {
    }

    public class WaferMapBinUpdateEvent : CompositePresentationEvent<Tuple<int, int, short>>
    {
    }

    public class RejectTrayMapBinUpdateEvent : CompositePresentationEvent<Tuple<int, int, short>>
    {
    }

    public class WaferMapDieMoveDisplayEvent : CompositePresentationEvent<Tuple<int, int>>
    {
    }

    public class RejectTrayMapDieMoveDisplayEvent : CompositePresentationEvent<Tuple<int, int>>
    {
    }

    /// <summary>
    /// The machine wafer map loaded event.
    /// </summary>
    public class MachineStartRunEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The Maintenance Data Change Event
    /// </summary>
    public class MaintenanceMotorDataChangeEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// The Maintenance output  Data Change Event
    /// </summary>
    public class MaintenanceOutputDataChangeEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// PNP finish a full step event
    /// </summary>
    public class MachinePNPOnFullStepEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// PNP visiion inspection done event
    /// </summary>
    public class MachinePNPOnVisionInspectionDoneEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// MachineControlMessageReceivedEvent
    /// </summary>
    public class MachineControlMessageReceivedEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// Machine Control Message Display Event
    /// </summary>
    public class MachineControlMessageDisplayEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// MachineMaintenanceModeEvent
    /// </summary>
    public class MachineMaintenanceModeEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// MachineMaintenanceModeEvent
    /// </summary>
    public class MachineInputIODisplayEvent : CompositePresentationEvent<bool>
    {
    }
    /// <summary>
    /// MachineOPeratorPageEvent
    /// </summary>
    public class MachineOperatorPageEvent : CompositePresentationEvent<bool>
    {
    }
    /// <summary>
    ///     The Operator Process event.
    /// </summary>
    public class OperatorProcessEvent : CompositePresentationEvent<bool>
    {
    }
    /// <summary>
    ///     The Setup Task Operation event.
    /// </summary>
    public class SetupTaskOperationEvent : CompositePresentationEvent<bool>
    {
    }

    public class MapIslandUpdateEvent : CompositePresentationEvent<int>
    {
    }

    public class SetupToTaskOperationEvent : CompositePresentationEvent<bool>
    {
    }

    public class MapUpdateWithResultEvent : CompositePresentationEvent<bool>
    {
    }

    public class MachineTrackHandlerEvent : CompositePresentationEvent<Tuple<string, bool>>
    {
    }

    public class MapControlComboBoxEvent : CompositePresentationEvent<bool>
    {
    }

    public class MachinePLCGetDeviceValueEvent : CompositePresentationEvent<int>
    {
    }

    public class MachineSetupLoaderUnloaderEvent : CompositePresentationEvent<int>
    {
    }

    public class MachinePLCResetEvent : CompositePresentationEvent<int>
    {
    }
}