// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GraphViewModel.cs" company="">
//
// </copyright>
// <summary>
//   The Graph View Model.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Modules.Graph.ViewModels
{
    using MitLib.Infrastructure.Data;
    using MitLib.Modules.Graph.Data;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.Composition;
    using System.Linq;

    [Export]
    public class GraphViewModel : ViewModelBase
    {
        #region Constructors and Destructors

        [ImportingConstructor]
        public GraphViewModel()
        {
            UpdatePoint();
        }

        #endregion Constructors and Destructors

        #region public Properties

        public string HeaderInfo
        {
            get
            {
                return "MIT Graph";
            }
        }

        public ObservableCollection<MyDataPoint> MyDataList
        {
            get
            {
                return this.GetValue(() => this.MyDataList);
            }

            set
            {
                this.SetValue(() => this.MyDataList, value);
            }
        }

        public ObservableCollection<MyDataPoint> MyDataList1
        {
            get
            {
                return this.GetValue(() => this.MyDataList1);
            }

            set
            {
                this.SetValue(() => this.MyDataList1, value);
            }
        }

        #endregion public Properties

        #region public methods and function

        public void UpdatePoint()
        {
            this.MyDataList = new ObservableCollection<MyDataPoint>
                            {
                                new MyDataPoint { x = 1, y = 10 },
                                new MyDataPoint { x = 2, y = 36 },
                                new MyDataPoint { x = 3, y = 24 },
                                new MyDataPoint { x = 4, y = 4 },
                                new MyDataPoint { x = 5, y = 12 },
                                new MyDataPoint { x = 6, y = 10 },
                                new MyDataPoint { x = 7, y = 4 }
                            };

            this.MyDataList1 = new ObservableCollection<MyDataPoint>
                            {
                                new MyDataPoint { x = 1, y = 20 },
                                new MyDataPoint { x = 2, y = 46 },
                                new MyDataPoint { x = 3, y = 34 },
                                new MyDataPoint { x = 4, y = 5 },
                                new MyDataPoint { x = 5, y = 22 },
                                new MyDataPoint { x = 6, y = 20 },
                                new MyDataPoint { x = 7, y = 5 }
                            };
        }

        #endregion public methods and function
    }
}