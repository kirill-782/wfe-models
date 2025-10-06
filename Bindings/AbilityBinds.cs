namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Конфигурация привязок способностей [KEYBINDS] + [SMARTCAST] (Normal: A_*)
    /// </summary>
    public sealed class AbilityBinds
    {
        // A_X{0..3}Y{0..2}
        public KeySmartcastCell A_X0Y0 { get; set; } = new();
        public KeySmartcastCell A_X1Y0 { get; set; } = new();
        public KeySmartcastCell A_X2Y0 { get; set; } = new();
        public KeySmartcastCell A_X3Y0 { get; set; } = new();

        public KeySmartcastCell A_X0Y1 { get; set; } = new();
        public KeySmartcastCell A_X1Y1 { get; set; } = new();
        public KeySmartcastCell A_X2Y1 { get; set; } = new();
        public KeySmartcastCell A_X3Y1 { get; set; } = new();

        public KeySmartcastCell A_X0Y2 { get; set; } = new();
        public KeySmartcastCell A_X1Y2 { get; set; } = new();
        public KeySmartcastCell A_X2Y2 { get; set; } = new();
        public KeySmartcastCell A_X3Y2 { get; set; } = new();
    }
}