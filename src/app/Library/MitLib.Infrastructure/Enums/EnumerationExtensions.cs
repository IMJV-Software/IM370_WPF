using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace MitLib.Infrastructure.Enums
{
    // extension method
    public static class EnumerationExtensions
    {
        public static string ToDescription(this Enum enumeration)
        {
            var attribute = GetText<DescriptionAttribute>(enumeration);

            if (attribute == null)
            {
                // no attribute defined. use enum name string
                return enumeration.ToString();
            }

            return attribute.Description;
        }

        public static T GetText<T>(Enum enumeration) where T : Attribute
        {
            var type = enumeration.GetType();

            var memberInfo = type.GetMember(enumeration.ToString());

            if (!memberInfo.Any())
            {
                return null;
                //throw new ArgumentException("No public members for the argument '" + enumeration + "}'.");
            }

            var attributes = memberInfo[0].GetCustomAttributes(typeof(T), false);

            if (attributes == null || attributes.Length != 1)
            {
                return null;
                //throw new ArgumentException("Can't find an attribute matching '(typeof(T).Name}' for the argument '" + enumeration + "'");
            }

            return attributes.Single() as T;
        }
    }
}
