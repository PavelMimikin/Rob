using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EdLoopHintExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CheckHint(this EdLoopHint hint, EdLoopHint checker)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MarkHint(this ref EdLoopHint hint, EdLoopHint marker)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool ResetHint(this ref EdLoopHint hint, EdLoopHint resetHint)
		{
			return false;
		}
	}
}
