using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Jobs;

namespace Bugsmash.HarmonyPatches;

/// <summary>
/// This patch ensures <see cref="TubeBloomPrePassLightCollisionEffect.EffectTransform"/> is at least set to some dummy value so Unity doesn't complain about <see langword="null" /> references being added to <see cref="TransformAccessArray"/>.
/// </summary>
[HarmonyPatch]
internal static class FixTransformAccessArrayErrors
{
    [HarmonyPatch(typeof(TubeBloomPrePassLightCollisionEffectUpdater), nameof(TubeBloomPrePassLightCollisionEffectUpdater.Add))]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Add(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        return new CodeMatcher(instructions, generator)
            .Start()
            .DeclareLocal(typeof(Transform), out LocalBuilder effectTransformLocal)
            .Insert(new CodeInstruction(OpCodes.Ldarg_0), new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(typeof(FixTransformAccessArrayErrors), nameof(GetEffectTransformSafe))), new CodeInstruction(OpCodes.Stloc, effectTransformLocal))
            .MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Callvirt, AccessTools.DeclaredPropertyGetter(typeof(TubeBloomPrePassLightCollisionEffect), nameof(TubeBloomPrePassLightCollisionEffect.EffectTransform))))
            .Repeat(cm => cm.SetAndAdvance(OpCodes.Ldloc, effectTransformLocal).RemoveInstruction())
            .Instructions();
    }

    // Doing the same thing as the safe check for HitPointTransform
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Transform GetEffectTransformSafe(TubeBloomPrePassLightCollisionEffect self)
    {
        Transform transform = self.EffectTransform;

        if (transform == null)
        {
            transform = new GameObject("FakeEffectTransform").transform;
        }

        return transform;
    }
}
