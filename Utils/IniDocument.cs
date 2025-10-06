using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IrinaBot.WfeService.Utils
{
    /// <summary>
    /// Простой INI-документ (регистр секций/ключей игнорируется).
    /// </summary>
    internal sealed class IniDocument
    {
        private readonly Dictionary<string, Dictionary<string, string>> _data =
            new(StringComparer.OrdinalIgnoreCase);

        public string? Get(string section, string key)
        {
            if (_data.TryGetValue(section, out var sec) && sec.TryGetValue(key, out var v))
                return v;
            return null;
        }

        public void Set(string section, string key, string value)
        {
            if (!_data.TryGetValue(section, out var sec))
            {
                sec = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                _data[section] = sec;
            }
            sec[key] = value;
        }

        public IEnumerable<(string Section, string Key, string Value)> Enumerate()
        {
            foreach (var s in _data)
                foreach (var kv in s.Value)
                    yield return (s.Key, kv.Key, kv.Value);
        }

        public IEnumerable<string> Sections => _data.Keys;
        public IEnumerable<string> Keys(string section) => _data.TryGetValue(section, out var sec) ? sec.Keys : Enumerable.Empty<string>();

        public static IniDocument Parse(string text)
        {
            var doc = new IniDocument();
            string currentSection = string.Empty;
            using var reader = new StringReader(text);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith(";") || trimmed.StartsWith("#"))
                    continue;
                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                {
                    currentSection = trimmed.Substring(1, trimmed.Length - 2).Trim();
                    if (!doc._data.ContainsKey(currentSection))
                        doc._data[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    continue;
                }
                var idx = trimmed.IndexOf('=');
                if (idx > 0)
                {
                    var key = trimmed.Substring(0, idx).Trim();
                    var value = trimmed.Substring(idx + 1).Trim();
                    if (!doc._data.TryGetValue(currentSection, out var sec))
                    {
                        sec = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        doc._data[currentSection] = sec;
                    }
                    sec[key] = value;
                }
            }
            return doc;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var section in _data.Keys.OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
            {
                sb.Append('[').Append(section).AppendLine("]");
                foreach (var kv in _data[section].OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase))
                {
                    sb.Append(kv.Key).Append(" = ").AppendLine(kv.Value ?? string.Empty);
                }

                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}