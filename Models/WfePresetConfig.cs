using IrinaBot.WfeService.Bindings;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Корневой контейнер (агрегирует все секции)
    /// </summary>
    public sealed class WfePresetConfig
    {
        public Keys Keys { get; set; } = new();
        public Hotkeys HotKeys { get; set; } = new();
        public Functions Settings { get; set; } = new();
        public Graphics Display { get; set; } = new();
        public CustomHealthManaText CustomHealthManaText { get; set; } = new();
        public CustomBars CustomBars { get; set; } = new();
        public Indicators CustomIndicatorColours { get; set; } = new();
        public DamageDraw DamageDraw { get; set; } = new();
        public CameraSteps CameraSteps { get; set; } = new();
        public Delay Delay { get; set; } = new();
        public CustomInterface CustomInterface { get; set; } = new();
        public QuickChat QuickChat { get; set; } = new();
    }
}