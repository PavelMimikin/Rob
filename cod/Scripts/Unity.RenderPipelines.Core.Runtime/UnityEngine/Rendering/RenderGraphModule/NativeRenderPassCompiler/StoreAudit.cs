using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("{reason} : {passId} / MSAA {msaaReason} : {msaaPassId}")]
	internal struct StoreAudit
	{
		public static readonly string[] StoreReasonMessages;

		public readonly StoreReason reason;

		public readonly int passId;

		public readonly StoreReason msaaReason;

		public readonly int msaaPassId;

		public StoreAudit(StoreReason setReason, int setPassId = -1, StoreReason setMsaaReason = StoreReason.NoMSAABuffer, int setMsaaPassId = -1)
		{
			reason = StoreReason.InvalidReason;
			passId = 0;
			msaaReason = StoreReason.InvalidReason;
			msaaPassId = 0;
		}
	}
}
