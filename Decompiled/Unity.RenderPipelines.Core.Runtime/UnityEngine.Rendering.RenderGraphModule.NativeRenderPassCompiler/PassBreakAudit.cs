using System.Diagnostics;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {breakPass}")]
internal readonly struct PassBreakAudit(PassBreakReason reason, int breakPass)
{
	public readonly PassBreakReason reason = PassBreakReason.NotOptimized;

	public readonly int breakPass = 0;

	public static readonly string[] BreakReasonMessages;
}
