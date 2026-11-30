using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EBuildHintExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CheckHint(this EdBuildHint hint, EdBuildHint checker)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MarkHint(this ref EdBuildHint hint, EdBuildHint marker)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ResetHint(this ref EdBuildHint hint, EdBuildHint resetHint)
		{
		}
	}
}
