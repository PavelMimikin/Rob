using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EdVertexHintExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CheckHint(this EdVertexHint hint, EdVertexHint checker)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MarkHint(this ref EdVertexHint hint, EdVertexHint marker)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool ResetHint(this ref EdVertexHint hint, EdVertexHint resetHint)
		{
			return false;
		}
	}
}
