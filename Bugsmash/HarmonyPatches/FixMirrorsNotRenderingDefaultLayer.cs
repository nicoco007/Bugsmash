using HarmonyLib;

namespace Bugsmash.HarmonyPatches;

[HarmonyPatch(typeof(SettingsApplicatorSO), nameof(SettingsApplicatorSO.ApplyGraphicSettings))]
internal class FixMirrorsNotRenderingDefaultLayer
{
    public static void Postfix(SettingsApplicatorSO __instance)
    {
        foreach (var preset in __instance._mirrorRendererGraphicsSettingsPresets.presets)
        {
            if (preset.reflectLayers != 0)
            {
                preset.reflectLayers |= 1;
            }
        }
    }
}
