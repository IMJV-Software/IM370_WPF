using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections;
using System.Reflection;

namespace MitLib.Infrastructure.Initialization
{
    public static class ViewInitialization
    {
        public static void Initialize(Type RegionNameType, Type ViewNameType, IRegionManager regionManager, IServiceLocator serviceLocator)
        {
            IRegionManager _regionManager = regionManager;
            IServiceLocator _serviceLocator = serviceLocator;
           
            Type t_DatalogRegionName = RegionNameType;
            var regionFields = t_DatalogRegionName.GetFields(BindingFlags.Static | BindingFlags.Public);

            Type t_moduleViewNames = ViewNameType;
            foreach (var regionName in regionFields)
            {
                var sregionName = regionName.GetValue(null).ToString();
                var viewNameFields = t_moduleViewNames.GetFields(BindingFlags.Static | BindingFlags.Public);
                var dict = Array.Find(viewNameFields, x => x.Name == sregionName).GetValue(null) as IDictionary;
                foreach (DictionaryEntry keyValue in dict)
                {
                    var fullviewName = keyValue.Value.ToString();
                    var assemblyname = fullviewName.Substring(0, fullviewName.Substring(0, fullviewName.LastIndexOf('.')).LastIndexOf('.'));
                    Assembly asmb = TryLoadAssembly(assemblyname);
                    Type viewType = asmb.GetType(fullviewName);
                    var view = _serviceLocator.GetInstance(viewType);
                    _regionManager.Regions[sregionName].Add(view, keyValue.Key.ToString());
                }
            }
        }

        private static Assembly TryLoadAssembly(string assemblyname)
        {
            Assembly asmb = null;
            string asmbname = assemblyname;
            do
            {
                try
                {
                    asmb = Assembly.Load(asmbname);
                }
                catch (Exception)
                {
                    asmb = null;
                    asmbname = asmbname.Substring(0, asmbname.LastIndexOf('.'));
                }
            } while (asmb == null);

            return asmb;
        }
    }
}