using System.Globalization;

namespace LuminaJournal.Converters;

// ── MoodToColor ───────────────────────────────────────────────────────────────
public class MoodToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        int mood = value is int m ? m : 3;
        return mood switch
        {
            1 => Color.FromArgb("#EF4444"),
            2 => Color.FromArgb("#F97316"),
            3 => Color.FromArgb("#FACC15"),
            4 => Color.FromArgb("#22C55E"),
            _ => Color.FromArgb("#06B6D4")
        };
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => 3;
}

// ── TagToColor ────────────────────────────────────────────────────────────────
public class TagToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string tag = value?.ToString()?.ToLower() ?? "";
        return tag switch
        {
            "work"     => Color.FromArgb("#3B82F6"),
            "health"   => Color.FromArgb("#10B981"),
            "family"   => Color.FromArgb("#F59E0B"),
            "friends"  => Color.FromArgb("#8B5CF6"),
            "personal" => Color.FromArgb("#EC4899"),
            "creative" => Color.FromArgb("#06B6D4"),
            _          => Color.FromArgb("#8B5CF6")
        };
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => "";
}

// ── BoolToColor ───────────────────────────────────────────────────────────────
public class BoolToColorConverter : IValueConverter
{
    public Color TrueColor  { get; set; } = Colors.Green;
    public Color FalseColor { get; set; } = Colors.Gray;
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? TrueColor : FalseColor;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => false;
}

// ── InvertBool ────────────────────────────────────────────────────────────────
public class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : true;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b ? !b : false;
}

// ── StringNotEmpty ────────────────────────────────────────────────────────────
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Also handles int — non-zero ints are "not empty"
        if (value is int i) return i > 0;
        return !string.IsNullOrWhiteSpace(value?.ToString());
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => "";
}
