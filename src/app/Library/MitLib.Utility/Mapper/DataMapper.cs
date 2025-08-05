using System;
using System.Reflection;

namespace MitLib.Utility.Mapper
{
    public static class DataMapper<T, U>
    {
        public static void MapValues(object TObj, object UObj)
        {
            Type typeT = typeof(T);
            Type typeU = typeof(U);

            var Tproperties = typeT.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var Uproperties = typeU.GetProperties(BindingFlags.Instance | BindingFlags.Public);

            foreach (var Tproperty in Tproperties)
            {
                object TpropertyVal = Tproperty.GetValue(TObj, null);
                int entIndex = Array.FindIndex(Uproperties, x => x.Name == Tproperty.Name);
                if (entIndex >= 0)
                {
                    var Uproperty = Uproperties[entIndex];
                    Uproperty.SetValue(UObj, TpropertyVal, null);
                }
            }
        }
    }
}