using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация горячих клавиш [HOTKEYS]
    /// </summary>
    public sealed class Hotkeys
    {
        // Utility
        [Ini("HOTKEYS", "UTILUPDATE")] public string UpdateData { get; set; } = "";
        [Ini("HOTKEYS", "UTILWINDOWMODE")] public string WindowBorderless { get; set; } = "";
        [Ini("HOTKEYS", "UTILMOUSELOCK")] public string MouseLock { get; set; } = "";
        [Ini("HOTKEYS", "UTILWIDESCREEN")] public string WideScreen { get; set; } = "";
        [Ini("HOTKEYS", "UTILPAUSE")] public string Pause { get; set; } = "";
        [Ini("HOTKEYS", "UTILUI")] public string HideUI { get; set; } = "";
        [Ini("HOTKEYS", "UTILTOGGLEMULTIBOARD")] public string ToggleMultiboardState { get; set; } = "";
        [Ini("HOTKEYS", "UTILSHOWHIDEMULTIBOARD")] public string ShowHideMultiboard { get; set; } = "";
        [Ini("HOTKEYS", "UTILCLEARMESSAGES")] public string ClearMessages { get; set; } = "";
        [Ini("HOTKEYS", "UTILCLEARCHAT")] public string ClearChat { get; set; } = "";

        // Camera
        [Ini("HOTKEYS", "CAMERAOVERRRIDE")] public string Override { get; set; } = "";
        [Ini("HOTKEYS", "CAMERARESTORE")] public string Restore { get; set; } = "";
        [Ini("HOTKEYS", "CAMERADISTANCE")] public string Distance { get; set; } = "";
        [Ini("HOTKEYS", "CAMERAHEIGHT")] public string Height { get; set; } = "";
        [Ini("HOTKEYS", "CAMERATILT")] public string Incline { get; set; } = "";
        [Ini("HOTKEYS", "CAMERAROTATION")] public string Rotation { get; set; } = "";

        // Unit
        [Ini("HOTKEYS", "UNITSAVE")] public string Save { get; set; } = "";
        [Ini("HOTKEYS", "UNITSELECT")] public string Select { get; set; } = "";
        [Ini("HOTKEYS", "UNITAUTOSELECTION")] public string Autoselect { get; set; } = "";
        [Ini("HOTKEYS", "UNITCLEARSELECTION")] public string ClearSelection { get; set; } = "";
        [Ini("HOTKEYS", "UNITMOVECAMERA")] public string MoveCamera { get; set; } = ""; // YAML: "Always" — храните строкой

        // Дополнительные (рисовалки, self/auto cast)
        [Ini("HOTKEYS", "SELFCAST")] public string SelfCast { get; set; } = "";
        [Ini("HOTKEYS", "AUTOCAST")] public string AutoCastKey { get; set; } = "";

        [Ini("HOTKEYS", "DRAWATTACKONHOVER")] public string DrawAttackOnHover { get; set; } = "";
        [Ini("HOTKEYS", "DRAWATTACK")] public string DrawAttack { get; set; } = "";
        [Ini("HOTKEYS", "DRAWSPELLAOEONHOVER")] public string DrawSpellAoeOnHover { get; set; } = "";
        [Ini("HOTKEYS", "DRAWSPELLAOE")] public string DrawSpellAoe { get; set; } = "";
        [Ini("HOTKEYS", "DRAWSIGHTRADIUS")] public string DrawSightRadius { get; set; } = "";
    }
}