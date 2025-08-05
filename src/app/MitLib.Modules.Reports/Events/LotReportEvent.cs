// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LotEvent.cs" company="MIT">
//
// </copyright>
// <summary>
//   The Lot event.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Reports.Events
{
    using Microsoft.Practices.Prism.Events;
    using System;
    using MitLib.Infrastructure.Data;
    using System.Collections.Generic;

    /// <summary>
    /// The  Lot Report View event.
    /// </summary>
    public class LotMessageViewEvent : CompositePresentationEvent<List<LotInfoDto>>
    {
    }
    public class LotReportViewEvent : CompositePresentationEvent<string>
    {
    }
}