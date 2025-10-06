using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация камеры [CAMERA]
    /// </summary>
    public sealed class CameraSteps
    {
        [Ini("CAMERA", "CAMERAMODIFIABLE")] public bool CameraModifiable { get; set; } = false;
        [Ini("CAMERA", "DISTANCESTEP")] public int Distance { get; set; } = 50;
        [Ini("CAMERA", "HEIGHTSTEP")] public int Height { get; set; } = 50;
        [Ini("CAMERA", "YAWSTEP")] public int Rotation { get; set; } = 10;
        [Ini("CAMERA", "PITCHSTEP")] public int Incline { get; set; } = 10;
        [Ini("CAMERA", "FARZ")] public int FarZ { get; set; } = 5000;
        [Ini("CAMERA", "FOGZ")] public int FogZ { get; set; } = 5000;
    }
}