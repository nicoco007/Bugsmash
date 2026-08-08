using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Bugsmash.HarmonyPatches;

/// <summary>
/// This patch fixes allocation inside <see cref="MainEffectPreRenderPass.RecordRenderGraph"/> caused by <see cref="ObservableVariableSO{T}.value"/>'s setter boxing the value before passing to <see cref="object.Equals(object)"/>.
/// </summary>
[HarmonyPatch(typeof(ObservableVariableSO<bool>), nameof(ObservableVariableSO<bool>.value), MethodType.Setter)]
internal class FixObservableValueAllocation
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            .MatchForward(false, new CodeMatch(OpCodes.Box), new CodeMatch(OpCodes.Constrained), new CodeMatch(OpCodes.Callvirt))
            .RemoveInstruction()
            .Advance(1)
            .SetOperandAndAdvance(AccessTools.DeclaredMethod(typeof(IEquatable<bool>), nameof(IEquatable<bool>.Equals)))
            .Instructions();
    }
}
