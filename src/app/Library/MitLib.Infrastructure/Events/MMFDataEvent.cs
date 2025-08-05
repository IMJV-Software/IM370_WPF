// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MMFDataUpdateEvent.cs" company="">
//
// </copyright>
// <summary>
//   The MMF input status received event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using System.Collections.Generic;
    using MitLib.Infrastructure.SharedMem.Data;

    /// <summary>
    /// The MMF data update event.
    /// </summary>
    public class MMFInputStatusEvent : CompositePresentationEvent<List<InputStatus>>
    {
    }

    /// <summary>
    /// The MMF Output Status update event.
    /// </summary>
    public class MMFOutputStatusEvent : CompositePresentationEvent<List<OutputStatus>>
    {
    }

    /// <summary>
    /// The MMF Motor Status update event.
    /// </summary>
    public class MMFMotorStatusEvent : CompositePresentationEvent<List<MotorStatus>>
    {
    }

    public class MMFMotionControllerdataStatusEvent : CompositePresentationEvent<MotionControllerdataStatus>
    {
    }
}