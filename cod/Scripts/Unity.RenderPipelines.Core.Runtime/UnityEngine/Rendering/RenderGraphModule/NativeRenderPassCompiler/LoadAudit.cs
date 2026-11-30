using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("{reason} : {passId}")]
	internal struct LoadAudit
	{
		public static readonly string[] LoadReasonMessages;

		public readonly LoadReason reason;

		public readonly int passId;

		public LoadAudit(LoadReason setReason, int setPassId = -1)
		{
			reason = LoadReason.InvalidReason;
			passId = 0;
		}
	}
}
