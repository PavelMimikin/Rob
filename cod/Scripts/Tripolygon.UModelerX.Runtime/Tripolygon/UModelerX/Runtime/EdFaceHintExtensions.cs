using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class EdFaceHintExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool CheckHint(this EdFaceHint hint, EdFaceHint checker)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void MarkHint(this ref EdFaceHint hint, EdFaceHint marker)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool ResetHint(this ref EdFaceHint hint, EdFaceHint resetHint)
		{
			return false;
		}
	}
}
