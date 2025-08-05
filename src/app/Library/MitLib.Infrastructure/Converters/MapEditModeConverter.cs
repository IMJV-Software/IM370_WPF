using MitLib.Infrastructure.Enums.WaferMap;
using System;
using System.Globalization;
using System.Windows.Data;

namespace MitLib.Infrastructure.Converters
{
    public class MapEditModeConverter : IValueConverter
    {
        private MapEditMode mapEditMode;
        private bool isSingleSet;
        private bool isGroupSet;
        private bool isLastUnitSet;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((MapEditMode)value == MapEditMode.None)
            {
                return false;
            }
            else
            {
                switch (parameter.ToString())
                {
                    case "SingleUnitSet":
                        {
                            return isSingleSet;
                        }
                    case "GroupSet":
                        {
                            return isGroupSet;
                        }
                    case "LastUnitSet":
                        {
                            return isLastUnitSet;
                        }
                }
            }

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch (parameter.ToString())
            {
                case "SingleUnitSet":
                    {
                        if ((bool)value)
                        {
                            mapEditMode = MapEditMode.SingleSet;
                            isSingleSet = true;
                        }
                        else
                            isSingleSet = false;
                    }
                    break;

                case "GroupSet":
                    {
                        if ((bool)value)
                        {
                            mapEditMode = MapEditMode.GroupSet;
                            isGroupSet = true;
                        }
                        else
                            isGroupSet = false;
                    }
                    break;

                case "LastUnitSet":
                    {
                        if ((bool)value)
                        {
                            mapEditMode = MapEditMode.LastUnitSet;
                            isLastUnitSet = true;
                        }
                        else
                            isLastUnitSet = false;
                    }
                    break;
            }

            if (!isSingleSet && !isGroupSet && !isLastUnitSet)
                mapEditMode = MapEditMode.None;

            return mapEditMode;
        }
    }
}