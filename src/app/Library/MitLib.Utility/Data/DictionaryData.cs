using System;
using System.Collections.Generic;
using System.Linq;

namespace MitLib.Utility.Data
{
    public static class DictionaryData
    {
        /// <summary>
        /// Get Key From Dictionary
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetKeyFromDictionary(Dictionary<string, string> dictionary, string value)
        {
            foreach (var oDictEntry in dictionary)
            {
                if (oDictEntry.Value == value)
                {
                    // var datapair = dictionary.FirstOrDefault(x => x.Value == value);
                    // string str = datapair.Key;
                    return (string)oDictEntry.Key;
                }
            }
            return "";
        }

        /// <summary>
        /// Get Value From Dictionary
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static object GetValueFromDictionary(Dictionary<string, string> dictionary, string key)
        {
            return dictionary.FirstOrDefault(x => x.Key == key).Value;
        }

        /// <summary>
        /// Get Index From Dictionary Key
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static int GetIndexFromDictionaryKey(Dictionary<string, string> dictionary, string key)
        {
            for (int index = 0; index < dictionary.Count; index++)
            {
                if (dictionary.Skip(index).First().Key == key)
                    return index;
            }

            return -1;
        }

        /// <summary>
        /// Get Index From Dictionary Value
        /// </summary>
        /// <param name="dictionary"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int GetIndexFromDictionaryValue(Dictionary<string, string> dictionary, string value)
        {
            for (int index = 0; index < dictionary.Count; index++)
            {
                if (Convert.ToInt32(dictionary.Skip(index).First().Value) == Convert.ToInt32(value))
                    return index;
            }

            return -1;
        }
    }
}