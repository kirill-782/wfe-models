using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация функций [FUNCTIONS]
    /// </summary>
    
    public sealed class Functions
    {
        [Ini("FUNCTIONS", "ENFORCEHOTKEYS")] public bool EnforceHotkeys { get; set; }
        [Ini("FUNCTIONS", "WIDESCREEN")] public bool Widescreen { get; set; }
        [Ini("FUNCTIONS", "MOUSELOCK")] public bool MouseLock { get; set; }
        [Ini("FUNCTIONS", "SINGLEPLAYERPAUSE")] public bool SinglePlayerPause { get; set; } // YAML: DisablePause — проверьте семантику при конвертации
        [Ini("FUNCTIONS", "BLPLIMITREMOVAL")] public bool RemoveBLPLimit { get; set; }

        [Ini("FUNCTIONS", "AUTOCAST")] public bool AutoCast { get; set; }
        [Ini("FUNCTIONS", "AUTOCASTMOUSEDELAY")] public int AutoCastMouseDelayMs { get; set; }

        [Ini("FUNCTIONS", "INSTANTRMC")] public bool InstantRightMouseClick { get; set; }
        [Ini("FUNCTIONS", "CUSTOMATTACKTIP")] public bool DetailedAttackTip { get; set; }
        [Ini("FUNCTIONS", "EXTENDEDATTACKTIP")] public bool ExtendedAttackTip { get; set; }
        [Ini("FUNCTIONS", "CUSTOMDEFENSETIP")] public bool DetailedDefenseTip { get; set; }
        [Ini("FUNCTIONS", "EXTENDEDDEFENSETIP")] public bool ExtendedDefenseTip { get; set; }
        [Ini("FUNCTIONS", "WRITEMAGICRESIST")] public bool WriteMagicResist { get; set; }
        [Ini("FUNCTIONS", "REMOVEMAPSIZELIMIT")] public bool UnlockMapSize { get; set; }
        [Ini("FUNCTIONS", "LOADINGNOTIFICATION")] public bool LoadingNotification { get; set; }
        [Ini("FUNCTIONS", "FASTMENU")] public bool FastMenu { get; set; }

        [Ini("FUNCTIONS", "LEGACYCONFIG")] public bool LegacyConfig { get; set; }
    }
}