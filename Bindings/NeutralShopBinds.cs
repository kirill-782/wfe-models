namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Конфигурация привязок нейтральных магазинов [SMARTCAST]/[KEYBINDS] — Neutral/Shops (NS_*)
    /// </summary>
    public sealed class NeutralShopBinds
    {
        public KeySmartcastCell NS_X0Y0 { get; set; } = new();
        public KeySmartcastCell NS_X1Y0 { get; set; } = new();
        public KeySmartcastCell NS_X2Y0 { get; set; } = new();
        public KeySmartcastCell NS_X3Y0 { get; set; } = new();

        public KeySmartcastCell NS_X0Y1 { get; set; } = new();
        public KeySmartcastCell NS_X1Y1 { get; set; } = new();
        public KeySmartcastCell NS_X2Y1 { get; set; } = new();
        public KeySmartcastCell NS_X3Y1 { get; set; } = new();

        public KeySmartcastCell NS_X0Y2 { get; set; } = new();
        public KeySmartcastCell NS_X1Y2 { get; set; } = new();
        public KeySmartcastCell NS_X2Y2 { get; set; } = new();
        public KeySmartcastCell NS_X3Y2 { get; set; } = new();
    }
}