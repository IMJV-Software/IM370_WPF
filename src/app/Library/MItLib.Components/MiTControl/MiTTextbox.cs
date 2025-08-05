using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace MitLib.Components.MiTControl
{
    public class LimitedDecimalTxtBox : DecimalTextBox
    {
        public static readonly DependencyProperty DataComboProperty = DependencyProperty.Register("DataCombo", typeof(DecimalWithRange), typeof(LimitedDecimalTxtBox), new FrameworkPropertyMetadata(OnDataChanged) { BindsTwoWayByDefault = true });

        public DecimalWithRange DataCombo
        {
            get { return (DecimalWithRange)GetValue(DataComboProperty); }
            set { SetValue(DataComboProperty, value); }
        }

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            LimitedDecimalTxtBox txtbox = d as LimitedDecimalTxtBox;
            txtbox.CheckNSetBinding(e.OldValue, e.NewValue);
        }

        private void CheckNSetBinding(object oldValue, object newValue)
        {
            BindingExpressionBase binding = BindingOperations.GetBindingExpressionBase(this, TextProperty);
            if (binding == null || IsValidationParmeterChanged(oldValue, newValue) || IsDataInvalid/*!(bool)GetValue(IsDataValidProperty)*/)
            {
                DecimalWithRange newdata = (DecimalWithRange)newValue;
                BindingOperations.SetBinding(this, TextProperty, LimitedBindingWithValidation(this, DataComboProperty, new LimitedDecimalConverter(), newdata.MinValue, newdata.MaxValue));
            }
        }

        //TODO TEST
        private bool IsValidationParmeterChanged(object oldValue, object newValue)
        {
            if (oldValue == null || newValue == null)
                return false;

            DecimalWithRange newData = (DecimalWithRange)newValue;
            DecimalWithRange oldData = (DecimalWithRange)oldValue;

            return (double.Equals(newData.MinValue, oldData.MinValue) || double.Equals(newData.MaxValue, oldData.MaxValue));
        }
    }

    /// <summary>
    /// decimal textbox with limited 3 decimal digits
    /// </summary>
    public class DecimalTextBox : MiTTextBox
    {
        /// <summary>
        /// TextBox Constructor
        /// </summary>
        public DecimalTextBox()
        {
            PreviewTextInput += new TextCompositionEventHandler(DecimalTextBox_PreviewTextInput);
            PreviewKeyDown += new KeyEventHandler(DecimalTextBox_PreviewKeyDown);
            TextChanged += new TextChangedEventHandler(DecimalTextBox_TextChanged);
        }

        /// <summary>
        /// Convert the text box value into {0.000#} format
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="textVal"></param>
        /// <returns></returns>
        public string ConvertToFormat(string curTxt)
        {
            var value = curTxt.ToString(CultureInfo.InvariantCulture).Split('.');

            if (!curTxt.ToString().Contains(".") || (value[0].ToString() == ""))
                return curTxt.ToString();

            else
            {
                int lastIndex = 0;
                string intVal = value[0].ToString();
                int deciIndex = curTxt.IndexOf(".");
                string deciVal = value[1].ToString();

                if ((intVal == "") && (deciVal != ""))
                    lastIndex = deciVal.Length + 1;

                else if ((intVal != "") && (deciVal == ""))
                    lastIndex = intVal.Length;

                else if ((intVal != "") && (deciVal != ""))
                    lastIndex = intVal.Length + deciVal.Length + 1;

                if (deciVal.Length < 3 || deciVal.Length == 3)
                    return curTxt;

                else if (lastIndex > 3)
                    curTxt = curTxt.Remove(deciIndex + 4);

                return curTxt;
            }
        }

        /// <summary>
        /// Event for TextBox text changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DecimalTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            DecimalTextBox ctrl = sender as DecimalTextBox;
            int curIndex = ctrl.CaretIndex;

            ctrl.Text = ConvertToFormat(ctrl.Text);
            CaretIndex = curIndex;
        }

        /// <summary>
        /// Event for TextBox Key Down 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DecimalTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            DecimalTextBox ctrl = sender as DecimalTextBox;
            if (e.Key == Key.Space)
                e.Handled = true;

            string curTxt = ctrl.Text;

            //jumb over 0 if the next char is 0, to prevent redundant 0 display
            if (e.Key == Key.D0 && SelectionLength != curTxt.Length && (CaretIndex <= ctrl.Text.IndexOf(".")))
            {
                if (SelectionLength > 1 && Double.Parse(curTxt) > 0)
                    return;
                else if (CaretIndex < curTxt.Length && curTxt[CaretIndex] == '0')
                {
                    CaretIndex++;
                    e.Handled = true;
                    return;
                }
            }

            if (CaretIndex == curTxt.IndexOf('.') && CaretIndex > 0)
            {
                //prevent "00.000"
                string intVal = curTxt.Contains("-") ? "-0" : "0";
                if (e.Key == Key.D0 && curTxt.Split('.')[0] == intVal)
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        /// <summary>
        /// Event for TextBox key in
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DecimalTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            DecimalTextBox ctrl = sender as DecimalTextBox;

            //For default format (+-)0.000#
            Regex regexLimit3 = new Regex("^\\$?[+-]?[\\d,]*\\.?\\d{0,3}$");

            //For default format, (+-)0.0000#
            Regex regexLimit4 = new Regex("^\\$?[+-]?[\\d,]*\\.?\\d{0,4}$");

            try
            {
                //control to key in
                if ((!e.Text.Any(x => Char.IsDigit(x) || '-'.Equals(x) || '.'.Equals(x))))
                {
                    e.Handled = true;
                    return;
                }

                //handle for selected all text content
                else if (ctrl.Text.Count() == ctrl.SelectedText.Count())
                    ctrl.Text = "";

                //handle for minus
                else if (e.Text == "-" && CaretIndex > 0)
                    e.Handled = true;

                //handle for slected text without (-)
                if (!ctrl.SelectedText.Contains("-"))
                {
                    if ((e.Text == "." && ctrl.Text.Contains(".")) || (e.Text == "-" && ctrl.Text.Contains("-")))
                    {
                        if ((ctrl.Text.IndexOf(".") == CaretIndex) || (ctrl.Text.IndexOf("-") == CaretIndex))
                            CaretIndex++;

                        e.Handled = true;
                        return;
                    }
                    else if (ctrl.Text.Contains("-") && e.Text != "-" && CaretIndex == 0)
                    {
                        CaretIndex++;
                        e.Handled = true;
                        return;
                    }
                }

                var value = ctrl.Text.ToString(CultureInfo.InvariantCulture).Split('.');
                int lastIndex = (ctrl.Text.Length - 1);
                int deciIndex = ctrl.Text.IndexOf(".");

                //for without decimal value
                if (deciIndex < 0)
                    return;

                string intVal = value[0].ToString();
                string deciVal = value[1].ToString();

                //handle for behind decimal point, which has same digit 
                if ((e.Text != "-" && ((CaretIndex < lastIndex) || CaretIndex == lastIndex)))
                {
                    if ((intVal == "") && (deciVal != ""))
                        lastIndex = deciVal.Length + 1;

                    else if (intVal != "")
                    {
                        if (deciVal == "")
                            lastIndex = intVal.Length;

                        else if (deciVal != "")
                            lastIndex = intVal.Length + deciVal.Length + 1;
                    }

                    if (deciVal.Length != 3)
                        return;

                    else if (e.Text == "0" && (CaretIndex == (lastIndex - 3)) && Double.Parse(deciVal) == 0)
                    {
                        e.Handled = true;
                        CaretIndex++;
                        return;
                    }

                    else if (deciVal.Length == 3)
                    {
                        if ((deciVal[0].ToString() == deciVal[1].ToString()) &&
                            (deciVal[1].ToString() == deciVal[2].ToString()) && (e.Text == deciVal[0].ToString()))
                        {
                            if (CaretIndex <= ctrl.Text.IndexOf("."))
                                return;

                            else if (CaretIndex >= (lastIndex - 2))
                            {
                                ctrl.Text = String.Format("{0}.{1}", value[0].ToString(), deciVal);
                                e.Handled = true;
                                CaretIndex++;
                                return;
                            }
                        }

                        if (CaretIndex >= ctrl.Text.IndexOf(".") && e.Text == deciVal[2].ToString() &&
                            e.Text == deciVal[1].ToString() && e.Text == deciVal[0].ToString())
                        {
                            if (ctrl.SelectedText.Count() == 0)
                            {
                                e.Handled = true;
                                CaretIndex++;
                                return;
                            }
                        }
                    }
                }

                //handle not to allow key in for those exising ".", "-"
                else if (((ctrl.Text.Contains(".") && e.Text == ".") ||
                          (ctrl.Text.Contains("-") && e.Text == "-")) ||
                         ((ctrl.Text == "0" && e.Text == ".") || (ctrl.Text == "0" && e.Text == "-")))
                {
                    e.Handled = true;
                    return;
                }

                //handle for default format and allow to key in 0.000# format
                else
                {
                    if (CaretIndex != lastIndex + 1)
                        e.Handled = !regexLimit4.IsMatch((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text));

                    else if (ctrl.Text == "0.")
                        return;

                    else if (deciVal != "")
                    {
                        if (deciVal.Length < 3 && (CaretIndex > deciIndex))
                            e.Handled = !regexLimit4.IsMatch((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text));

                        else if (deciVal.Length == 3)
                            e.Handled = !regexLimit3.IsMatch((sender as TextBox).Text.Insert((sender as TextBox).SelectionStart, e.Text));
                    }
                    return;
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        // /// <summary>
        // /// format valid decimal to 3 decimal digits
        // /// </summary>
        // /// <param name="sender"></param>
        // /// <param name="e"></param>
        // private void DecimalTextBox_LostFocus(object sender, RoutedEventArgs e)
        //{
        //     DecimalTextBox ctrl = sender as DecimalTextBox;

        //     double data;
        //     if (double.TryParse(ctrl.Text, out data))
        //     {
        //         if (data == 0) { }
        //         else if (data == (int)data)
        //             return;
        //         else if (!IsValidDecimal(ctrl.Text))
        //             return;

        //         Text = data.ToString("0.000");
        //     }
        // }

        //private bool IsValidDecimal(string data)
        //{
        //    int deci;
        //    if (data.Contains("."))
        //    {
        //        if (int.TryParse(data.Split('.')[1], out deci))
        //            return (deci == 0) ? false : true;
        //        else
        //            return false;
        //    }
        //    else
        //        return false;
        //}

        //TODO how to be non accessible in derived class
        public static readonly DependencyProperty NumberProperty = DependencyProperty.Register("Number", typeof(decimal), typeof(DecimalTextBox), new FrameworkPropertyMetadata(null, OnNumberSet) { BindsTwoWayByDefault = true });

        public decimal Number
        {
            get { return (decimal)GetValue(NumberProperty); }
            set { SetValue(NumberProperty, value); }
        }

        private static object OnNumberSet(DependencyObject d, object baseValue)
        {
            DecimalTextBox ctrl = d as DecimalTextBox;
            ctrl.CheckNSetBinding();

            return baseValue;
        }

        private void CheckNSetBinding()
        {
            BindingExpressionBase binding = BindingOperations.GetBindingExpressionBase(this, TextProperty);
            if (binding == null || IsDataInvalid/*!(bool)GetValue(IsDataValidProperty)*/)
            {
                BindingOperations.SetBinding(this, TextProperty, BindingWithValidation(this, NumberProperty, new DecimalConverter()));
            }
        }

        public Binding BindingWithValidation(object source, object DP, IValueConverter converter, double min = 0, double max = 0)
        {
            Binding validBinding = new Binding();

            validBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            validBinding.NotifyOnValidationError = true;
            validBinding.Converter = converter;
            validBinding.Source = source;
            validBinding.Path = new PropertyPath(DP);
            validBinding.ValidationRules.Add(new ValueValidation(min, max));

            return validBinding;
        }

        public Binding LimitedBindingWithValidation(object source, object DP, IValueConverter converter, double min = 0, double max = 0)
        {
            Binding validBinding = new Binding();

            validBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            validBinding.NotifyOnValidationError = true;
            validBinding.Converter = converter;
            validBinding.Source = source;
            validBinding.Path = new PropertyPath(DP);
            validBinding.ValidationRules.Add(new LimitedValueValidation(min, max));

            return validBinding;
        }
    }

    public class IntegerTextBox : MiTTextBox
    {
        public IntegerTextBox()
        {
            PreviewTextInput += NumericTextBox_PreviewTextInput;
        }

        //TODO how to be non accessible in derived class
        public static readonly DependencyProperty NumberProperty = DependencyProperty.Register("Number", typeof(long), typeof(IntegerTextBox), new FrameworkPropertyMetadata(null, OnNumberSet) { BindsTwoWayByDefault = true });

        public long Number
        {
            get { return (long)GetValue(NumberProperty); }
            set { SetValue(NumberProperty, value); }
        }

        public static readonly DependencyProperty IsLimitedProperty = DependencyProperty.Register("IsLimited", typeof(bool), typeof(IntegerTextBox), new FrameworkPropertyMetadata(true));

        public bool IsLimited
        {
            get { return (bool)GetValue(IsLimitedProperty); }
            set { SetValue(IsLimitedProperty, value); }
        }

        private static object OnNumberSet(DependencyObject d, object baseValue)
        {
            IntegerTextBox ctrl = d as IntegerTextBox;
            ctrl.CheckNSetBinding();

            return baseValue;
        }

        private void CheckNSetBinding()
        {
            BindingExpressionBase binding = BindingOperations.GetBindingExpressionBase(this, TextProperty);
            if (binding == null || IsDataInvalid/* !(bool)GetValue(IsDataValidProperty)*/)
            {
                BindingOperations.SetBinding(this, TextProperty, BindingWithValidation(this, NumberProperty, null));
            }
        }

        public Binding BindingWithValidation(object source, object DP, IValueConverter converter, long min = 0, long max = 0)
        {
            Binding validBinding = new Binding();

            validBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            validBinding.NotifyOnValidationError = true;
            validBinding.Converter = converter;
            validBinding.Source = source;
            validBinding.Path = new PropertyPath(DP);
            validBinding.ValidationRules.Add(new IntWithRangeValidation(min, max));

            return validBinding;
        }

        private void NumericTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            TextBox ctrl = sender as TextBox;
            int caretIndex = ctrl.CaretIndex;
            Regex regex = new Regex("[^0-9]+");
            bool isNumber = !regex.IsMatch(e.Text);

            if (isNumber)
            {
                if (IsLimited && ctrl.Text.Length >= 6 && ctrl.SelectionLength == 0)
                    e.Handled = true;
            }
            else
                e.Handled = true;
        }
    }

    public class LimitedIntTextBox : IntegerTextBox
    {
        public static readonly DependencyProperty DataComboProperty = DependencyProperty.Register("DataCombo", typeof(IntWithRange), typeof(LimitedIntTextBox), new FrameworkPropertyMetadata(OnDataChanged) { BindsTwoWayByDefault = true });

        public IntWithRange DataCombo
        {
            get { return (IntWithRange)GetValue(DataComboProperty); }
            set { SetValue(DataComboProperty, value); }
        }

        private static void OnDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            LimitedIntTextBox txtbox = d as LimitedIntTextBox;
            txtbox.CheckNSetBinding(e.OldValue, e.NewValue);
        }

        private void CheckNSetBinding(object oldValue, object newValue)
        {
            BindingExpressionBase binding = BindingOperations.GetBindingExpressionBase(this, TextProperty);
            if (binding == null || IsValidationParmeterChanged(oldValue, newValue) || IsDataInvalid/*!(bool)GetValue(IsDataValidProperty)*/)
            {
                IntWithRange newdata = (IntWithRange)newValue;
                BindingOperations.SetBinding(this, TextProperty, BindingWithValidation(this, DataComboProperty, new LimitedIntgerConverter(), newdata.MinValue, newdata.MaxValue));
            }
        }

        private bool IsValidationParmeterChanged(object oldValue, object newValue)
        {
            if (oldValue == null || newValue == null)
                return false;

            IntWithRange newData = (IntWithRange)newValue;
            IntWithRange oldData = (IntWithRange)oldValue;

            return (int.Equals(newData.MinValue, oldData.MinValue) || int.Equals(newData.MaxValue, oldData.MaxValue));
        }
    }

    #region Converters

    [ValueConversion(typeof(DecimalWithRange), typeof(string))]
    public class LimitedDecimalConverter : IValueConverter
    {
        #region Public Methods and Operators

        private DecimalWithRange orgValue;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                string strRes = "";
                if (value.ToString() != "")
                {
                    orgValue = (DecimalWithRange)value;
                    DecimalWithRange valueCombo = (DecimalWithRange)value;

                    if (valueCombo.DataValueString == "0")
                        strRes = "0";
                    else
                        strRes = valueCombo.DataValueString;
                }
                else
                    strRes = "";

                return strRes;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (orgValue == null)
                    return orgValue;

                double doubVal = 0;
                string strVal = "";

                if (value.ToString() == "")
                {
                    doubVal = 0;
                    strVal = "";
                }
                else
                {
                    var txtValue = strVal.ToString(CultureInfo.InvariantCulture).Split('.');
                    doubVal = Double.Parse(value.ToString());
                    if (!value.ToString().Contains("."))
                    {
                        if (value.ToString().Contains("-"))
                            strVal = String.Format("-{0}", Double.Parse(value.ToString().Replace("-", "")));
                        else
                            strVal = Double.Parse(value.ToString()).ToString();
                    }
                    else if (value.ToString().Contains("."))
                        strVal = value.ToString();
                    else
                    {
                        int lastIndex = txtValue[1].ToString().Length;
                        if (lastIndex < 3 || lastIndex == 3)
                        {
                            doubVal = Double.Parse(value.ToString());
                            strVal = value.ToString();
                        }
                        else if (lastIndex > 3)
                        {
                            doubVal = Double.Parse(strVal.Remove(strVal.IndexOf(".") + 4));
                            strVal = strVal.Remove(strVal.IndexOf(".") + 4).ToString();
                        }
                    }
                }

                orgValue.DataValue = doubVal;
                orgValue.DataValueString = strVal;

                return orgValue;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        #endregion Public Methods and Operators
    }


    [ValueConversion(typeof(decimal), typeof(string))]
    public class DecimalConverter : IValueConverter
    {
        #region Public Methods and Operators

        /// <summary>
        /// Convert double data to string with 3 decimal digits
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                return value.ToString();
            }
            catch (Exception e)
            {
                return null;
            }
        }

        /// <summary>
        /// Convert control text to double
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                return value.ToString();
            }
            catch (Exception e)
            {
                return null;
            }
        }
        #endregion Public Methods and Operators
    }

    [ValueConversion(typeof(IntWithRange), typeof(string))]
    public class LimitedIntgerConverter : IValueConverter
    {
        #region Public Methods and Operators

        private IntWithRange orgValue;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                orgValue = (IntWithRange)value;

                IntWithRange valueCombo = (IntWithRange)value;
                string strRes = valueCombo.DataValue.ToString();

                return strRes;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (orgValue != null)
                {
                    long keyinValue;
                    long.TryParse((string)value, out keyinValue);

                    orgValue.DataValue = keyinValue;
                }
                return orgValue;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        #endregion Public Methods and Operators
    }

    #endregion Converters

    #region ValidationRules
    /// <summary>
    /// Decimal value validation rule.
    /// Remark: this validation only work for user entered value, but not the loaded input.
    /// </summary>
    public class LimitedValueValidation : ValidationRule
    {
        private ValidationParameters valPar = new ValidationParameters();

        public ValidationParameters MinMaxRange
        {
            get { return valPar; }
            set { valPar = value; }
        }

        public LimitedValueValidation(double min, double max)
        {
            valPar.MinValue = min;
            valPar.MaxValue = max;
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            double number = 0.000;
            bool isInvalid = true;
            try
            {
                string strVal = value as string;
                double valueDeci = 0;
                valueDeci = Double.Parse(strVal);

                if ((strVal.Contains("-") && (strVal != "-0" && strVal != "-0.") && Double.Parse(strVal) == 0))
                    isInvalid = !isInvalid;

                else if (strVal.StartsWith(".") || strVal.StartsWith("-.") || strVal == ("-0"))
                    isInvalid = !isInvalid;

                else if (strVal.Contains(".") && strVal != "0.000")
                {
                    string deci = strVal.Split('.')[1];
                    if (deci == string.Empty)
                        isInvalid = !isInvalid;
                }

                if (strVal.Length > 0)
                {
                    var txtVal = strVal.ToString(CultureInfo.InvariantCulture).Split('.');
                    if ((!strVal.ToString().Contains(".")) || (txtVal[0].ToString() == ""))
                        number = Double.Parse(strVal);

                    else
                    {
                        int deciIndex = strVal.IndexOf(".");
                        int lastIndex = txtVal[1].ToString().Length;

                        if (lastIndex < 3 || lastIndex == 3)
                            number = Double.Parse(strVal);

                        else if (lastIndex > 3)
                            number = Double.Parse(strVal.Remove(deciIndex + 4));
                    }
                }

                if (!isInvalid)
                    return new ValidationResult(false, "Please key in valid decimal value.");
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Only digital value is valid input.");
            }

            if (MinMaxRange.MinValue != MinMaxRange.MaxValue)
            {
                if ((number < MinMaxRange.MinValue) || (number > MinMaxRange.MaxValue))
                    return new ValidationResult(false, "Please enter a number in the range: " + MinMaxRange.MinValue + " ~ " + MinMaxRange.MaxValue + ".");
            }

            return new ValidationResult(true, null);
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
    }

    /// <summary>
    /// Decimal value validation rule.
    /// Remark: this validation only work for user entered value, but not the loaded input.
    /// </summary>
    public class ValueValidation : ValidationRule
    {
        private ValidationParameters valPar = new ValidationParameters();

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
            string number = "0";
            bool isInvalid = true;

            try
            {
                string strVal = value as string;
                double valueDeci = 0;
                valueDeci = Double.Parse(strVal);

                if ((strVal.Contains("-") && (strVal != "-0" && strVal != "-0.") && Double.Parse(strVal) == 0))
                    isInvalid = !isInvalid;

                else if (strVal.Contains(".") && strVal != "0.000")
                {
                    string deci = strVal.Split('.')[1];
                    if (deci == string.Empty)
                        isInvalid = !isInvalid;
                }

                if (strVal.Length > 0)
                    number = strVal;

                if (!isInvalid)
                    return new ValidationResult(false, "Please key in valid decimal value.");
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Only digital value is valid input.");
            }

            if (number.StartsWith(".") || number.StartsWith("-.") || number == ("-0"))
                return new ValidationResult(false, "Please key in valid decimal value.");

            return new ValidationResult(true, null);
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
    }

    public class IntWithRangeValidation : ValidationRule
    {
        private ValidationParameters valPar = new ValidationParameters();
        private bool isValid = true;

        public ValidationParameters MinMaxRange
        {
            get { return valPar; }
            set { valPar = value; }
        }

        public IntWithRangeValidation(long min, long max)
        {
            valPar.MinValue = min;
            valPar.MaxValue = max;
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            long number = 0;
            try
            {
                string strVal = value as string;

                //if (strVal.Contains("-") && int.Parse(strVal) == 0)
                //    strVal = "-";

                //if (strVal.Contains(","))// 2,.000 can be parse to double ??
                //    throw new Exception();

                if (strVal.Length > 0)
                {
                    number = long.Parse(strVal);
                }
            }
            catch (Exception e)
            {
                return new ValidationResult(false, "Only digital value is valid input.");
            }
            if (MinMaxRange.MinValue != MinMaxRange.MaxValue)
            {
                if ((number < MinMaxRange.MinValue) || (number > MinMaxRange.MaxValue))
                    return new ValidationResult(false, "Please enter a value in the range: " + MinMaxRange.MinValue + " ~ " + MinMaxRange.MaxValue + ".");
            }

            return new ValidationResult(true, null);
        }

        public class ValidationParameters : DependencyObject
        {
            public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(long), typeof(ValidationParameters));
            public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register("MinValue", typeof(long), typeof(ValidationParameters));

            public long MaxValue
            {
                get { return (long)GetValue(MaxValueProperty); }
                set { SetValue(MaxValueProperty, value); }
            }

            public long MinValue
            {
                get { return (long)GetValue(MinValueProperty); }
                set { SetValue(MinValueProperty, value); }
            }
        }
    }

    #endregion ValidationRules

    #region Bound Data Type
    public class DecimalWithRange : INotifyPropertyChanged
    {
        private double dataValue;
        private string dataValueString;
        private double minValue;
        private double maxValue;

        /// <summary>
        /// Initialize an instance of <see cref="DecimalWithRange"/> class with minimum and maximum value set to 0.
        /// </summary>
        public DecimalWithRange()
        {
            dataValue = 0;
            dataValueString = "0";
            minValue = 0;
            maxValue = 0;
        }

        public DecimalWithRange(double value, double min, double max)
        {
            if (min > max)
                throw new ArgumentException("the minimum value cannot be larger than mamximum value.", "minmax");
            DataValue = value;
            DataValueString = value.ToString();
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
        public string DataValueString
        {
            get { return dataValueString; }
            set
            {
                dataValueString = value;
                OnPropertyChanged("DataValueString");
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
            DataValueString = "";
            MinValue = 0;
            MaxValue = 0;
        }
    }

    public class IntWithRange : INotifyPropertyChanged
    {
        private long dataValue;
        private long minValue;
        private long maxValue;

        /// <summary>
        /// Initialize an instance of <see cref="IntWithRange"/> class with minimum and maximum value set to 0.
        /// </summary>
        public IntWithRange()
        {
            dataValue = 0;
            minValue = 0;
            maxValue = 0;
        }

        public IntWithRange(long value, long min, long max)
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

        public long DataValue
        {
            get { return dataValue; }
            set
            {
                dataValue = value;
                OnPropertyChanged("DataValue");
            }
        }

        public long MinValue
        {
            get { return minValue; }
            set
            {
                minValue = value;
                OnPropertyChanged("MinValue");
            }
        }

        public long MaxValue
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

    #endregion Bound Data Type

    /// <summary>
    /// Textbox with IsDataValid property
    /// </summary>
    public class MiTTextBox : TextBox
    {
        private int errorNum = 0;
        public bool IsDataInvalid { get; set; }

        public MiTTextBox()
        {
            ValidationHasError += MiTDecimalTextBox_ValidationHasError;
            Validation.AddErrorHandler(this, ValidationHasError);
        }

        #region DPs

        public static readonly DependencyProperty ErrorCounterProperty = DependencyProperty.Register("ErrorCounter", typeof(int), typeof(MiTTextBox), new FrameworkPropertyMetadata() { BindsTwoWayByDefault = true });

        public int ErrorCounter
        {
            get { return (int)GetValue(ErrorCounterProperty); }
            set { SetValue(ErrorCounterProperty, value); }
        }

        public static readonly DependencyProperty IsDataValidProperty = DependencyProperty.Register("IsDataValid", typeof(bool), typeof(MiTTextBox), new FrameworkPropertyMetadata(true) { BindsTwoWayByDefault = true });

        public bool IsDataValid
        {
            get { return (bool)GetValue(IsDataValidProperty); }
            set { SetValue(IsDataValidProperty, value); }
        }
        #endregion DPs

        private void MiTDecimalTextBox_ValidationHasError(object sender, ValidationErrorEventArgs e)
        {
            MiTTextBox ctrl = sender as MiTTextBox;
            IsDataInvalid = (bool)ctrl.GetValue(Validation.HasErrorProperty);
            SetValue(IsDataValidProperty, !IsDataInvalid);

            if (IsDataInvalid && errorNum == 0)
            {
                errorNum = 1;
                ErrorCounter++;
            }
            else if (!IsDataInvalid && errorNum == 1)
            {
                errorNum = 0;
                ErrorCounter--;
            }
        }

        private event EventHandler<ValidationErrorEventArgs> ValidationHasError;
    }
}