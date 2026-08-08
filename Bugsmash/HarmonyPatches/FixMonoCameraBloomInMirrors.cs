using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Bugsmash.HarmonyPatches;

/// <summary>
/// This patch temporarily fixes the mirror renderer not rendering properly in non-stereo cameras. I don't know why this works.
/// </summary>
[HarmonyPatch(typeof(UniversalRendererData), "Create")]
internal static class FixMonoCameraBloomInMirrors
{
    public static void Prefix(UniversalRendererData __instance)
    {
        if (__instance.name == "RenderPipelineAsset_MirrorRenderer")
        {
            __instance.rendererFeatures.Insert(__instance.rendererFeatures.FindIndex(f => f is BloomPrePassRendererFeature) + 1, ScriptableObject.CreateInstance<MainEffectRendererFeature>());
        }
    }
}
