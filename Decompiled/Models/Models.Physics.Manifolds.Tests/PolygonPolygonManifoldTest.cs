using System;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests;

public static class PolygonPolygonManifoldTest
{
	public const int MaxContactsCount = 4;

	public static int Test(int vertexCount1, in Span<float3> vertices1, in PlaneData plane1, in float4x4 transformMatrix1, int vertexCount2, in Span<float3> vertices2, in PlaneData plane2, in float4x4 transformMatrix2, int maxContactsCount, bool inverted, in Span<float3> clippingPolygonCache, in Span<ManifoldPointLite> manifolds)
	{
		return 0;
	}
}
