using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация отображения урона [DAMAGEDRAW]
    /// </summary>
    public sealed class DamageDraw
    {
        [Ini("DAMAGEDRAW", "ISENABLED")] public bool Enabled { get; set; } = false;
        [Ini("DAMAGEDRAW", "ISHEROONLY")] public bool HeroOnly { get; set; } = false;

        [Ini("DAMAGEDRAW", "PHYSICALCOLOUR")] public string PhysicalColour { get; set; } = "0xFFFF0000";
        [Ini("DAMAGEDRAW", "MAGICALCOLOUR")] public string MagicalColour { get; set; } = "0xFF0000FF";

        [Ini("DAMAGEDRAW", "PHYSICALOFFSET")] public int PhysicalOffset { get; set; } = -100;
        [Ini("DAMAGEDRAW", "MAGICALOFFSET")] public int MagicalOffset { get; set; } = 50;
        [Ini("DAMAGEDRAW", "HEIGHT")] public int Height { get; set; } = 25;
        [Ini("DAMAGEDRAW", "ANGLE")] public int Angle { get; set; } = 90;
        [Ini("DAMAGEDRAW", "SPEED")] public int Speed { get; set; } = 100;
        [Ini("DAMAGEDRAW", "SIZE")] public int Size { get; set; } = 11;
        [Ini("DAMAGEDRAW", "DURATION")] public int DurationSec { get; set; } = 2;

        [Ini("DAMAGEDRAW", "ISALLY")] public bool ShowForAlly { get; set; } = true;
        [Ini("DAMAGEDRAW", "ISENEMY")] public bool ShowForEnemy { get; set; } = true;
        [Ini("DAMAGEDRAW", "ISMY")] public bool ShowForMy { get; set; } = true;
    }
}