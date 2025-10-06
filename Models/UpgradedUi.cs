using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация улучшенного интерфейса [UPGRADEDUI]
    /// </summary>
    public sealed class UpgradedUi
    {
        [Ini("UPGRADEDUI", "ISENABLED")] public bool Enable { get; set; }
        [Ini("UPGRADEDUI", "ISAUTOASPECTRATIO")] public bool AutoDetectAspectRatio { get; set; }
        [Ini("UPGRADEDUI", "ASPECTRATIOID")] public string AspectRatioId { get; set; } // YAML: "AspectRatio" строкой — при сериализации сопоставьте ID/строку
        [Ini("INTERFACE", "ISSLIMCURSOR")] public bool SlimCursor { get; set; }
        [Ini("INTERFACE", "ISHEROOVERHEADTIP")] public bool IsHeroOverheadTip { get; set; }
        [Ini("INTERFACE", "ISBLACKBARS")] public bool BlackBars { get; set; }
        [Ini("INTERFACE", "ISCONSOLE")] public bool Console { get; set; }
        [Ini("INTERFACE", "ISUPPERMENUBAR")] public bool UpperMenuBar { get; set; }
        [Ini("INTERFACE", "ISABILITYBAR")] public bool AbilityButtons { get; set; }
        [Ini("INTERFACE", "ISITEMBAR")] public bool ItemButtons { get; set; }
        [Ini("INTERFACE", "ISLEADERBOARD")] public bool Leaderboard { get; set; }
        [Ini("INTERFACE", "ISMINIMAP")] public bool Minimap { get; set; }
        [Ini("INTERFACE", "ISPORTRAIT")] public bool Portrait { get; set; }
        [Ini("INTERFACE", "ISPEONBAR")] public bool PeonIcon { get; set; }
        [Ini("INTERFACE", "ISTOOLTIP")] public bool Tooltip { get; set; }
        [Ini("INTERFACE", "ISATTACHTOOLTIP")] public bool HeroOverheadTip { get; set; }
        [Ini("INTERFACE", "ISINFOBAR")] public bool InfoBar { get; set; }
        [Ini("INTERFACE", "ISRESOURCEBAR")] public bool ResourceBar { get; set; }
        [Ini("INTERFACE", "ISHEROBAR")] public bool HeroIcons { get; set; }
        [Ini("INTERFACE", "ISALLYABILITYBAR")] public bool AllyAbilityButtons { get; set; }
        [Ini("INTERFACE", "ISREPLAYPANEL")] public bool ReplayPanel { get; set; }
        [Ini("INTERFACE", "ISMINIMAPBUTTONS")] public bool MinimapButtons { get; set; }
        [Ini("INTERFACE", "ISINVENTORYCOVER")] public bool InventoryCover { get; set; }
        [Ini("INTERFACE", "ISTIMEOFDAYINDICATOR")] public bool TimeIndicator { get; set; }
    }
}