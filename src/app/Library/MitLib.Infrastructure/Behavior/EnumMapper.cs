// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnumMapper.cs" company="">
//
// </copyright>
// <summary>
//   The enum mapper.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using MitLib.Infrastructure.Attributes;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Windows.Media;

    /// <summary>
    /// The enum mapper.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public class EnumMapper<T> : IEnumMapper
    {
        #region Fields

        /// <summary>
        /// The mapped values.
        /// </summary>
        private readonly Dictionary<T, string> mappedValues;

        /// <summary>
        /// The reverse values.
        /// </summary>
        private readonly Dictionary<string, T> reverseValues;

        private readonly Dictionary<T, Brush> mappedBrushes;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumMapper{T}"/> class.
        /// </summary>
        public EnumMapper()
        {
            this.mappedValues = new Dictionary<T, string>();
            this.reverseValues = new Dictionary<string, T>();
            this.mappedBrushes = new Dictionary<T, Brush>();

            Type type = typeof(T);
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (FieldInfo field in fields)
            {
                var a = (EnumMapAttribute[])field.GetCustomAttributes(typeof(EnumMapAttribute), false);
                string stringValue = this.GetStringValue(a);
                var enumValue = (T)field.GetValue(null);
                if (stringValue != null)
                {
                    this.mappedValues.Add(enumValue, stringValue);
                    this.reverseValues.Add(stringValue, enumValue);
                }

                var brushAttribute = (BrushAttribute[])field.GetCustomAttributes(typeof(BrushAttribute), false);
                if (brushAttribute.Length > 0)
                {
                    mappedBrushes.Add(enumValue, brushAttribute[0].Brush);
                }
            }
        }

        #endregion Constructors and Destructors

        #region Public Methods and Operators

        /// <summary>
        /// The enum value.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public T EnumValue(string value)
        {
            if ((value != "") && (value != null))
            {
                if (this.HasEnumValue(value))
                {
                    return this.reverseValues[value];
                }
            }

            return default(T);
        }

        /// <summary>
        /// The has enum value.
        /// </summary>
        /// <param name="stringValue">
        /// The string value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool HasEnumValue(string stringValue)
        {
            return this.reverseValues.ContainsKey(stringValue);
        }

        /// <summary>
        /// The has string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool HasStringValue(T enumValue)
        {
            return this.mappedValues.ContainsKey(enumValue);
        }

        /// <summary>
        /// The has string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool HasStringValue(object enumValue)
        {
            var typedEnum = (T)enumValue;
            return this.HasStringValue(typedEnum);
        }

        /// <summary>
        /// The string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string StringValue(T enumValue)
        {
            if (this.HasStringValue(enumValue))
            {
                return this.mappedValues[enumValue];
            }

            return null;
        }

        /// <summary>
        /// The string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public string StringValue(object enumValue)
        {
            var typedEnum = (T)enumValue;
            if (this.HasStringValue(enumValue))
            {
                return this.mappedValues[typedEnum];
            }

            return null;
        }

        public Brush BrushValue(T enumValue)
        {
            return this.mappedBrushes[enumValue];
        }

        #endregion Public Methods and Operators

        #region Explicit Interface Methods

        /// <summary>
        /// The enum value.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        object IEnumMapper.EnumValue(string value)
        {
            if ((value != "") && (value != null))
            {
                if (this.HasEnumValue(value))
                {
                    return this.reverseValues[value];
                }
            }

            return default(T);
        }

        #endregion Explicit Interface Methods

        #region Methods

        /// <summary>
        /// The get string value.
        /// </summary>
        /// <param name="a">
        /// The a.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        private string GetStringValue(EnumMapAttribute[] a)
        {
            if (a == null || a.Length == 0)
            {
                return null;
            }

            return a[0].Value;
        }

        #endregion Methods
    }
}