using Microsoft.Practices.Prism.Events;

namespace MitLib.Infrastructure.Events
{
    /// <summary>
    /// Navigate to Datalog module, pass subView uri to indicate which view to display
    /// REMARKS: use this event to navigate in stead of IRegionManager.RequestNavigate, to update package data.
    /// </summary>
    public class NavigateToDatalogViewEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// DatalogNavigatedEvent event.
    /// </summary>
    public class HomeNavigatedEvent : CompositePresentationEvent<bool>
    {
    }

    public class NavigatedAwayFromRecipesEvent : CompositePresentationEvent<bool>
    {
    }
}