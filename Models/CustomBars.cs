using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация кастомных полос [CUSTOMBARS], [HEALTHBAR], [MANABAR]
    /// </summary>
    public sealed class CustomBars
    {
        [Ini("CUSTOMBARS", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("CUSTOMBARS", "ISEXTENDED")] public bool Extended { get; set; }

        public HealthBar HealthBar { get; set; } = new();
        public ManaBar ManaBar { get; set; } = new();
    }

    public sealed class HealthBar
    {
        [Ini("HEALTHBAR", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("HEALTHBAR", "ISPLAYERCOLOUR")] public bool PlayerColourEnabled { get; set; }
        [Ini("HEALTHBAR", "HEIGHT")] public double Height { get; set; }

        public HealthBarColors HealthBarColors { get; set; } = new();
    }


    public sealed class HealthBarColors
    {
        [Ini("HEALTHBAR", "ISCOLOURENABLED")] public bool ColourEnabled { get; set; }

        // Цвета здоровья (берутся из HEALTHBAR.*COLOUR)
        [Ini("HEALTHBAR", "YOURCOLOUR")] public string You { get; set; } = "0xFF00FF00";
        [Ini("HEALTHBAR", "ALLYCOLOUR")] public string Ally { get; set; } = "0xFF00FF00";
        [Ini("HEALTHBAR", "ENEMYCOLOUR")] public string Enemy { get; set; } = "0xFF00FF00";
        [Ini("HEALTHBAR", "NEUTRALAGGRESSIVECOLOUR")] public string Aggressive { get; set; } = "0xFF00FF00";
        [Ini("HEALTHBAR", "NEUTRALPASSIVECOLOUR")] public string Passive { get; set; } = "0xFF00FF00";
    }

    public sealed class ManaBar
    {
        [Ini("MANABAR", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("MANABAR", "ISHEROONLY")] public bool HeroOnly { get; set; }
        [Ini("MANABAR", "HEIGHT")] public double Height { get; set; }
        [Ini("MANABAR", "ISCOLOURENABLED")] public string ColourEnabledRaw { get; set; } = ""; // пусто в INI — проверьте сериализацию
        [Ini("MANABAR", "COLOUR")] public string Colour { get; set; } = "0xFF0000FF";
    }
}