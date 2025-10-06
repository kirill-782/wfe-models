using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация улучшенного интерфейса [UPGRADEDUI]
    /// </summary>
    public sealed class UpgradedUi
    {
        [Ini("UPGRADEDUI", "ISENABLED")] public bool Enable { get; set; } = false;
        [Ini("UPGRADEDUI", "ISAUTOASPECTRATIO")] public bool AutoDetectAspectRatio { get; set; } = false;
        [Ini("UPGRADEDUI", "ASPECTRATIOID")] public string AspectRatioId { get; set; } = "0"; // YAML: "AspectRatio" строкой — при сериализации сопоставьте ID/строку
        [Ini("INTERFACE", "ISSLIMCURSOR")] public bool SlimCursor { get; set; } = false;
        [Ini("INTERFACE", "ISHEROOVERHEADTIP")] public bool IsHeroOverheadTip { get; set; } = true;
        [Ini("INTERFACE", "ISBLACKBARS")] public bool BlackBars { get; set; } = true;
        [Ini("INTERFACE", "ISCONSOLE")] public bool Console { get; set; } = true;
        [Ini("INTERFACE", "ISUPPERMENUBAR")] public bool UpperMenuBar { get; set; } = true;
        [Ini("INTERFACE", "ISABILITYBAR")] public bool AbilityButtons { get; set; } = true;
        [Ini("INTERFACE", "ISITEMBAR")] public bool ItemButtons { get; set; } = true;
        [Ini("INTERFACE", "ISLEADERBOARD")] public bool Leaderboard { get; set; } = true;
        [Ini("INTERFACE", "ISMINIMAP")] public bool Minimap { get; set; } = true;
        [Ini("INTERFACE", "ISPORTRAIT")] public bool Portrait { get; set; } = true;
        [Ini("INTERFACE", "ISPEONBAR")] public bool PeonIcon { get; set; } = true;
        [Ini("INTERFACE", "ISTOOLTIP")] public bool Tooltip { get; set; } = true;
        [Ini("INTERFACE", "ISATTACHTOOLTIP")] public bool HeroOverheadTip { get; set; } = false;
        [Ini("INTERFACE", "ISINFOBAR")] public bool InfoBar { get; set; } = true;
        [Ini("INTERFACE", "ISRESOURCEBAR")] public bool ResourceBar { get; set; } = true;
        [Ini("INTERFACE", "ISHEROBAR")] public bool HeroIcons { get; set; } = true;
        [Ini("INTERFACE", "ISALLYABILITYBAR")] public bool AllyAbilityButtons { get; set; } = false;
        [Ini("INTERFACE", "ISREPLAYPANEL")] public bool ReplayPanel { get; set; } = true;
        [Ini("INTERFACE", "ISMINIMAPBUTTONS")] public bool MinimapButtons { get; set; } = true;
        [Ini("INTERFACE", "ISINVENTORYCOVER")] public bool InventoryCover { get; set; } = true;
        [Ini("INTERFACE", "ISTIMEOFDAYINDICATOR")] public bool TimeIndicator { get; set; } = true;
    }
}