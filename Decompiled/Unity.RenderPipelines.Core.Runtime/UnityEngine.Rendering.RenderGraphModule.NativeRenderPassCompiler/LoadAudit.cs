using System.Diagnostics;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId}")]
internal readonly struct LoadAudit(LoadReason setReason, int setPassId = -1)
{
	public static readonly string[] LoadReasonMessages;

	public readonly LoadReason reason = LoadReason.InvalidReason;

	public readonly int passId = 0;
}
