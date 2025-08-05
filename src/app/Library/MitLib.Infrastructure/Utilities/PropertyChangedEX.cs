using System.ComponentModel;

namespace MitLib.Infrastructure.Utilities
{
    public class PropertyChangedEventArgsEx<T> : PropertyChangedEventArgs
    {
        public virtual T OldValue { get; private set; }
        public virtual T NewValue { get; private set; }

        public PropertyChangedEventArgsEx(string propertyName, T oldValue, T newValue)
        : base(propertyName)
        {
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

    public interface INotifyPropertyChangedEx<T>
    {
        event PropertyChangedEventHandlerEx<T> PropertyChangedEx;
    }

    public delegate void PropertyChangedEventHandlerEx<T>(object sender, PropertyChangedEventArgsEx<T> e);
}