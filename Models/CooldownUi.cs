using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация интерфейса кулдаунов [COOLDOWNUI]
    /// </summary>
    
    public sealed class CooldownUi
    {
        [Ini("COOLDOWNUI", "ISENABLED")] public bool Enable { get; set; } = false;
        [Ini("COOLDOWNUI", "SHOWINDICATOR")] public bool ShowIndicator { get; set; } = true;
        [Ini("COOLDOWNUI", "OVERRIDEINDICATOR")] public bool OverrideIndicator { get; set; } = false;
        [Ini("COOLDOWNUI", "DISPLAYMINUTES")] public bool DisplayMinutes { get; set; } = false;
        [Ini("COOLDOWNUI", "REFRESHTIME")] public int RefreshTimeMs { get; set; } = 100;
        [Ini("COOLDOWNUI", "TEXTSIZE")] public double TextSize { get; set; } = 2.0;
        [Ini("COOLDOWNUI", "TEXTCOLOUR")] public string TextColour { get; set; } = "0xFFFFFFFF";
        [Ini("COOLDOWNUI", "SHADOWCOLOUR")] public string Shadow { get; set; } = "0xFF000000";
    }
}