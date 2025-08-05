// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ViewModelBase.cs" company="">
// </copyright>
// <summary>
//   This should be the base class for all view models.
//   Every class with bounded properties should derive from this class,
//   because here is the implementation of the "INotifyPropertyChanged"-Interface located.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#define CODE_ANALYSIS

namespace MitLib.Infrastructure.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq.Expressions;

    /// <summary>
    ///     This should be the base class for all view models.
    ///     Every class with bounded properties should derive from this class,
    ///     because here is the implementation of the "INotifyPropertyChanged"-Interface located.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        ///     The _property value storage.
        /// </summary>
        private readonly Dictionary<string, object> propertyValueStorage;

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        ///     Initializes a new instance of the <see cref="ViewModelBase" /> class.
        /// </summary>
        protected ViewModelBase()
        {
            this.propertyValueStorage = new Dictionary<string, object>();
        }

        #endregion Constructors and Destructors

        #region Public Events

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion Public Events

        #region Methods

        /// <summary>
        ///     Get the value of the property
        /// </summary>
        /// <typeparam name="T">
        ///     The property type
        /// </typeparam>
        /// <param name="property">
        ///     The property as a lambda expression
        /// </param>
        /// <returns>
        ///     The value of the given property (or the default value)
        /// </returns>
        protected T GetValue<T>(Expression<Func<T>> property)
        {
            var lambdaExpression = property as LambdaExpression;

            if (lambdaExpression == null)
            {
                throw new ArgumentException(@"Lambda expression return value can't be null", "property");
            }

            string propertyName = GetPropertyName(lambdaExpression);
            return this.GetValue<T>(propertyName);
        }

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        protected void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     Set the value of the property and raise the [PropertyChanged] event
        ///     (only if the saved value and the new value are not equal)
        /// </summary>
        /// <typeparam name="T">
        ///     The property type
        /// </typeparam>
        /// <param name="property">
        ///     The property as a lambda expression
        /// </param>
        /// <param name="value">
        ///     The new value of the property
        /// </param>
        /// <returns>The new value set result.</returns>
        [SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1126:PrefixCallsCorrectly",
            Justification = "Required as Equals can handle null refs.")]
        protected bool SetValue<T>(Expression<Func<T>> property, T value, bool compareBeforeTrigger = true)
        {
            var lambdaExpression = property as LambdaExpression;

            if (lambdaExpression == null)
            {
                throw new ArgumentException(@"Lambda expression return value can't be null", "property");
            }

            string propertyName = GetPropertyName(lambdaExpression);
            var storedValue = this.GetValue<T>(propertyName);

            if (compareBeforeTrigger)
            {
                if (typeof(T) == typeof(Uri) && storedValue != null)
                {
                    if (Equals(storedValue.ToString(), value.ToString()))
                        return false;
                }
                else
                {
                    if (Equals(storedValue, value))
                        return false;
                }
            }
            this.propertyValueStorage[propertyName] = value;
            this.OnPropertyChanged(propertyName);

            return true;
        }

        /// <summary>
        ///     Extract the property name from a lambda expression
        /// </summary>
        /// <param name="lambdaExpression">
        ///     The lambda expression with the property
        /// </param>
        /// <returns>
        ///     The extracted property name
        /// </returns>
        private static string GetPropertyName(LambdaExpression lambdaExpression)
        {
            MemberExpression memberExpression;

            if (lambdaExpression.Body is UnaryExpression)
            {
                var unaryExpression = lambdaExpression.Body as UnaryExpression;
                memberExpression = unaryExpression.Operand as MemberExpression;
            }
            else
            {
                memberExpression = lambdaExpression.Body as MemberExpression;
            }

            return memberExpression == null ? null : memberExpression.Member.Name;
        }

        /// <summary>
        ///     Try to get the value from the internal dictionary of the given property name
        /// </summary>
        /// <typeparam name="T">
        ///     The property type
        /// </typeparam>
        /// <param name="propertyName">
        ///     The name of the property
        /// </param>
        /// <returns>
        ///     Retrieve the value from the internal dictionary
        /// </returns>
        private T GetValue<T>(string propertyName)
        {
            object value;
            if (this.propertyValueStorage.TryGetValue(propertyName, out value))
            {
                return (T)value;
            }

            return default(T);
        }

        #endregion Methods
    }
}