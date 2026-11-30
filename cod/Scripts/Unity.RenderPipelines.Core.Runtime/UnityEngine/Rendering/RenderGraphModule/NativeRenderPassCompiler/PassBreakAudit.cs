using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	[IsReadOnly]
	[DebuggerDisplay("{reason} : {breakPass}")]
	internal struct PassBreakAudit
	{
		public readonly PassBreakReason reason;

		public readonly int breakPass;

		public static readonly string[] BreakReasonMessages;

		public PassBreakAudit(PassBreakReason reason, int breakPass)
		{
			this.reason = PassBreakReason.NotOptimized;
			this.breakPass = 0;
		}
	}
}
