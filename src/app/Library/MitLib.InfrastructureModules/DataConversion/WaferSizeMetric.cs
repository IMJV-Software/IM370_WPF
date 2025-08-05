using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MitLib.InfrastructureModules.DataConversion
{
    struct stValue 
    { 
        public double min; 
        public double max; 
        public double nom;
    }

    public class WaferSizeMetric
    {
        private Dictionary<string, stValue> _dictSizeMetric = new Dictionary<string, stValue> 
        { 
            { "4 inch", new stValue { nom = 101.6, min = 98.6, max = 104.6 } },
            { "5 inch", new stValue { nom = 127.0, min = 124, max = 130 } },
            { "6 inch", new stValue { nom = 152.4, min = 149.4, max = 155.4 } },
            { "6.5 inch", new stValue { nom = 165.1, min = 162.1, max = 168.1 } },
            { "8 inch", new stValue { nom = 203.2, min = 200.2, max = 206.2 } },
            { "12 inch", new stValue { nom = 304.8, min = 301.8, max = 307.8 } },
            { "13 inch", new stValue { nom = 330.0, min = 327, max = 333 } },
            
        };


        public List<string> GetWaferList()
        {
            List<string> waferList = new List<string>();

            foreach (var item in _dictSizeMetric)
            {
                waferList.Add(item.Key);
            }

            return waferList;
        }

        public double GetMetric(string waferSize)
        {
            stValue stData;

            if (_dictSizeMetric.TryGetValue(waferSize, out stData))
            {
                return stData.nom;
            }

            return _dictSizeMetric["8 inch"].nom;
        }

        public string GetSize(double dMetric)
        {
            foreach (var item in _dictSizeMetric)
            {
                if (dMetric >= item.Value.min && dMetric <= item.Value.max)
                {
                    return item.Key;
                }
            }
            //
            return "8 inch";
        }
    }
}

