using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.Physics.Utils.Terrain
{
	public static class TerrainInternalEdgeExtensions
	{
		public static bool ResolveInternalEdgeForContact([In][IsReadOnly] ref Span<float3> triangleInWorldSpace, [In][IsReadOnly] ref float3 triangleNormalInWorldSpace, [In][IsReadOnly] ref Span<float> triangleEdgeAngles, ref float3 worldPositionOnB, ref float3 worldNormalOnB, ref float distance)
		{
			return false;
		}

		private static bool ClampNormal([In][IsReadOnly] ref float3 edge, [In][IsReadOnly] ref float3 triangleNormal, [In][IsReadOnly] ref float3 worldNormalOnB, float edgeAngle, out float3 clampedWorldNormalOnB)
		{
			clampedWorldNormalOnB = default(float3);
			return false;
		}
	}
}
