using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine.Rendering.Universal;

namespace Bugsmash.HarmonyPatches;

[HarmonyPatch(typeof(MirrorRendererSO), nameof(MirrorRendererSO.RenderMirror))]
internal class FixMirrorRendererAllocation
{
    private static readonly ConstructorInfo singleCameraRequestConstructor = AccessTools.DeclaredConstructor(typeof(UniversalRenderPipeline.SingleCameraRequest));
    private static readonly FieldInfo singleCameraRequestField = AccessTools.DeclaredField(typeof(FixMirrorRendererAllocation), nameof(singleCameraRequest));

    private static readonly UniversalRenderPipeline.SingleCameraRequest singleCameraRequest = new();

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            .MatchForward(false, new CodeMatch(OpCodes.Newobj, singleCameraRequestConstructor))
            .SetAndAdvance(OpCodes.Ldsfld, singleCameraRequestField)
            .Instructions();
    }
}
