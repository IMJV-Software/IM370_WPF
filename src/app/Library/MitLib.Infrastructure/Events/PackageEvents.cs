using Microsoft.Practices.Prism.Events;
using System;

namespace MitLib.Infrastructure.Events
{
    /// <summary>
    /// PackageDatabaseAddedEvent
    /// </summary>
    public class PackageDatabaseAddedEvent : CompositePresentationEvent<object> { }

    /// <summary>
    /// PackageDatabaseUpdatedEvent
    /// </summary>
    public class PackageDatabaseUpdatedEvent : CompositePresentationEvent<object> { }

    /// <summary>
    /// PackageDatabaseDeletedEvent
    /// </summary>
    public class PackageDatabaseDeletedEvent : CompositePresentationEvent<string> { }

    /// <summary>
    /// PackageLoadedEvent
    /// </summary>
    public class PackageLoadedEvent : CompositePresentationEvent<object> { }

    /// <summary>
    /// Update ULTWafermap for updated running package
    /// REMARK: temporarily leave for ULT update
    /// </summary>
    public class UpdateULTWaferMapWithRunningPackage : CompositePresentationEvent<object> { }

    public class PkgDataCreateDefaultMapEvent : CompositePresentationEvent<Tuple<short, string>>
    {
    }

    /// <summary>
    /// Send request for selected pacakge edit
    /// </summary>
    public class SelectedPackageEditRequestEvent : CompositePresentationEvent<object>
    {
    }

    public class PackageLoadFromRecipeRequestEvent : CompositePresentationEvent<string>
    { }
}