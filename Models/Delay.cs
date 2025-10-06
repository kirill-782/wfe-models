using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация задержек [DELAY]
    /// </summary>
    public sealed class Delay
    {
        [Ini("DELAY", "ISENABLED")] public bool Enabled { get; set; }
        [Ini("DELAY", "GAMESTART")] public int GameStart { get; set; }
        [Ini("DELAY", "LAN")] public int LAN { get; set; }
        [Ini("DELAY", "BATTLE.NET")] public int BattleNet { get; set; }
        [Ini("DELAY", "RMCCLICK")] public int RepeatRightMouseClickDelayMs { get; set; }
    }
}