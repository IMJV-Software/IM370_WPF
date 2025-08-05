using System;

namespace MitLib.Modules.Graph.Data
{
    /// <summary>
    /// My Data Point:int ,double
    /// </summary>
    ///
    public class MyDataPoint
    {
        public int x { get; set; }
        public double y { get; set; }
    }

    /// <summary>
    /// My Data Point:int ,int
    /// </summary>
    public class MyDataPoint1
    {
        public int x { get; set; }
        public int y { get; set; }
    }

    /// <summary>
    /// My Data Point:double ,double
    /// </summary>
    public class MyDataPoint2
    {
        public double x { get; set; }
        public double y { get; set; }
    }

    /// <summary>
    /// My Data Point:double ,string
    /// </summary>
    public class MyDataPoint3
    {
        public double x { get; set; }
        public string y { get; set; }
    }

    /// <summary>
    /// My Data Point:int ,string
    /// </summary>
    public class MyDataPoint4
    {
        public int x { get; set; }
        public string y { get; set; }
    }

    public class ChartData
    {
        private DateTime _Name;
        private double _Value;

        public DateTime Name
        {
            get
            {
                return _Name;
            }
            set
            {
                _Name = value;
            }
        }

        public double Value
        {
            get
            {
                return _Value;
            }
            set
            {
                _Value = value;
            }
        }
    }
}