using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MitLib.UserInterface.CustomComponents.UIObjectDataClasses
{
    public class TreeListData
    {
        //public DynamicGridData HeaderGrid { get; set; }
        //public DynamicGridData ContentLevel0Grid { get; set; }
        //public DynamicGridData ContentLevel1Grid { get; set; }
        //public DynamicGridData ContentLevel2Grid { get; set; }
    }

    public class DynamicGridData
    {
        public event PropertyChangedEventHandler CollectionChanged;

        public DynamicGridData(int subGridCount)
        {
            subDynamicGrids = new DynamicGridData[subGridCount];
        }

        public DynamicGridData(DynamicGridData parent, int subGridCount)
        {
            ParentData = parent;
            subDynamicGrids = new DynamicGridData[subGridCount];
        }

        private ObservableCollection<object> m_ItemSource;

        public DynamicGridData ParentData { get; set; }
        public bool IsEmpty { get; set; }
        public bool IsExpand { get; set; }
        public List<int> Columns { get; set; }
        public List<string> ContentTypes { get; set; }
        public List<string> SharedSizeGroups { get; set; }

        public ObservableCollection<object> ItemSource
        {
            get
            { return m_ItemSource; }
            set
            {
                m_ItemSource = value;
                m_ItemSource.CollectionChanged += M_ItemSource_CollectionChanged;
            }
        }

        public List<double> Widths { get; set; }
        public Dictionary<int, Dictionary<string, object>> EventHandlers { get; set; }

        private void M_ItemSource_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            NotifyPropertyChanged();
        }

        public DynamicGridData[] subDynamicGrids { get; set; }

        private void NotifyPropertyChanged(string propertyName = "")
        {
            if (CollectionChanged != null)
            {
                CollectionChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}