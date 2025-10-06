using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация графики [GRAPHICS]
    /// </summary>
    
    public sealed class Graphics
    {
        [Ini("GRAPHICS", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("GRAPHICS", "FPSTYPE")] public string FpsType { get; set; } = "Off"; // храните строкой, если набор значений не фиксирован
        [Ini("GRAPHICS", "FPSLIMIT")] public int FpsLimit { get; set; }
        [Ini("GRAPHICS", "FPSREFRESHRATE")] public int RefreshRate { get; set; }
        [Ini("GRAPHICS", "ISFPSACTIVEINLOBBY")] public bool ActiveInLobby { get; set; }
        [Ini("GRAPHICS", "UNLOCKFRAMEBUFFER")] public bool UnlockFrameBuffer { get; set; }
        [Ini("GRAPHICS", "FPSADVANCEDINFO")] public bool FpsAdvancedInfo { get; set; }
        [Ini("GRAPHICS", "ISDIRECTX9")] public bool DirectX9 { get; set; }
        [Ini("GRAPHICS", "ISVSYNC")] public bool VSync { get; set; }
        [Ini("GRAPHICS", "ISAUTOUPDATE")] public bool AutoUpdate { get; set; }
    }
}