namespace MitLib.Modules.Maintenance.Events
{
    using Microsoft.Practices.Prism.Events;
    using MitLib.Infrastructure.Data;

    /// <summary>
    ///     The maintenance module select event.
    /// </summary>
    public class MaintenanceModuleSelectEvent : CompositePresentationEvent<ModuleDto>
    {
    }

    /// <summary>
    ///     The maintenance motor job event.
    /// </summary>
    public class MaintenanceMotorJobEvent : CompositePresentationEvent<string>
    {
    }

    /// <summary>
    ///     The Maintenance Motor View Double Click Eventevent.
    /// </summary>
    public class MaintenanceMotorViewDoubleClickEvent : CompositePresentationEvent<string>
    {
    }

    public class MaintenancePageActiveEvent : CompositePresentationEvent<bool> { }
}