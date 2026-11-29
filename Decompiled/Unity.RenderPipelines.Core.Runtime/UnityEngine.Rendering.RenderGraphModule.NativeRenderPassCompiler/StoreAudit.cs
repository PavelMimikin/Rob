using System.Diagnostics;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("{reason} : {passId} / MSAA {msaaReason} : {msaaPassId}")]
internal readonly struct StoreAudit(StoreReason setReason, int setPassId = -1, StoreReason setMsaaReason = StoreReason.NoMSAABuffer, int setMsaaPassId = -1)
{
	public static readonly string[] StoreReasonMessages;

	public readonly StoreReason reason = StoreReason.InvalidReason;

	public readonly int passId = 0;

	public readonly StoreReason msaaReason = StoreReason.InvalidReason;

	public readonly int msaaPassId = 0;
}
