using Microsoft.Practices.Prism.Events;

namespace MitLib.Infrastructure.Events
{
    public class PrintToFileEvents : CompositePresentationEvent<bool>
    {
    }

    public class IsViewStatisticChangedEvents : CompositePresentationEvent<bool>
    {
    }
}