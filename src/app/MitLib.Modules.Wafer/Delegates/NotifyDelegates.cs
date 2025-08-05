using MitLib.Modules.Wafer.Data;
using System.Collections.Generic;

namespace MitLib.Modules.Wafer.Delegates
{
    public delegate void BinsChangedEventHandler();

    public delegate void BinCountersChangedEventHandler(SortedList<short, int> binCounters);

    public delegate void MapFileInfoChangedEventHandler(List<MapInfoItem> mapInfoItems);
}