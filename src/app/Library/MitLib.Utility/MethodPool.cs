using System;
using System.Collections; //07Nov18 Advanced Mappping Algo Changes, Reset all set button when advancedmapping is disable
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MitLib.Utility
{
    public static class MethodPool
    {
        public static bool ExecuteAsnychronouslyWithTimeLimit(TimeSpan timeSpan, Action codeBlock)
        {
            try
            {
                Task task = Task.Factory.StartNew(() => codeBlock());
                task.Wait(timeSpan);
                return task.IsCompleted;
            }
            catch (AggregateException ae)
            {
                throw ae.InnerExceptions[0];
            }
        }

        public static bool ExecuteSynchronouslyWithTimeLimit(TimeSpan timeSpan, Action codeBlock)
        {
            try
            {
                Task t = new Task(() => codeBlock());
                t.Wait(timeSpan);
                t.RunSynchronously();

                return t.IsCompleted;
            }
            catch (AggregateException ae)
            {
                throw ae.InnerExceptions[0];
            }
        }

        /// <summary>
        /// return min or max value if the passed-in value exceeds the range.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_value"></param>
        /// <param name="_min"></param>
        /// <param name="_max"></param>
        /// <returns></returns>
        public static T CapValue<T>(T _value, T _min, T _max)
        {
            int result = Comparer<T>.Default.Compare(_value, _min);
            if (result < 0)//_value < _min
                return _min;

            result = Comparer<T>.Default.Compare(_max, _value);
            if (result < 0)//_value > _max
                return _max;

            return _value;
        }

        #region DateTime string conversion

        /// <summary>
        /// Convert datetime string to an specific format
        /// </summary>
        /// <param name="dateTime">string contain date & time info with specified format. i.e. <param name="inputFormat"/></param>
        /// <param name="inputFormat">format of input datatime string</param>
        /// <param name="outputFormat">format to convert to </param>
        /// <returns></returns>
        public static string GetDateTimeInDifferentFormat(string dateTime, string inputFormat, string outputFormat = "")
        {
            DateTime dt;
            if (dateTime == String.Empty)
                return default(DateTime).ToString(outputFormat);
            if (inputFormat == String.Empty)
            {
                dt = Convert.ToDateTime(dateTime);
            }
            else
            {
                dt = DateTime.ParseExact(dateTime, inputFormat, CultureInfo.InvariantCulture);
            }

            return dt.ToString(outputFormat);
        }

        /// <summary>
        /// Convert input string to DataTime with culture-independent CultureInfo
        /// </summary>
        /// <param name="startTimeDMYHMS">Input datetime infomation</param>
        /// <param name="inputFormat">Input datetime format</param>
        /// <returns></returns>
        public static DateTime GetDateTimeFromSpecFormat(string startTimeDMYHMS, string inputFormat)
        {
            DateTime dt;
            if (!DateTime.TryParseExact(startTimeDMYHMS, inputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                // use system default
                dt = Convert.ToDateTime(startTimeDMYHMS);
            }
            return dt;
        }

        #endregion DateTime string conversion

        public static bool IsWithinTol<T>(T value, T tolMin, T tolMax)
        {
            int result = Comparer<T>.Default.Compare(value, tolMin);
            if (result < 0) // value < tolMin
                return false;

            result = Comparer<T>.Default.Compare(tolMax, value);
            if (result < 0) // value > tolMax
                return false;

            return true;
        }

        /// <summary>
        /// swap two varible content
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        public static void Swap<T>(ref T lhs, ref T rhs)
        {
            T temp = lhs;
            lhs = rhs;
            rhs = temp;
        }

        public static bool PublicInstancePropertiesEqual<T>(T self, T to, params string[] ignore) where T : class
        {
            if (self != null && to != null)
            {
                Type type = typeof(T);
                List<string> ignoreList = new List<string>(ignore);
                foreach (System.Reflection.PropertyInfo pi in type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
                {
                    if (!ignoreList.Contains(pi.Name))
                    {
                        Type memberType = pi.PropertyType;
                        bool IsValue = memberType.IsValueType;

                        object selfValue = type.GetProperty(pi.Name).GetValue(self, null);
                        object toValue = type.GetProperty(pi.Name).GetValue(to, null);

                        if (IsValue)
                        {
                            if (selfValue != toValue && (selfValue == null || !selfValue.Equals(toValue)))
                            {
                                return false;
                            }
                        }
                        else
                        {
                            //Use If Else to Add Manually
                            if (memberType == typeof(System.Windows.Media.SolidColorBrush))
                            {
                                System.Reflection.PropertyInfo[] selfobjpi = memberType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                                object selfValueMemberValue = memberType.GetProperty("Color").GetValue(selfValue, null);
                                object toValueMemberValue = memberType.GetProperty("Color").GetValue(toValue, null);

                                if (selfValueMemberValue != toValueMemberValue && (selfValueMemberValue == null || !selfValueMemberValue.Equals(toValueMemberValue)))
                                    return false;
                            }
                        }
                    }
                }
                return true;
            }
            return self == to;
        }

        public static T[] SetArray<T>(T[] inputArray, T value, params int[] indexArray) //07Nov18 Added New Function for Datalog Map View Drawing
        {
            T[] tempArray = new T[inputArray.Length];
            inputArray.CopyTo(tempArray, 0);
            foreach (int index in indexArray)
            {
                tempArray[index] = value;
            }

            return tempArray;
        }

        public static int ConvertASCIItoDecNum(char InputASCII)
        {
            return Convert.ToInt32(InputASCII) - 48;
        }

        public static short ConvertDecNumToASCII(int InputInt)
        {
            return (short)(InputInt + 48);
        }

        public static T Dictionary2ValuesToggle<T>(T enum1, T enum2, T inputEnum) //07Nov18 Advanced Mappping Algo Changes, Reset all set button when advancedmapping is disable
        {
            IDictionary ModeMap = new Dictionary<T, T>
            {
                {enum1, enum2},
                {enum2, enum1}
            };

            return (T)ModeMap[inputEnum];
        }

        public static List<int> AllIndexesOf(string str, string value)
        {
            if (String.IsNullOrEmpty(value))
                throw new ArgumentException("the string to find may not be empty", "value");
            List<int> indexes = new List<int>();
            for (int index = 0; ; index += value.Length)
            {
                index = str.IndexOf(value, index);
                if (index == -1)
                    return indexes;
                indexes.Add(index);
            }
        }

        public static int FindIndexOfValueChangedInArray<T>(T[] inputArray, T firstValue, T secondValue) //14Nov18 Prevent Advance Mapping Sending BinCode Update for Null Bin Code (Wafer Side)
        {
            int firstValueFirstOccurIndex = Array.FindIndex(inputArray, x => x.Equals(firstValue));
            int secondValueFirstOccurIndex = Array.FindIndex(inputArray, x => x.Equals(secondValue));
            bool isFirstValueOccurFirst = firstValueFirstOccurIndex < secondValueFirstOccurIndex ? true : false;
            int loopStartIndex = isFirstValueOccurFirst ? firstValueFirstOccurIndex : secondValueFirstOccurIndex;
            for (int i = loopStartIndex; i < inputArray.Length - 1; i = Array.FindIndex(inputArray, i + 1, x => x.Equals(isFirstValueOccurFirst ? firstValue : secondValue)))
            {
                if (inputArray[i + 1].Equals(isFirstValueOccurFirst ? secondValue : firstValue))
                {
                    return i;
                }
            }
            return -1;
        }

        public static T GetPropertyValue<T>(string propname, object obj)
        {
            Type inputType = obj.GetType();
            var recipeNameProp = inputType.GetProperty(propname);
            return (T)recipeNameProp.GetValue(obj, null);
        }

        public static T GetFieldValue<T>(string fieldname, object obj)
        {
            Type inputType = obj.GetType();
            var recipeNameField = inputType.GetField(fieldname, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return (T)recipeNameField.GetValue(obj);
        }

        public static PropertyInfo GetPropertyInfo<TSource, TProperty>(
            TSource source,
            Expression<Func<TSource, TProperty>> propertyLambda)
        {
            Type type = typeof(TSource);

            MemberExpression member = propertyLambda.Body as MemberExpression;
            if (member == null)
                throw new ArgumentException(string.Format(
                    "Expression '{0}' refers to a method, not a property.",
                    propertyLambda.ToString()));

            PropertyInfo propInfo = member.Member as PropertyInfo;
            if (propInfo == null)
                throw new ArgumentException(string.Format(
                    "Expression '{0}' refers to a field, not a property.",
                    propertyLambda.ToString()));

            if (type != propInfo.ReflectedType &&
                !type.IsSubclassOf(propInfo.ReflectedType))
                throw new ArgumentException(string.Format(
                    "Expression '{0}' refers to a property that is not from type {1}.",
                    propertyLambda.ToString(),
                    type));

            return propInfo;
        }

        public static void SwitchParameterValue<T>(object par1, object par2)
        {
            object temp = (T)par1;
            par1 = (T)par2;
            par2 = temp;
        }

        public static int ColorToInt(Color color)
        {
            return BitConverter.ToInt32(new byte[] { color.B, color.G, color.R, color.A }, 0);
        }

        public static Color IntToColor(int colorValue)
        {
            var bytes = BitConverter.GetBytes(colorValue);
            return Color.FromArgb(bytes[3], bytes[2], bytes[1], bytes[0]);
        }

        public static T GetVisualChild<T>(DependencyObject parent, string name) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v, name);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }

        public static bool IsSimple(Type type)
        {
            var typeInfo = type;
            if (typeInfo.IsGenericType && typeInfo.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                // nullable type, check if the nested type is simple.
                return IsSimple(typeInfo.GetGenericArguments()[0]);
            }
            return typeInfo.IsPrimitive
              || typeInfo.IsEnum
              || type.Equals(typeof(string))
              || type.Equals(typeof(decimal));
        }
    }
}