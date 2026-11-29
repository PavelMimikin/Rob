using System;
using Unity.Mathematics;

namespace Models.Physics.Utils.Terrain;

public static class TerrainInternalEdgeExtensions
{
	public static bool ResolveInternalEdgeForContact(in Span<float3> triangleInWorldSpace, in float3 triangleNormalInWorldSpace, in Span<float> triangleEdgeAngles, ref float3 worldPositionOnB, ref float3 worldNormalOnB, ref float distance)
	{
		return false;
	}

	private static bool ClampNormal(in float3 edge, in float3 triangleNormal, in float3 worldNormalOnB, float edgeAngle, out float3 clampedWorldNormalOnB)
	{
		clampedWorldNormalOnB = default;
		return false;
	}
}
