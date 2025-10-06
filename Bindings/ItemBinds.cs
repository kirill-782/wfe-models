namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Конфигурация привязок предметов [KEYBINDS] + [SMARTCAST] (Items: I_*)
    /// </summary>
    public sealed class ItemBinds
    {
        // I_X{0..1}Y{0..2}
        public KeySmartcastCell I_X0Y0 { get; set; } = new();
        public KeySmartcastCell I_X1Y0 { get; set; } = new();

        public KeySmartcastCell I_X0Y1 { get; set; } = new();
        public KeySmartcastCell I_X1Y1 { get; set; } = new();

        public KeySmartcastCell I_X0Y2 { get; set; } = new();
        public KeySmartcastCell I_X1Y2 { get; set; } = new();
    }
}