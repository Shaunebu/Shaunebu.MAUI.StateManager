using System.Globalization;

namespace Shaunebu.MAUI.StateManager.Client.Converters;

public class ActionToCommandConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Action action)
        {
            return new Command(() => action());
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
