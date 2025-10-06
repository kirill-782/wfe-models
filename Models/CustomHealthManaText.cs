using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация кастомного отображения здоровья и маны [CUSTOM_HEALTH_MANA], [CUSTOM_HEALTH], [CUSTOM_MANA]
    /// </summary>
    
    public sealed class CustomHealthManaText
    {
        [Ini("CUSTOM_HEALTH_MANA", "ISENABLED")] public bool Enabled { get; set; } = false;
        [Ini("CUSTOM_HEALTH_MANA", "ISPERCENT")] public bool ShowPercent { get; set; } = false;
        [Ini("CUSTOM_HEALTH_MANA", "ISSHORT")] public bool ShortenInfo { get; set; } = false;
        [Ini("CUSTOM_HEALTH_MANA", "ISDIGITTRUNCATE")] public bool TruncateDigits { get; set; } = false;

        public RegenTextConfig HealthRegen { get; set; } = new() { Colour = "0x00000000" };
        public RegenTextConfig ManaRegen { get; set; } = new() { Colour = "0xFF0000FF" };
    }

    public sealed class RegenTextConfig
    {
        public bool ShowRegen { get; set; } = false;
        public string Colour { get; set; } = "0x00000000";
    }
}