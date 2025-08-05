using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MitLib.Utility.IniFiles;
using MitLib.Infrastructure.IniFile;

namespace MitLib.InfrastructureModules.DataConversion
{
    public class TableRingDiameter
    {
        private string _sectionName;
        // init dictionary with default setting
        private Dictionary<string, double> _dictRingDiameter = new Dictionary<string, double> 
        { 
            { "6 inch", 154.0},
            { "6.5 inch", 209.0},  // tentatively use same as 8 inch
            { "8 inch", 209.0},
            { "12 inch", 309.0},
            { "13 inch", 328.0},
        };

        private IniFile configIni = new IniFile(IniConstData.CONFIG_INI);

        /// <summary>
        /// 
        /// </summary>
        public TableRingDiameter(string sectionName = IniConstData.WAFER_TABLE_SECTION_NAME)
        {
            _sectionName = sectionName;
            InitParameters();
        }

        /// <summary>
        /// [Wafer Table]
        /// Max Table Ring Safety Diameter 12 inch = ???.??
        /// </summary>
        private void InitParameters()
        {
            string keyName;
            foreach (string key in _dictRingDiameter.Keys.ToList())
            {
                keyName = String.Format("Max Table Ring Safety Diameter For {0}", key);
                _dictRingDiameter[key] = configIni.GetDouble(_sectionName, keyName, _dictRingDiameter[key], true);
            }
        }

        /// <summary>
        /// Get table ring diameter
        /// </summary>
        /// <returns></returns>
        public double GetDiameter(double waferDiameterMM)
        {
            WaferSizeMetric wafer = new WaferSizeMetric();

            string waferType = wafer.GetSize(waferDiameterMM);

            return _dictRingDiameter[waferType];
        }
    }
}
