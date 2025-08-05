using MitLib.UserInterface.CustomComponents.UIObjectDataClasses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;

namespace MitLib.UserInterface.CustomGroupedComponents.Wafer.UIObjectDataClasses
{
    public class ULTRejectCodesTableData
    {
        public ULTRejectCodesTableData(int appCount, int rejectCodeCount)
        {
            // Parent View
            TreeListData = new DynamicGridData(appCount)
            {
                Columns = new List<int>()
                {
                    0,1,2,3,4,5,-1,6,7
                },
                Widths = new List<double>()
                {
                    -1,-1,-1,-1,-1,-1,-1,100,-1
                },
                ContentTypes = new List<string>()
                {
                    "TextBlock","TextBlock","TextBlock","TextBlock","TextBlock","TreeViewItem","", "TextBlock", "TextBlock"
                },
                SharedSizeGroups = new List<string>()
                {
                    "Color","PCNo","AppNo", "AppName","RejectCode", "Toggle", "Toggle", "Count","Show"
                },
                ItemSource = new ObservableCollection<object>()
                {
                    "Color","PCNo","AppNo", "App/Reject Code Name","RejectCode", "", "", "Count","Show"
                },
            };
            //

            // Child View
            for (int i = 0; i < appCount; i++)
            {
                TreeListData.subDynamicGrids[i] = new DynamicGridData(TreeListData, rejectCodeCount)
                {
                    Columns = new List<int>()
                {
                    0,1,2,3,4,-1,-1,6,7
                },
                    Widths = new List<double>()
                {
                    -1,-1,-1,-1,-1,-1,-1,100,-1
                },
                    ContentTypes = new List<string>()
                {
                    "Rectangle","TextBlock","TextBlock","TextBlock","TextBlock","","","TextBlock", "CheckBox"
                },
                    SharedSizeGroups = new List<string>()
                {
                    "Color", "PCNo", "AppNo", "AppName", "RejectCode","Toggle", "Toggle","Count", "Show"
                },
                    EventHandlers = new Dictionary<int, Dictionary<string, object>>()
                    {
                        { 0, new Dictionary<string, object>() },
                        { 1, new Dictionary<string, object>() },
                        { 2, new Dictionary<string, object>() },
                        { 3, new Dictionary<string, object>() },
                        { 4, new Dictionary<string, object>() },
                        { 5, new Dictionary<string, object>() },
                        { 6, new Dictionary<string, object>() },
                        { 7, new Dictionary<string, object>() },
                        { 8, new Dictionary<string, object>() },
                    },
                };

                TreeListData.subDynamicGrids[i].CollectionChanged += ULTRejectCodesTableData_PropertyChanged;

                for (int j = 0; j < rejectCodeCount; j++)
                {
                    TreeListData.subDynamicGrids[i].subDynamicGrids[j] = new DynamicGridData(TreeListData.subDynamicGrids[i], 0)
                    {
                        Columns = new List<int>()
                {
                    0,1,2,3,4,-1,-1,6,7
                },
                        Widths = new List<double>()
                {
                    -1,-1,-1,-1,-1,-1,-1,100,-1
                },
                        ContentTypes = new List<string>()
                {
                    "Rectangle","TextBlock","TextBlock","TextBlock","TextBlock","","","TextBlock", "CheckBox"
                },
                        SharedSizeGroups = new List<string>()
                {
                    "Color","PCNo","AppNo","AppName","RejectCode", null, "Toggle","Count","Show"
                },
                        EventHandlers = new Dictionary<int, Dictionary<string, object>>()
                    {
                        { 0, new Dictionary<string, object>() },
                        { 1, new Dictionary<string, object>() },
                        { 2, new Dictionary<string, object>() },
                        { 3, new Dictionary<string, object>() },
                        { 4, new Dictionary<string, object>() },
                        { 5, new Dictionary<string, object>() },
                        { 6, new Dictionary<string, object>() },
                        { 7, new Dictionary<string, object>() },
                        { 8, new Dictionary<string, object>() },
                    },
                    };

                    TreeListData.subDynamicGrids[i].subDynamicGrids[j].CollectionChanged += ULTRejectCodesTableData_PropertyChanged;
                }
            }
            //
        }

        private void ULTRejectCodesTableData_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            var newValue = sender as DynamicGridData;
            if (newValue.ParentData.ParentData == null) // Child View
            {
                var index = (short)(Array.FindIndex(TreeListData.subDynamicGrids, (x => ((short)x.ItemSource[1] == (short)newValue.ItemSource[1]
                                                                                            && (short)x.ItemSource[2] == (short)newValue.ItemSource[2]))));
                var eventArg = new DynamicGridDataChangedEventArgs()
                {
                    ParentKey = -1,
                    ChildPCNo = (short)TreeListData.subDynamicGrids[index].ItemSource[1],
                    ChildAppNo = (short)TreeListData.subDynamicGrids[index].ItemSource[2],
                    Color = ((SolidColorBrush)newValue.ItemSource[0]).Color,
                    Show = (bool)newValue.ItemSource[8],
                    ParentShow = false
                };

                if (PropertyChanged != null)
                    PropertyChanged.Invoke(this, eventArg);
            }
            else    // Parent View
            {
                var parentIndex = (short)(Array.FindIndex(TreeListData.subDynamicGrids, (x => ((short)x.ItemSource[1] == (short)newValue.ParentData.ItemSource[1]
                                                                                                && (short)x.ItemSource[2] == (short)newValue.ItemSource[2]))));
                var eventArg = new DynamicGridDataChangedEventArgs()
                {
                    ParentKey = (short)TreeListData.subDynamicGrids[parentIndex].ItemSource[1],
                    Color = ((SolidColorBrush)newValue.ItemSource[0]).Color,
                    Show = (bool)newValue.ItemSource[8]
                };

                eventArg.ParentShow = (bool)TreeListData.subDynamicGrids[parentIndex].ItemSource[8];
                var childIndex = (short)(Array.FindIndex(TreeListData.subDynamicGrids[parentIndex].subDynamicGrids, (x => ((short)x.ItemSource[1] == (short)newValue.ItemSource[1]
                                                                                                                            && (short)x.ItemSource[2] == (short)newValue.ItemSource[2]))));
                eventArg.ChildPCNo = (short)(TreeListData.subDynamicGrids[parentIndex].subDynamicGrids[childIndex].ItemSource[1]);
                eventArg.ChildAppNo = (short)(TreeListData.subDynamicGrids[parentIndex].subDynamicGrids[childIndex].ItemSource[2]);

                if (PropertyChanged != null)
                    SubPropertyChanged.Invoke(this, eventArg);
            }
        }

        public event DynamicGridDataChangedEventHandler PropertyChanged;

        public event DynamicGridDataChangedEventHandler SubPropertyChanged;

        public DynamicGridData TreeListData { get; set; }

        //public DynamicGridData Level0Grid { get; set; }
        //public DynamicGridData Level1Grid { get; set; }
    }

    public class DynamicGridDataChangedEventArgs : EventArgs
    {
        public short ParentKey { get; set; }
        public short ChildPCNo { get; set; }
        public short ChildAppNo { get; set; }
        public short ChildRejCode { get; set; }
        public Color Color { get; set; }
        public bool Show { get; set; }
        public bool ParentShow { get; set; }
    }

    public delegate void DynamicGridDataChangedEventHandler(object sender, DynamicGridDataChangedEventArgs e);
}