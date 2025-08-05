// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EnumDisplayer.cs" company="">
//
// </copyright>
// <summary>
//   The enum displayer. This was found here <see href="http://www.ageektrapped.com/blog/the-missing-net-7-displaying-enums-in-wpf/"/>
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Behavior
{
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Globalization;
    using System.Reflection;
    using System.Resources;
    using System.Windows.Data;
    using System.Windows.Markup;

    /// <summary>
    /// The enum displayer.
    /// </summary>
    [ContentProperty("OverriddenDisplayEntries")]
    public class EnumDisplayer : IValueConverter
    {
        #region Fields

        /// <summary>
        /// The display values.
        /// </summary>
        private IDictionary displayValues;

        /// <summary>
        /// The overridden display entries.
        /// </summary>
        private List<EnumDisplayEntry> overriddenDisplayEntries;

        /// <summary>
        /// The reverse values.
        /// </summary>
        private IDictionary reverseValues;

        /// <summary>
        /// The type.
        /// </summary>
        private Type type;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumDisplayer"/> class.
        /// </summary>
        public EnumDisplayer()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumDisplayer"/> class.
        /// </summary>
        /// <param name="type">
        /// The type of the enum.
        /// </param>
        public EnumDisplayer(Type type)
        {
            this.Type = type;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets the display names. These names are used by the ComboBox to show instead of
        /// the enum values.
        /// </summary>
        public ReadOnlyCollection<string> DisplayNames
        {
            get
            {
                return new List<string>((IEnumerable<string>)this.displayValues.Values).AsReadOnly();
            }
        }

        /// <summary>
        /// Gets the overridden display entries.
        /// </summary>
        public IList<EnumDisplayEntry> OverriddenDisplayEntries
        {
            get
            {
                return this.overriddenDisplayEntries ?? (this.overriddenDisplayEntries = new List<EnumDisplayEntry>());
            }
        }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// </exception>
        public Type Type
        {
            get
            {
                return this.type;
            }

            set
            {
                if (!value.IsEnum)
                {
                    throw new ArgumentException(@"parameter is not an Enumerated type", "value");
                }

                this.type = value;
                var displayValuesType = typeof(Dictionary<,>).GetGenericTypeDefinition()
                    .MakeGenericType(this.type, typeof(string));
                this.displayValues = (IDictionary)Activator.CreateInstance(displayValuesType);

                this.reverseValues =
                    (IDictionary)
                    Activator.CreateInstance(
                        typeof(Dictionary<,>).GetGenericTypeDefinition().MakeGenericType(typeof(string), this.type));

                var fields = this.type.GetFields(BindingFlags.Public | BindingFlags.Static);
                foreach (var field in fields)
                {
                    var a = (DisplayStringAttribute[])field.GetCustomAttributes(typeof(DisplayStringAttribute), false);

                    var displayString = this.GetDisplayStringValue(a);
                    var enumValue = field.GetValue(null);

                    if (displayString == null)
                    {
                        displayString = this.GetBackupDisplayStringValue(enumValue);
                    }

                    if (displayString != null)
                    {
                        this.displayValues.Add(enumValue, displayString);
                        this.reverseValues.Add(displayString, enumValue);
                    }
                }
            }
        }

        #endregion Public Properties

        #region Explicit Interface Methods

        /// <summary>
        /// The convert.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="targetType">
        /// The target type.
        /// </param>
        /// <param name="parameter">
        /// The parameter.
        /// </param>
        /// <param name="culture">
        /// The culture.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (this.displayValues.Contains(value))
            {
                return this.displayValues[value];
            }

            return value;
        }

        /// <summary>
        /// The convert back.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="targetType">
        /// The target type.
        /// </param>
        /// <param name="parameter">
        /// The parameter.
        /// </param>
        /// <param name="culture">
        /// The culture.
        /// </param>
        /// <returns>
        /// The <see cref="object"/>.
        /// </returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return this.reverseValues[value];
        }

        #endregion Explicit Interface Methods

        #region Methods

        /// <summary>
        /// The get backup display string value.
        /// </summary>
        /// <param name="enumValue">
        /// The enum value.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        private string GetBackupDisplayStringValue(object enumValue)
        {
            if (this.overriddenDisplayEntries != null && this.overriddenDisplayEntries.Count > 0)
            {
                EnumDisplayEntry foundEntry = this.overriddenDisplayEntries.Find(
                    delegate (EnumDisplayEntry entry)
                    {
                        object e = Enum.Parse(this.type, entry.EnumValue);
                        return enumValue.Equals(e);
                    });
                if (foundEntry != null)
                {
                    if (foundEntry.ExcludeFromDisplay)
                    {
                        return null;
                    }

                    return foundEntry.DisplayString;
                }
            }

            return Enum.GetName(this.type, enumValue);
        }

        /// <summary>
        /// The get display string value.
        /// </summary>
        /// <param name="a">
        /// The a.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        private string GetDisplayStringValue(DisplayStringAttribute[] a)
        {
            if (a == null || a.Length == 0)
            {
                return null;
            }

            DisplayStringAttribute dsa = a[0];
            if (!string.IsNullOrEmpty(dsa.ResourceKey))
            {
                Assembly assembly = this.type.Assembly;
                string baseName = assembly.GetName().Name + ".Properties.Resources";
                try
                {
                    var rm = new ResourceManager(assembly.GetName().Name + ".Properties.Resources", assembly);
                    return rm.GetString(dsa.ResourceKey);
                }
                catch (Exception e)
                {
                    this.Log().ErrorFormat("Unable to find {0} from in resource {1}", dsa.ResourceKey, baseName, e);
                }

                return null;
            }

            return dsa.Value;
        }

        #endregion Methods
    }

    /// <summary>
    /// The enum display entry.
    /// </summary>
    public class EnumDisplayEntry
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the display string.
        /// </summary>
        public string DisplayString { get; set; }

        /// <summary>
        /// Gets or sets the enum value.
        /// </summary>
        public string EnumValue { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether exclude from display.
        /// </summary>
        public bool ExcludeFromDisplay { get; set; }

        #endregion Public Properties
    }
}