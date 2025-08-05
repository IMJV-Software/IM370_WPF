using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using MitLib.Utility.SerializeData;
using MitLib.Infrastructure.Data;
using System.Xml;
using MitLib.Infrastructure.PackageDatas;

namespace MitLib.Infrastructure.Models
{
    public class DataReportXml : DataReport
    {
        XDocument _docXml;
        XmlTextWriter _textWriter;
        eType _type;

        public DataReportXml()
        {
            _fileExt = "xml";
        }

        public override void OpenFile(eType type)
        {
            _type = type;

            if (type == eType.eMotorPosition)
            {
                _docXml = new XDocument();
            }
            else if (type == eType.eDeviceInfo
                    || type == eType.eAllInfo)
            {
                // Create a new file   
                _textWriter = new XmlTextWriter(_outputFilename, null);
                // Opens the document  
                _textWriter.WriteStartDocument();
            }
        }

        public override void PrintAllInfoData(object inputObj, IList<MotorPositionDto> motorPosList)
        {
            // Write comments  
            _textWriter.WriteComment("Recipe All Info Report");
            _textWriter.WriteComment(_outputFilename);
            _textWriter.WriteStartElement("RecipeAllInfoReport");

            FormatDeviceInfoData(inputObj);
            FormatMotorPositionData(motorPosList);

            _textWriter.WriteEndElement();
        }

        public override void PrintDeviceInfoData(object inputObj)
        {
            if (_textWriter == null)
                return;

            // Write comments  
            _textWriter.WriteComment("Device Info Report");
            _textWriter.WriteComment(_outputFilename);
            ///
            FormatDeviceInfoData(inputObj);

        }

        public override void PrintMotorPositionData(IList<MotorPositionDto> motorPosList)
        {
            SerializeDataClass.SerializeParams(_docXml, new List<MotorPositionDto>(motorPosList));
        }

        public override void CloseFile()
        {
            if (_docXml != null)
            {
                _docXml.Save(_outputFilename);
            }
            else if (_textWriter != null)
            {
                // Ends the document.  
                _textWriter.WriteEndDocument();
                // close writer  
                _textWriter.Close();
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="motorPosList"></param>
        private void FormatDeviceInfoData(object inputObj)
        {

            string curDate = DateTime.Now.ToString("yyyy-MMM-dd HH:mm:ss");

            // Write first element  
            _textWriter.WriteStartElement("DeviceInfoReport");
            _textWriter.WriteStartAttribute("PackageName");
            _textWriter.WriteString(PackageName);
            _textWriter.WriteStartAttribute("Date");
            _textWriter.WriteString(curDate);
            _textWriter.WriteStartElement("DeviceInfo");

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
                    // Write next element  
                    string str = colAtt.Name.Replace(" ", String.Empty);
                    _textWriter.WriteStartElement(str);
                    _textWriter.WriteString((prop.GetValue(pkgInfoObj, null)).ToString());
                    _textWriter.WriteEndElement();
                }
            }

            _textWriter.WriteEndElement();
            _textWriter.WriteEndElement();
        }

        /// <summary>
        /// Write motor position data xml
        /// </summary>
        /// <param name="textWriter"></param>
        /// <param name="motorPosList"></param>
        private void FormatMotorPositionData(IList<MotorPositionDto> motorPosList)
        {
            string curDate = DateTime.Now.ToString("yyyy-MMM-dd HH:mm:ss");
            // Write first element  
            _textWriter.WriteStartElement("PositionReport");
            _textWriter.WriteStartAttribute("PackageName");
            _textWriter.WriteString(PackageName);
            _textWriter.WriteStartAttribute("Date");
            _textWriter.WriteString(curDate);
            foreach (MotorPositionDto cdata in motorPosList)
            {
                // Write next element  
                _textWriter.WriteStartElement("Position");
                _textWriter.WriteStartElement("Name");
                _textWriter.WriteString(cdata.PositionName);
                _textWriter.WriteEndElement();
                _textWriter.WriteStartElement("Calculated");
                _textWriter.WriteString(cdata.CalculatedValue.ToString());
                _textWriter.WriteEndElement();
                _textWriter.WriteStartElement("Offset");
                _textWriter.WriteString(cdata.OffsetValue.ToString());
                _textWriter.WriteEndElement();
                _textWriter.WriteStartElement("Actual");
                _textWriter.WriteString(cdata.ActualValue.ToString());
                _textWriter.WriteEndElement();
                _textWriter.WriteEndElement();
            }
            _textWriter.WriteEndElement();
        }
    }
}
