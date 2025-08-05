// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AutoDeleteEvent.cs" company="">
//
// </copyright>
// <summary>
//   The AutoDeleteEvent.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;

    /// <summary>
    /// AutoCleanupLotDataDoneEvent
    /// </summary>
    public class AutoCleanupLotDataDoneEvent : CompositePresentationEvent<string>
    {
    }
}