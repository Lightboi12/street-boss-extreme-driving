using UnityEngine;

public static class GraphicsPreset
{
    /// 0 = low (budget phones), 1 = medium, 2 = high
    public static void Apply(int level)
    {
        QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, QualitySettings.names.Length - 1), true);
        Application.targetFrameRate = level == 0 ? 30 : 60;
        QualitySettings.shadows = level == 0 ? ShadowQuality.Disable : ShadowQuality.All;
        QualitySettings.shadowDistance = level == 0 ? 0 : level == 1 ? 40 : 90;
        QualitySettings.antiAliasing = level == 2 ? 4 : 0;
        QualitySettings.pixelLightCount = level == 0 ? 1 : level == 1 ? 2 : 4;
        QualitySettings.lodBias = level == 0 ? 0.6f : level == 1 ? 1f : 1.6f;
    }
}
