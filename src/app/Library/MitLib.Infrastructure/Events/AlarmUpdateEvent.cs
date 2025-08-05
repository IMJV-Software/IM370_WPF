// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AlarmUpdateEvent.cs" company="">
//
// </copyright>
// <summary>
//   The alarm update event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;

    using MitLib.Infrastructure.Data;

    /// <summary>
    /// The alarm update event.
    /// </summary>
    public class AlarmUpdateEvent : CompositePresentationEvent<AlarmInfo>
    {
    }

    public class MachineReceivedAlarmWarningEvent : CompositePresentationEvent<string>
    {
    }

    public class UpdateAlarmAtLotMessageDataEvent : CompositePresentationEvent<AlarmInfo>
    {
    }

    /// <summary>
    /// The alarm update event.
    /// </summary>
    public class AlarmDisplayEvent : CompositePresentationEvent<AlarmInfo>
    {
    }

    /// <summary>
    /// The alarm id is not inside data base event.
    /// </summary>
    public class AlarmIDMissingEvent : CompositePresentationEvent<int>
    {
    }
}