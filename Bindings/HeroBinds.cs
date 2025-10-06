using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Конфигурация привязок героев [HEROBINDS]
    /// </summary>
    public sealed class HeroBinds
    {
        [Ini("HEROBINDS", "ENABLE")] public bool Enable { get; set; }
        [Ini("HEROBINDS", "CAMERAMOVETIMEOUT")] public int CameraMoveTimeoutMs { get; set; }
        [Ini("HEROBINDS", "CAMERAMOVECONTROL")] public int CameraMoveControl { get; set; }

        // Псевдопримитивы: каждая ячейка объединяет KEY_i и MOVECAMERA_i
        public HeroBindCell Slot1 { get; set; } = new();
        public HeroBindCell Slot2 { get; set; } = new();
        public HeroBindCell Slot3 { get; set; } = new();
        public HeroBindCell Slot4 { get; set; } = new();
        public HeroBindCell Slot5 { get; set; } = new();
        public HeroBindCell Slot6 { get; set; } = new();
        public HeroBindCell Slot7 { get; set; } = new();

        // Подсказка для сериализатора: сопоставьте имена полей с парами ключей:
        // Slot1 => (KEY_1, MOVECAMERA_1), ..., Slot7 => (KEY_7, MOVECAMERA_7)
    }
}