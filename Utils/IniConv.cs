using System;
using System.Globalization;

namespace IrinaBot.WfeService.Utils
{
    /// <summary>
    /// Утилиты для конвертации значений INI
    /// </summary>
    internal static class IniConv
    {
        public static bool ToBool(string? s)
        {
            if (s == null) return false;
            s = s.Trim();
            if (s.Length == 0) return false;
            switch (s.ToLowerInvariant())
            {
                case "1":
                case "true":
                case "yes":
                case "on":
                    return true;
                case "0":
                case "false":
                case "no":
                case "off":
                    return false;
            }
            // Fallback: непустая строка => true
            return true;
        }

        public static string FromBool(bool v, string section, string key, IniSaveOptions opt)
        {
            var composite = $"{section}|{key}".ToLowerInvariant();
            if (opt.OnOffBoolKeys.Contains(composite))
                return v ? "On" : "Off";
            return v ? "yes" : "no";
        }

        public static int ToInt(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                return i;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
                return (int)Math.Round(d);
            return 0;
        }

        public static double ToDouble(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
                return d;
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                return i;
            return 0;
        }

        public static string FromNumber<T>(T value, CultureInfo culture) where T : struct, IFormattable
            => value.ToString(null, culture);
    }
}