using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EdEdgeHintExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CheckHint(this EdEdgeHint hint, EdEdgeHint checker)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MarkHint(this ref EdEdgeHint hint, EdEdgeHint marker)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool ResetHint(this ref EdEdgeHint hint, EdEdgeHint resetHint)
		{
			return false;
		}
	}
}
