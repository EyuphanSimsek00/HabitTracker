using System;
using System.Globalization;
using Avalonia.Data.Converters;
using HabitTracker.Models;

namespace HabitTracker.Converters;

// Öncelik enum'unun adları (High, Medium, Low) arayüzde renk seçiminde de kullanılıyor;
// enum'u değiştirmek yerine yalnızca ekranda görünen adı Türkçeye çeviriyorum.
public class PriorityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        TaskPriority.High => "Yüksek",
        TaskPriority.Medium => "Orta",
        TaskPriority.Low => "Düşük",
        _ => value?.ToString()
    };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
