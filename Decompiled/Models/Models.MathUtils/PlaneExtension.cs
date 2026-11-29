using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Data.Common;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class PlaneExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PlaneData Transform(in PlaneData plane, in float4x4 transformMatrix)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Transform(in PlaneData plane, in float4x4 transformMatrix, out PlaneData result)
	{
		result = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float SignedDistance(in PlaneData plane, in float3 point)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void BuildTrianglePlane(in float3 a, in float3 b, in float3 c, out PlaneData plane)
	{
		plane = default;
	}
}
