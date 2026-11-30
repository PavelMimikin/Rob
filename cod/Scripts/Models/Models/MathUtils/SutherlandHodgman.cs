using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class SutherlandHodgman
	{
		public static int Clip([In][IsReadOnly] ref float3 clippingPlaneNormal, float clippingPlaneDistance, [In][IsReadOnly] ref Span<float3> clippingPolygon, int clippingPolygonVertexCount, [In][IsReadOnly] ref Span<float3> result)
		{
			return 0;
		}
	}
}
