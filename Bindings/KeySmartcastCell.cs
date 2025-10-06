namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Ячейка бинда способности/предмета: объединяет клавишу из [KEYBINDS] и флаг из [SMARTCAST] (одна позиция).
    /// </summary>
    public sealed class KeySmartcastCell
    {
        public bool Smartcast { get; set; }
        public string Key { get; set; } = "";
    }
}