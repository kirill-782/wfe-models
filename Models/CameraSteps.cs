using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация камеры [CAMERA]
    /// </summary>
    public sealed class CameraSteps
    {
        [Ini("CAMERA", "CAMERAMODIFIABLE")] public bool CameraModifiable { get; set; }
        [Ini("CAMERA", "DISTANCESTEP")] public int Distance { get; set; }
        [Ini("CAMERA", "HEIGHTSTEP")] public int Height { get; set; }
        [Ini("CAMERA", "YAWSTEP")] public int Rotation { get; set; }
        [Ini("CAMERA", "PITCHSTEP")] public int Incline { get; set; }
        [Ini("CAMERA", "FARZ")] public int FarZ { get; set; }
        [Ini("CAMERA", "FOGZ")] public int FogZ { get; set; }
    }
}