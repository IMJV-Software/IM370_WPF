using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Infrastructure.Data;

namespace MitLib.Infrastructure.Models
{
    abstract public class DataReport
    {
        private string packageName;

        public string PackageName
        {
            get { return packageName; }
            set { packageName = value; }
        }
        
        protected string _fileExt = "txt";

        protected string _outputFilename = "";

        public enum eType
        {
            eAllInfo,
            eDeviceInfo,
            eMotorPosition,
        }

        public string PrintDeviceInfo(string filename, object inputObj)
        {
            _outputFilename = String.Format("{0}.{1}", filename, _fileExt);

            OpenFile(eType.eDeviceInfo);

            PrintDeviceInfoData(inputObj);

            CloseFile();

            return _outputFilename;
        }

        public string PrintMotorPosition(string filename, IList<MotorPositionDto> motorPosList)
        {
            _outputFilename = String.Format("{0}.{1}", filename, _fileExt);

            OpenFile(eType.eMotorPosition);

            PrintMotorPositionData(motorPosList);

            CloseFile();

            return _outputFilename;
        }

        public string PrintAllInfo(string filename, object inputObj, IList<MotorPositionDto> motorPosList)
        {
            _outputFilename = String.Format("{0}.{1}", filename, _fileExt);
            OpenFile(eType.eAllInfo);

            PrintAllInfoData(inputObj, motorPosList);

            CloseFile();

            return _outputFilename;
        }

        abstract public void OpenFile(eType type);

        abstract public void PrintAllInfoData(object inputObj, IList<MotorPositionDto> motorPosList);
        abstract public void PrintDeviceInfoData(object inputObj);
        abstract public void PrintMotorPositionData(IList<MotorPositionDto> motorPosList);
//        abstract public void PrintAllRecipeInfoData(object inputObj);
        abstract public void CloseFile();

    }
}
