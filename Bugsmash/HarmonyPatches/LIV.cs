using HarmonyLib;
using Microsoft.Win32;
using UnityEngine;

namespace Bugsmash.HarmonyPatches;

[HarmonyPatch]
internal class FixLivInit
{
    private static Transform? dummy;

    [HarmonyPatch(typeof(LivStaticWrapper), nameof(LivStaticWrapper.Init))]
    [HarmonyPrefix]
    public static bool ShouldInit()
    {
        using RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\LIV.App");

        return key != null;
    }

    [HarmonyPatch(typeof(LivStaticWrapper), nameof(LivStaticWrapper.GetLivStage))]
    [HarmonyPostfix]
    public static void GetLivStageFallback(ref Transform __result)
    {
        if (__result == null)
        {
            if (dummy == null)
            {
                GameObject gameObject = new("LivDummyParent");
                Object.DontDestroyOnLoad(gameObject);
                dummy = gameObject.transform;
            }

            __result = dummy;
        }
    }
}
