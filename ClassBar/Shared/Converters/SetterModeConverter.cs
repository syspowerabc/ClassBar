using System;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Data.Converters;
using ClassBar.Actions.Settings;

namespace ClassBar.Shared.Converters;

public class SetterModeConverter : IValueConverter
{
    public static SetterModeConverter Instance { get; } = new SetterModeConverter();
    
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is SetterMode mode)
        {
            Console.WriteLine(mode);
            return (mode == SetterMode.Manual);
        }

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}