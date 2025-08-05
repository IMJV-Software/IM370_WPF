namespace MitLib.Infrastructure.Events
{
    using Microsoft.Practices.Prism.Events;
    using System.Collections.Generic;

    public class BacksideInspectionGraphEvent : CompositePresentationEvent<string> { }

    public class BottomInspectionGraphEvent : CompositePresentationEvent<string> { }

    public class FiveSInspectionGraphEvent : CompositePresentationEvent<string> { }

    public class IntapeInspectionGraphEvent : CompositePresentationEvent<string> { }

    public class AlignerInspectionGraphEvent : CompositePresentationEvent<string> { }

    public class PnpTurretCycleTimeGraphEvent : CompositePresentationEvent<string> { }

    public class PnpPickCycleTimeGraphEvent : CompositePresentationEvent<string> { }

    public class PerformanceChartEvent : CompositePresentationEvent<List<string>> { }

    public class ExitPerformanceChartPageEvent : CompositePresentationEvent<string> { }
}