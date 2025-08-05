using System;
using System.Text.RegularExpressions;

namespace MitLib.Infrastructure.Data
{
    public class MyPoint
    {
        public MyPoint()
        {
            x = 0;
            y = 0;
            PointName = "";
        }

        public MyPoint(string pointname, double _x, double _y)
        {
            x = _x;
            y = _y;
            PointName = pointname;
        }

        public MyPoint(string pointname, string xydata)
        {
            string[] data = xydata.Split(',');
            if (data.Length >= 2)
            {
                double number;
                if (Double.TryParse(data[0], out number))
                {
                    x = number;
                }
                else
                {
                    x = 0;
                }

                //Console.WriteLine("PreRegEX data[1]= \"{0}\"", data[1]);
                data[1] = Regex.Replace(data[1], "[^0-9-.eE+].+", "");
                //Console.WriteLine("Remove 'Non Digits' RegEX data[1]= \"{0}\"", data[1]);
                if (Double.TryParse(data[1], out number))
                {
                    y = number;
                }
                else
                {
                    y = 0;
                }

                //Console.WriteLine("x= {0} ,y = {1}",x, y);
            }
            else
            {
                x = 0;
                y = 0;
            }
            PointName = pointname;
        }

        public double x { get; set; }
        public double y { get; set; }
        public string PointName { get; set; }
    };
}