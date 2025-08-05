using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.Data;
using System.IO;
using MitLib.Infrastructure.PackageDatas;

namespace MitLib.Infrastructure.Models
{
    public class DataReportCsv : DataReport
    {
        StreamWriter fp;

        public DataReportCsv()
        {
            _fileExt = "csv";
        }

        public override void OpenFile(eType type)
        {
            fp = new StreamWriter(_outputFilename);
        }

        public override void PrintAllInfoData(object inputObj, IList<MotorPositionDto> motorPosList)
        {
            fp.WriteLine("Recipe All Info Report");
            fp.WriteLine();

            PrintDeviceInfoData(inputObj);

            fp.WriteLine();
            fp.WriteLine();

            PrintMotorPositionData(motorPosList);

        }

        public override void PrintDeviceInfoData(object inputObj)
        {
            string strText = "";

            string curDate = DateTime.Now.ToString("yyyy-MMM-dd HH:mm:ss");
            //Header
            strText = String.Format("Device Info Report,,Print On,{0}", curDate);

            fp.WriteLine(strText);
            fp.WriteLine();
            fp.WriteLine(" ,Items,,Value");

            fp.WriteLine();
            int i = 1;

            var pkgObj = inputObj as PackageData;
            PackageInfo pkgInfoObj = pkgObj.PackageInfo;
            // get all the properties
            var props = pkgInfoObj.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var prop in props)
            {
                // get column attribute
                var colAtt = (ColumnAttribute)Attribute.GetCustomAttribute(prop, typeof(ColumnAttribute));

                if (colAtt != null)
                {
                    strText = String.Format("{0},{1},{2}", i, colAtt.Name, prop.GetValue(pkgInfoObj, null));
                    i++;
                    fp.WriteLine(strText);
                }
            }
        }

        public override void PrintMotorPositionData(IList<Data.MotorPositionDto> motorPosList)
        {
            string strText = "";

            string curdate = DateTime.Now.ToString("yyyy-MMM-dd HH:mm:ss");
            //Header
            strText = String.Format("Motor Position Report,,Print On,{0}", curdate);

            fp.WriteLine(strText);
            fp.WriteLine();
            fp.WriteLine(",Position Name,Calculated Value, Offset Value, Actual Value");

            fp.WriteLine();
            int i = 1;
            foreach (MotorPositionDto cdata in motorPosList)
            {
                strText = String.Format("{0},{1},{2},{3},{4}.", i, cdata.PositionName, cdata.CalculatedValue, cdata.OffsetValue, cdata.ActualValue);
                i++;
                fp.WriteLine(strText);
            }
        }

        public override void CloseFile()
        {
            fp.Close();
        }
    }
}
