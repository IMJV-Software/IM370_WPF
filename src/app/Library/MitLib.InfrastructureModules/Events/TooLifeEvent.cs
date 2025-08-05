// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ToolLifeEvent.cs" company="">
//
// </copyright>
// <summary>
//   The ToolLifeEvent.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.InfrastructureModules.Events
{
    using Microsoft.Practices.Prism.Events;

    /// <summary>
    /// The UserToolLifeFailLimiEvent
    /// </summary>
    public class UserToolLifeFailLimiEvent : CompositePresentationEvent<int>
    {
    }

    /// <summary>
    /// The UserTLFailWarningLimitEvent
    /// </summary>
    public class UserTLFailWarningLimitEvent : CompositePresentationEvent<int>
    {
    }
}