using System;
using System.Text;

namespace MitLib.Utility.Data
{
    public static class StringArrayDataHelper
    {
        public static T[] Extract<T>(string strArr)
        {
            if (String.IsNullOrEmpty(strArr))
            {
                // empty array
                return new T[0]; 
            }

            string[] strDatas = strArr.Split(',');
            T[] arrays = Array.ConvertAll(strDatas, new Converter<string, T>(StrToT<T>));
            return arrays;
        }

        public static string Generate(Array array)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in array)
            {
                stringBuilder.Append(String.Format("{0},", item.ToString()));
            }
            string strfinal = stringBuilder.ToString().TrimEnd(new char[] { ',' });
            return strfinal;
        }

        private static T StrToT<T>(string inputstring)
        {
            return (T)Convert.ChangeType(inputstring, typeof(T));
        }
    }
}