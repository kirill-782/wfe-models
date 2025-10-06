namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Конфигурация привязок книги заклинаний [SMARTCAST]/[KEYBINDS] — Spellbook/Learn Ability (SA_*)
    /// </summary>
    public sealed class SpellbookBinds
    {
        public KeySmartcastCell SA_X0Y0 { get; set; } = new();
        public KeySmartcastCell SA_X1Y0 { get; set; } = new();
        public KeySmartcastCell SA_X2Y0 { get; set; } = new();
        public KeySmartcastCell SA_X3Y0 { get; set; } = new();

        public KeySmartcastCell SA_X0Y1 { get; set; } = new();
        public KeySmartcastCell SA_X1Y1 { get; set; } = new();
        public KeySmartcastCell SA_X2Y1 { get; set; } = new();
        public KeySmartcastCell SA_X3Y1 { get; set; } = new();

        public KeySmartcastCell SA_X0Y2 { get; set; } = new();
        public KeySmartcastCell SA_X1Y2 { get; set; } = new();
        public KeySmartcastCell SA_X2Y2 { get; set; } = new();
        public KeySmartcastCell SA_X3Y2 { get; set; } = new();
    }
}