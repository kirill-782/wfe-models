using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация графики [GRAPHICS]
    /// </summary>
    
    public sealed class Graphics
    {
        [Ini("GRAPHICS", "ISENABLED")] public bool Enabled { get; set; } = false;
        [Ini("GRAPHICS", "FPSTYPE")] public string FpsType { get; set; } = "Off"; // храните строкой, если набор значений не фиксирован
        [Ini("GRAPHICS", "FPSLIMIT")] public int FpsLimit { get; set; } = 0;
        [Ini("GRAPHICS", "FPSREFRESHRATE")] public int RefreshRate { get; set; } = 0;
        [Ini("GRAPHICS", "ISFPSACTIVEINLOBBY")] public bool ActiveInLobby { get; set; } = false;
        [Ini("GRAPHICS", "UNLOCKFRAMEBUFFER")] public bool UnlockFrameBuffer { get; set; } = false;
        [Ini("GRAPHICS", "FPSADVANCEDINFO")] public bool FpsAdvancedInfo { get; set; } = false;
        [Ini("GRAPHICS", "ISDIRECTX9")] public bool DirectX9 { get; set; } = false;
        [Ini("GRAPHICS", "ISVSYNC")] public bool VSync { get; set; } = false;
        [Ini("GRAPHICS", "ISAUTOUPDATE")] public bool AutoUpdate { get; set; } = false;
    }
}