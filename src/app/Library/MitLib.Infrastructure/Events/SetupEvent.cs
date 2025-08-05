namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using System.Collections.Generic;

    public class SelectedLampChangeEvent : CompositePresentationEvent<LightConfigDto> { }

    public class LampConfigUpdateEvent : CompositePresentationEvent<IList<LightConfigDto>> { }

    /// <summary>
    /// For running PackageInfoDto data display in Setup Module
    /// REMARKS:Only publish in SetupNavigationViewModel to update all PackagePage with running PackageInfoDto.
    /// REMARKS:All views display packageInfoDto in Setup Module need to subscribe this event to update PackageInfoDto
    /// </summary>
    public class SetupLoadedPackageDisplayEvent : CompositePresentationEvent<object> { }

    public class SetupSystemSaveRequestEvent : CompositePresentationEvent<bool> { }

    /// <summary>
    /// ULTRejectCodeDataUpdateEvent
    /// </summary>
    public class ULTRejectCodeDataUpdateEvent : CompositePresentationEvent<string> { }

    public class SetupRequestEncoderEvent : CompositePresentationEvent<object> { }

    public class SetupLoaderUnloaderSequenceLockedEvent : CompositePresentationEvent<bool> { }
}