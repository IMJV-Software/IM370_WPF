using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace MitLib.Components.MiTControl
{
    public class MiTFormattedTextBox : TextBox
    {
        public static readonly DependencyProperty DataProperty = DependencyProperty.Register("Datatest", typeof(DataWithRange), typeof(MiTFormattedTextBox), new FrameworkPropertyMetadata(OnDataChanged) { BindsTwoWayByDefault = true });

        public DataWithRange Datatest
        {
            get { return (DataWithRange)GetValue(DataProperty); }
            set { SetValue(DataProperty, value); }
        }

        //TODO: TRY THIS FUN: Register(string name, Type propertyType, Type ownerType, PropertyMetadata typeMetadata, ValidateValueCallback validateValueCallback);
        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            MiTFormattedTextBox txtbox = d as MiTFormattedTextBox;

            DataWithRange newValue = (DataWithRange)e.NewValue;
            DataWithRange oldValue = (DataWithRange)e.OldValue;

            Binding bindingWithValidation = BindingWithValidation((DataWithRange)e.NewValue, txtbox);

            BindingOperations.SetBinding(txtbox, TextProperty, bindingWithValidation);
        }

        private static Binding BindingWithValidation(DataWithRange valueWithRange, object source)
        {
            Binding validBinding = new Binding();

            //validBinding.StringFormat = "F3";
            validBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            validBinding.NotifyOnValidationError = true;
            validBinding.Converter = new TxtValueConverter();
            validBinding.Source = source;
            validBinding.Path = new PropertyPath(DataProperty);
            validBinding.ValidationRules.Add(new ValueValidation(valueWithRange.MinValue, valueWithRange.MaxValue));

            return validBinding;
        }
    }

    public class DataWithRange : INotifyPropertyChanged
    {
        private double dataValue;
        private double minValue;
        private double maxValue;

        /// <summary>
        /// Initialize an instance of <see cref="DataWithRange"/> class with minimum and maximum value set to 0.
        /// </summary>
        public DataWithRange()
        {
            dataValue = 0;
            minValue = 0;
            maxValue = 0;
        }

        public DataWithRange(double value, double min, double max)
        {
            if (min > max)
                throw new ArgumentException("the minimum value cannot be larger than mamximum value.", "minmax");

            DataValue = value;
            MinValue = min;
            MaxValue = max;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public double DataValue
        {
            get { return dataValue; }
            set
            {
                dataValue = value;
                OnPropertyChanged("DataValue");
            }
        }

        public double MinValue
        {
            get { return minValue; }
            set
            {
                minValue = value;
                OnPropertyChanged("MinValue");
            }
        }

        public double MaxValue
        {
            get { return maxValue; }
            set
            {
                maxValue = value;
                OnPropertyChanged("MaxValue");
            }
        }

        public void Reset()
        {
            DataValue = 0;
            MinValue = 0;
            MaxValue = 0;
        }
    }

    [ValueConversion(typeof(DataWithRange), typeof(string))]
    public class TxtValueConverter : IValueConverter
    {
        #region Public Methods and Operators

        private DataWithRange orgValue;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                orgValue = (DataWithRange)value;

                DataWithRange valueCombo = (DataWithRange)value;
                string result = valueCombo.DataValue.ToString("0.0000");

                //this.Log().Debug("MELODY- format result " + result);

                return result;
            }
            //try
            //{
            //    orgValue = (DataWithRange)value;

            //    DataWithRange valueCombo = (DataWithRange)value;

            //    return valueCombo.DataValue;
            //}
            catch (ResourceReferenceKeyNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (orgValue != null)
            {
                double keyinValue;
                Double.TryParse((string)value, out keyinValue);
                double result = Math.Truncate(keyinValue * 10000) / 10000;

                orgValue.DataValue = result;

                //this.Log().Debug("MELODY- truncate result " + result.ToString());
            }
            //if (orgValue != null)
            //{
            //    double keyinValue;
            //    Double.TryParse((string)value, out keyinValue);

            //    orgValue.DataValue = keyinValue;
            //}
            return orgValue;
        }

        #endregion Public Methods and Operators
    }

    public class ValidationParameters : DependencyObject
    {
        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(double), typeof(ValidationParameters));
        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register("MinValue", typeof(double), typeof(ValidationParameters));

        public double MaxValue
        {
            get { return (double)GetValue(MaxValueProperty); }
            set { SetValue(MaxValueProperty, value); }
        }

        public double MinValue
        {
            get { return (double)GetValue(MinValueProperty); }
            set { SetValue(MinValueProperty, value); }
        }
    }

    /*  public class ValueValidation : ValidationRule
      {
          ValidationParameters valPar = new ValidationParameters();
          public ValidationParameters MinMaxRange
          {
              get { return valPar; }
              set { valPar = value; }
          }

          public ValueValidation(double min, double max)
          {
              valPar.MinValue = min;
              valPar.MaxValue = max;
          }

          public override ValidationResult Validate(object value, CultureInfo cultureInfo)
          {
              double number = 0;
              try
              {
                  string strVal = value as string;

                  if (strVal.Contains("-") && double.Parse(strVal) == 0)
                      strVal = "-";

                  if (strVal.Length > 0)
                      number = double.Parse(strVal);
              }
              catch (Exception e)
              {
                  return new ValidationResult(false, "Only digital value is valid input.");
              }
              if (MinMaxRange.MinValue != MinMaxRange.MaxValue)
              {
                  if((number < MinMaxRange.MinValue) || (number > MinMaxRange.MaxValue))
                      return new ValidationResult(false, "Please enter a value within the range: " + MinMaxRange.MinValue + " - " + MinMaxRange.MaxValue + ".");
              }

                  return new ValidationResult(true, null);
          }
      }*/
}