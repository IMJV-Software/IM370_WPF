namespace MitLib.InfrastructureModules.Events
{
    using System;
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.SharedMem.Data;

    /// <summary>
    /// The MMF Lot SPC update event.
    /// </summary>
    public class MMFLotSPCStatusEvent : CompositePresentationEvent<LotSPCStatus>
    {
    }

    public class MMFWaferInfoStatusEvent : CompositePresentationEvent<Tuple<WaferInfoStatus, WaferInfoStatus, WaferInfoStatus>>
    {
    }
}