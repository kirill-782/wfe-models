using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация функций [FUNCTIONS]
    /// </summary>
    
    public sealed class Functions
    {
        [Ini("FUNCTIONS", "ENFORCEHOTKEYS")] public bool EnforceHotkeys { get; set; } = false;
        [Ini("FUNCTIONS", "WIDESCREEN")] public bool Widescreen { get; set; } = false;
        [Ini("FUNCTIONS", "MOUSELOCK")] public bool MouseLock { get; set; } = false;
        [Ini("FUNCTIONS", "SINGLEPLAYERPAUSE")] public bool SinglePlayerPause { get; set; } = false; // YAML: DisablePause — проверьте семантику при конвертации
        [Ini("FUNCTIONS", "BLPLIMITREMOVAL")] public bool RemoveBLPLimit { get; set; } = false;

        [Ini("FUNCTIONS", "AUTOCAST")] public bool AutoCast { get; set; } = false;
        [Ini("FUNCTIONS", "AUTOCASTMOUSEDELAY")] public int AutoCastMouseDelayMs { get; set; } = 20;

        [Ini("FUNCTIONS", "INSTANTRMC")] public bool InstantRightMouseClick { get; set; } = false;
        [Ini("FUNCTIONS", "CUSTOMATTACKTIP")] public bool DetailedAttackTip { get; set; } = false;
        [Ini("FUNCTIONS", "EXTENDEDATTACKTIP")] public bool ExtendedAttackTip { get; set; } = false;
        [Ini("FUNCTIONS", "CUSTOMDEFENSETIP")] public bool DetailedDefenseTip { get; set; } = false;
        [Ini("FUNCTIONS", "EXTENDEDDEFENSETIP")] public bool ExtendedDefenseTip { get; set; } = false;
        [Ini("FUNCTIONS", "WRITEMAGICRESIST")] public bool WriteMagicResist { get; set; } = false;
        [Ini("FUNCTIONS", "REMOVEMAPSIZELIMIT")] public bool UnlockMapSize { get; set; } = false;
        [Ini("FUNCTIONS", "LOADINGNOTIFICATION")] public bool LoadingNotification { get; set; } = false;
        [Ini("FUNCTIONS", "FASTMENU")] public bool FastMenu { get; set; } = false;

        [Ini("FUNCTIONS", "LEGACYCONFIG")] public bool LegacyConfig { get; set; } = false;
    }
}