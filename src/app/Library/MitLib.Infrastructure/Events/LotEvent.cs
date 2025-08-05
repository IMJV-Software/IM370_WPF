namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using System;

    /// <summary>
    /// The  End Lot completed event.
    /// </summary>
    public class EndLotCompletedEvent : CompositePresentationEvent<bool>
    {
    }
   
    /// <summary>
    /// The Lot start event.
    /// </summary>
    public class LotStartedEvent : CompositePresentationEvent<LotInfo>
    {
    }

    /// <summary>
    /// Call Lot start event.
    /// </summary>
    public class LotStartEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// The  End Lot event.
    /// </summary>
    public class EndLotEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The  End Lot event.
    /// </summary>
    public class LotEndDataUpdateEvent : CompositePresentationEvent<LotInfoDto>
    {
    }

    /// <summary>
    /// The  End Lot event.
    /// </summary>
    public class LotEndDataUpdateDoneEvent : CompositePresentationEvent<string>
    {
    }

    public class SingleStripEndCompletedEvent : CompositePresentationEvent<bool>
    {
    }

    public class SingleStripEndDataUpdateEvent : CompositePresentationEvent<LotInfoDto>
    {
    }

    public class JobLotChangeRecipeEvent : CompositePresentationEvent<string>
    {
    }

    public class CommProtocolReplyDoneEvent : CompositePresentationEvent<Tuple<int, string>>
    {
    }

    public class FailStartLotEndLotEvent : CompositePresentationEvent<string>
    {
    }
}