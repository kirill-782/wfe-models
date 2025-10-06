using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация индикаторов [INDICATORS]
    /// </summary>
    public sealed class Indicators
    {
        [Ini("INDICATORS", "ISCOLOURENABLED")] public bool ColourEnabled { get; set; } = false;
        [Ini("INDICATORS", "ATTACKCOLOUR")] public string Attack { get; set; } = "0xFF00FFFF";
        [Ini("INDICATORS", "SPELLAOECOLOUR")] public string SpellAOE { get; set; } = "0xFF00FFFF";
        [Ini("INDICATORS", "SIGHTRADIUSCOLOUR")] public string SightRadius { get; set; } = "0xFF00FFFF";
    }
}