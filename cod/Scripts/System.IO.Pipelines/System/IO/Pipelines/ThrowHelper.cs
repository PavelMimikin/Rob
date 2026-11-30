using System.Runtime.CompilerServices;

namespace System.IO.Pipelines
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ThrowHelper
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public static NotSupportedException CreateNotSupportedException_UnflushedBytes()
		{
			return null;
		}
	}
}
