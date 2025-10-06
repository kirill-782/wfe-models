namespace IrinaBot.WfeService.Bindings
{
    /// <summary>
    /// Ячейка бинда героя: объединяет KEY_i и MOVECAMERA_i из [HEROBINDS].
    /// </summary>
    public sealed class HeroBindCell
    {
        public string Key { get; set; } = "";
        public bool MoveCamera { get; set; }
    }
}