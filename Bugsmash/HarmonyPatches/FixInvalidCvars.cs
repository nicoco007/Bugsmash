using HarmonyLib;
using System;

namespace Bugsmash.HarmonyPatches;

[HarmonyPatch]
internal class FixInvalidCvars
{
    [HarmonyPatch(typeof(TerminalController), nameof(TerminalController.IsCommandClass))]
    [HarmonyPrefix]
    public static bool IsCommandClass(Type type)
    {
        return type != typeof(CvarBoolCommand) && type != typeof(CvarIntCommand) && type != typeof(CvarFloatCommand);
    }
}
