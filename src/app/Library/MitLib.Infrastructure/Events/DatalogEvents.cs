using Microsoft.Practices.Prism.Events;

namespace MitLib.Infrastructure.Events
{
    /// <summary>
    /// For running PackageInfoDto data display in Datalog Module.
    /// REMARKS:Only publish in DatalogNavigationViewModel to update all PackagePage with running PackageInfoDto.
    /// REMARKS:All views display packageInfoDto in Datalog Module need to subscribe this event to update PackageInfoDto
    /// </summary>
    public class DataLogLoadedPackageDisplayEvent : CompositePresentationEvent<object>
    {
    }

    public class DataLogSampleReelStatusEvent : CompositePresentationEvent<bool>
    {
    }

    public class PurgeReelEvent : CompositePresentationEvent<bool>
    {
    }
}