using Microsoft.Practices.Prism.Events;

namespace MitLib.Infrastructure.Events
{
    /// <summary>
    /// ApplicationCloseEvent
    /// </summary>
    public class ApplicationCloseEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// ApplicationClosingEvent
    /// </summary>
    public class ApplicationClosingEvent : CompositePresentationEvent<bool>
    {
    }
}