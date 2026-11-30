using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.Utils.Extensions
{
	public static class TypeCastExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ToUnityMathVector3([In][IsReadOnly] ref Vector3 v)
		{
			return default(float3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 ToSystemVector3([In][IsReadOnly] ref float3 v)
		{
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion ToUnityMathQuaternion([In][IsReadOnly] ref Quaternion q)
		{
			return default(quaternion);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Quaternion ToSystemQuaternion([In][IsReadOnly] ref quaternion q)
		{
			return default(Quaternion);
		}
	}
}
