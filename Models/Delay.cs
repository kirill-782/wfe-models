using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация задержек [DELAY]
    /// </summary>
    public sealed class Delay
    {
        [Ini("DELAY", "ISENABLED")] public bool Enabled { get; set; } = false;
        [Ini("DELAY", "GAMESTART")] public int GameStart { get; set; } = 6;
        [Ini("DELAY", "LAN")] public int LAN { get; set; } = 100;
        [Ini("DELAY", "BATTLE.NET")] public int BattleNet { get; set; } = 250;
        [Ini("DELAY", "RMCCLICK")] public int RepeatRightMouseClickDelayMs { get; set; } = 5;
    }
}