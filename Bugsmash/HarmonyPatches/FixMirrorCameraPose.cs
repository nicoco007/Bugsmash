using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Bugsmash.HarmonyPatches;

/// <summary>
/// This patch fixes the wrong math used to calculate the position of the mirrored camera (mirrored across the reflection plane).
/// </summary>
[HarmonyPatch]
internal class FixMirrorCameraPose
{
    [HarmonyPatch(typeof(MirrorRendererSO), nameof(MirrorRendererSO.RenderMirror))]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> RenderMirrorTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            // _mirrorCamera.worldToCameraMatrix.GetPosition()
            .MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldfld), new CodeMatch(OpCodes.Callvirt), new CodeMatch(OpCodes.Stloc_S), new CodeMatch(OpCodes.Ldloca_S), new CodeMatch(OpCodes.Call))
            .SetAndAdvance(OpCodes.Ldarg_1, null)
            .SetAndAdvance(OpCodes.Ldarg_S, 5)
            .SetAndAdvance(OpCodes.Ldarg_S, 6)
            .SetAndAdvance(OpCodes.Call, AccessTools.DeclaredMethod(typeof(FixMirrorCameraPose), nameof(GetPosition)))
            .RemoveInstructions(2)
            // _mirrorCamera.worldToCameraMatrix.rotation
            .MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldfld), new CodeMatch(OpCodes.Callvirt), new CodeMatch(OpCodes.Stloc_S), new CodeMatch(OpCodes.Ldloca_S), new CodeMatch(OpCodes.Call))
            .SetAndAdvance(OpCodes.Ldarg_2, null)
            .SetAndAdvance(OpCodes.Ldarg_S, 6)
            .SetAndAdvance(OpCodes.Call, AccessTools.DeclaredMethod(typeof(FixMirrorCameraPose), nameof(GetRotation)))
            .RemoveInstructions(3)
            .Instructions();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector3 GetPosition(Vector3 camPosition, Vector3 reflectionPlanePos, Vector3 reflectionPlaneNormal)
    {
        Vector3 v = camPosition - reflectionPlanePos;
        float dist = Vector3.Dot(v, reflectionPlaneNormal);
        return camPosition - 2f * dist * reflectionPlaneNormal;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Quaternion GetRotation(Quaternion camRotation, Vector3 reflectionPlaneNormal) => Quaternion.LookRotation(Vector3.Reflect(camRotation * Vector3.forward, reflectionPlaneNormal), Vector3.Reflect(camRotation * Vector3.up, reflectionPlaneNormal));
}
