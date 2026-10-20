using HarmonyLib;
using UnityEngine.XR.Management;

namespace Bugsmash.HarmonyPatches;

[HarmonyPatch]
internal class FixUnexpectedManufacturerName
{
    [HarmonyPatch(typeof(UnityXRHelper), nameof(UnityXRHelper.TryGetPoseOffsetForNode))]
    [HarmonyPrefix]
    public static bool Prefix(UnityXRHelper __instance)
    {
        return XRGeneralSettings.Instance.Manager.activeLoader != null && __instance._xrSystemState.hasVrFocus && __instance._xrSystemState.hasInputFocus;
    }
}
