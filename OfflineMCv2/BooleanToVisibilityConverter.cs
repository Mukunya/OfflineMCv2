using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Data;

namespace OfflineMCv2;
public class BooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        (bool)value ^ (parameter as string ?? string.Empty).Equals("Reverse") ?
            Visibility.Visible : Visibility.Collapsed;
    
    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        (Visibility)value == Visibility.Visible ^ (parameter as string ?? string.Empty).Equals("Reverse");
    
}
public class VisibleWhenZeroConverter : IValueConverter
{
    public object Convert(object v, Type t, object p, string l) =>
        Equals(0, (int)v) ? Visibility.Visible : Visibility.Collapsed;
    
    public object ConvertBack(object v, Type t, object p, string l) => null;
}
public class BooleanInvertConverter : IValueConverter
{
    public object Convert(object v, Type t, object p, string l) => !(bool)v;
    
    public object ConvertBack(object v, Type t, object p, string l) => !(bool)v;
}
public class HalfConverter : IValueConverter
{
    public object Convert(object v, Type t, object p, string l) => (v as double? ?? 0) / 2;
    
    public object ConvertBack(object v, Type t, object p, string l) => (v as double? ?? 0) * 2;
}

public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        (value == null) ^ (parameter as string ?? string.Empty).Equals("Reverse") ?
            Visibility.Visible : Visibility.Collapsed;
    
    public object ConvertBack(object value, Type targetType, object parameter, string language) => null;
}
