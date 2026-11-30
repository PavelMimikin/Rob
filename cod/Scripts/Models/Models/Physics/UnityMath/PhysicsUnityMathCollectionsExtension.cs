using System.Runtime.CompilerServices;
using Unity.Collections;

namespace Models.Physics.UnityMath
{
	public static class PhysicsUnityMathCollectionsExtension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void FreeNativeArray<T>(NativeArray<T> array) where T : struct
		{
		}
	}
}
