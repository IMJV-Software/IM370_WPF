// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsgemUpdateEvent.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Lot event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;
    using System;

    /// <summary>
    /// The  Secsgem Connect Status Event.
    /// </summary>
    public class SecsgemConnectStatusEvent : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    /// The SecsGem Enable Communication Status Event.
    /// </summary>
    public class SecsGemEnableCommStatusEvent : CompositePresentationEvent<Tuple<bool, bool>>
    {
    }

    /// <summary>
    /// SecsgemOnlineLocalRemoteStatusEvent, bOnlineLocal and bOnlineRemote
    /// </summary>
    public class SecsgemOnlineLocalRemoteStatusEvent : CompositePresentationEvent<Tuple<bool, bool>>
    {
    }
    /// <summary>
    ///     The secs gem wafer map uploaded event.
    /// </summary>
    public class SecsGemWaferMapAutoUploadedEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    ///     The secs gem wafer map manual uploaded event.
    /// </summary>
    public class SecsgemSendMapManualRequest : CompositePresentationEvent<bool>
    {
    }

    /// <summary>
    ///     The secs gem wafer map downloaded event.
    /// </summary>
    public class SecsGemWaferMapAutoDownloadedEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    /// SecsGemDataSetAutoDownloadedEvent
    /// </summary>
    public class SecsGemDataSetAutoUploadedEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    /// The SecsGem Wafer Upload Request Event
    /// </summary>
    public class SecsGemWaferUploadRequestEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    /// SecsGemDataSetUploadRequestEvent
    /// </summary>
    public class SecsGemDataSetUploadRequestEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    /// The SecsGem Wafer download Request Event
    /// </summary>
    public class SecsGemWaferDownloadRequestEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

    /// <summary>
    ///     The secs gem remote cmd received event.
    /// </summary>
    public class SecsGemRemoteCmdReceivedEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    ///     The secs gem Close APP event.
    /// </summary>
    public class SecsGemClosedAppEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    /// The SecsGem recipe add Request Event
    /// </summary>
    public class SecsGemRecipeRequestEvent : CompositePresentationEvent<Tuple<string, RecipeStatus>>
    {
    }

    /// <summary>
    ///     The secs gem event send event.
    /// </summary>
    public class SecsGemSendEvent : CompositePresentationEvent<uint>
    {
    }

    /// <summary>
    ///     The secs gem recipe deleted event.
    /// </summary>
    public class SecsGemVidEvent : CompositePresentationEvent<Tuple<int, int, string>>
    {
    }

    /// <summary>
    ///     The secs gem recipe deleted event.
    /// </summary>
    public class SecsGemRecipeDeletedEvent : CompositePresentationEvent<string>
    {
    }

    public class SecsGemAddUserRecipeEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    ///     The Secs Gem State Page Visible Event
    /// </summary>
    public class SecsGemStatePageVisibleEvent : CompositePresentationEvent<bool>
    {
    }

    public class SecsGemSendRemoteCommandAckEvent : CompositePresentationEvent<Tuple<string, int>>
    {
    }

}