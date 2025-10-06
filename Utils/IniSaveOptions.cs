using System;
using System.Collections.Generic;
using System.Globalization;

namespace IrinaBot.WfeService.Utils
{
    /// <summary>
    /// Опции сохранения INI (в т.ч. управление стилем bool On/Off для некоторых ключей).
    /// </summary>
    public sealed class IniSaveOptions
    {
        /// <summary>
        /// Ключи, для которых bool должен сериализоваться как On/Off (иначе yes/no).
        /// Формат ключа: "section|key" в нижнем регистре.
        /// </summary>
        public HashSet<string> OnOffBoolKeys { get; } = new(StringComparer.OrdinalIgnoreCase)
        {
            // GRAPHICS
            "graphics|isfpsactiveinlobby",
            "graphics|unlockframebuffer",
            "graphics|fpsadvancedinfo",
            "graphics|isdirectx9",
            "graphics|isvsync",
            "graphics|isautoupdate",
            // BARS/UI specifics seen as Off/On in sample
            "manabar|isheroonly",
            "damagedraw|isheroonly"
        };

        public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;
    }
}