using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация интерфейса баффов [BUFFUI]
    /// </summary>
    public sealed class BuffUi
    {
        [Ini("BUFFUI", "ISENABLED")] public bool Enable { get; set; } = true;
        [Ini("BUFFUI", "ISUPGRADEDBUFFBAR")] public bool UpgradedBuffBar { get; set; } = false;
        [Ini("BUFFUI", "ISDRAWBUFFDURATION")] public bool DrawBuffDuration { get; set; } = false;
        [Ini("BUFFUI", "ISDRAWAURADURATION")] public bool DrawAuraDuration { get; set; } = false;
        [Ini("BUFFUI", "SHOWINDICATOR")] public bool ShowIndicator { get; set; } = false;
        [Ini("BUFFUI", "ENABLEFADE")] public bool EnableFade { get; set; } = true;
        [Ini("BUFFUI", "REFRESHTIME")] public int RefreshTimeMs { get; set; } = 100;
        [Ini("BUFFUI", "TEXTSIZE")] public double TextSize { get; set; } = 1.3;
    }
}