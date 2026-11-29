using System.Numerics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Models.Utils.Extensions;

public static class TypeCastExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float3 ToUnityMathVector3(in Vector3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 ToSystemVector3(in float3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static quaternion ToUnityMathQuaternion(in Quaternion q)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Quaternion ToSystemQuaternion(in quaternion q)
	{
		return default;
	}
}
