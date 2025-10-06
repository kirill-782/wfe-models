using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация отображения урона [DAMAGEDRAW]
    /// </summary>
    public sealed class DamageDraw
    {
        [Ini("DAMAGEDRAW", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("DAMAGEDRAW", "ISHEROONLY")] public bool HeroOnly { get; set; }

        [Ini("DAMAGEDRAW", "PHYSICALCOLOUR")] public string PhysicalColour { get; set; } = "0xFFFF0000";
        [Ini("DAMAGEDRAW", "MAGICALCOLOUR")] public string MagicalColour { get; set; } = "0xFF0000FF";

        [Ini("DAMAGEDRAW", "PHYSICALOFFSET")] public int PhysicalOffset { get; set; }
        [Ini("DAMAGEDRAW", "MAGICALOFFSET")] public int MagicalOffset { get; set; }
        [Ini("DAMAGEDRAW", "HEIGHT")] public int Height { get; set; }
        [Ini("DAMAGEDRAW", "ANGLE")] public int Angle { get; set; }
        [Ini("DAMAGEDRAW", "SPEED")] public int Speed { get; set; }
        [Ini("DAMAGEDRAW", "SIZE")] public int Size { get; set; }
        [Ini("DAMAGEDRAW", "DURATION")] public int DurationSec { get; set; }

        [Ini("DAMAGEDRAW", "ISALLY")] public bool ShowForAlly { get; set; }
        [Ini("DAMAGEDRAW", "ISENEMY")] public bool ShowForEnemy { get; set; }
        [Ini("DAMAGEDRAW", "ISMY")] public bool ShowForMy { get; set; }
    }
}