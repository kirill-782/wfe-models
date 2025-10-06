using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация интерфейса [INTERFACE]
    /// </summary>
    
    public sealed class CustomInterface
    {
        [Ini("INTERFACE", "ISCUSTOMUIDRAW")] public bool EnableUIModification { get; set; }

        public UpgradedUi UpgradedUi { get; set; } = new();
        public BuffUi BuffUI { get; set; } = new();
        public CooldownUi CooldownUI { get; set; } = new();
    }
}