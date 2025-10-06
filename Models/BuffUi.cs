using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация интерфейса баффов [BUFFUI]
    /// </summary>
    public sealed class BuffUi
    {
        [Ini("BUFFUI", "ISENABLED")] public bool Enable { get; set; }
        [Ini("BUFFUI", "ISUPGRADEDBUFFBAR")] public bool UpgradedBuffBar { get; set; }
        [Ini("BUFFUI", "ISDRAWBUFFDURATION")] public bool DrawBuffDuration { get; set; }
        [Ini("BUFFUI", "ISDRAWAURADURATION")] public bool DrawAuraDuration { get; set; }
        [Ini("BUFFUI", "SHOWINDICATOR")] public bool ShowIndicator { get; set; }
        [Ini("BUFFUI", "ENABLEFADE")] public bool EnableFade { get; set; }
        [Ini("BUFFUI", "REFRESHTIME")] public int RefreshTimeMs { get; set; }
        [Ini("BUFFUI", "TEXTSIZE")] public double TextSize { get; set; }
    }
}