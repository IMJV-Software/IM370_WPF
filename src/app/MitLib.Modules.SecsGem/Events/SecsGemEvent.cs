// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SecsGemEvent.cs" company="">
//
// </copyright>
// <summary>
//   The secs gem control state event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MitLib.Modules.SecsGem.Events
{
    using Microsoft.Practices.Prism.Events;
    using System;
    using MitLib.Modules.SecsGem.Data;
    using MitLib.Modules.SecsGem.Models;

    /// <summary>
    ///     The secs gem control state event.
    /// </summary>
    public class SecsGemControlStateEvent : CompositePresentationEvent<SGControlStateEnum>
    {
    }

    /// <summary>
    ///     The secs gem link state event.
    /// </summary>
    public class SecsGemLinkStateEvent : CompositePresentationEvent<SGLinkStateEnum>
    {
    }

    /// <summary>
    ///     The secs gem spool state event.
    /// </summary>
    public class SecsGemSpoolStateEvent : CompositePresentationEvent<SGSpoolStateEnum>
    {
    }

    /// <summary>
    ///     The secs gem e 10 state event.
    /// </summary>
    public class SecsGemE10StateEvent : CompositePresentationEvent<SGE10StateEnum>
    {
    }

    /// <summary>
    ///     The secs gem connected event.
    /// </summary>
    public class SecsGemConnectedEvent : CompositePresentationEvent<SGHandlerLinkStateEnum>
    {
    }

    /// <summary>
    ///     The secs gem recipe added event.
    /// </summary>
    public class SecsGemRecipeAddedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem recipe all deleted event.
    /// </summary>
    public class SecsGemRecipeAllDeletedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem recipe uploaded event.
    /// </summary>
    public class SecsGemRecipeUploadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem recipe downloaded event.
    /// </summary>
    public class SecsGemRecipeDownloadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem recipe edited event.
    /// </summary>
    public class SecsGemRecipeEditedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem recipe list event.
    /// </summary>
    public class SecsGemRecipeListEvent : CompositePresentationEvent<SecsGemRecipeList>
    {
    }

    /// <summary>
    ///     The secs gem wafer map uploaded event.
    /// </summary>
    public class SecsGemWaferMapUploadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem wafer map downloaded event.
    /// </summary>
    public class SecsGemWaferMapDownloadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem strip map downloaded event.
    /// </summary>
    public class SecsGemStripMapDownloadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem dataset downloaded event.
    /// </summary>
    public class SecsGemDataSetDownloadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem dataset Uploaded event.
    /// </summary>
    public class SecsGemDataSetUploadedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem ecid changed event.
    /// </summary>
    public class SecsGemECIDChangedEvent : CompositePresentationEvent<SecsGemReplyMessage>
    {
    }

    /// <summary>
    ///     The secs gem mode changed event.
    /// </summary>
    public class SecsGemModeChangedEvent : CompositePresentationEvent<SGMainModeEnum>
    {
    }

    public class RMSUploadEvent : CompositePresentationEvent<object>
    {
    }

    public class RMSDownloadEvent : CompositePresentationEvent<object>
    {
    }

    public class RMSStartLotEvent : CompositePresentationEvent<object>
    {
    }

    public class SecsgemAlarmEvent : CompositePresentationEvent<Tuple<string, string>>
    {
    }

    public class RMSEndLotEvent : CompositePresentationEvent<object>
    {
    }

    public class SecsgemBarcodeIDEvent : CompositePresentationEvent<object>
    {
    }

    public class RMSErrorEvent : CompositePresentationEvent<int>
    {
    }

    public class SecsgemParameterChangeEvent : CompositePresentationEvent<Tuple<string, string, object, object>>
    {
    }
}