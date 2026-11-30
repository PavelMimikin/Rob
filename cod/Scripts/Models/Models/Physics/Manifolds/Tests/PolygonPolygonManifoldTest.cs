using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Data.Common;
using Models.Physics.Utils;
using Unity.Mathematics;

namespace Models.Physics.Manifolds.Tests
{
	public static class PolygonPolygonManifoldTest
	{
		public const int MaxContactsCount = 4;

		public static int Test(int vertexCount1, [In][IsReadOnly] ref Span<float3> vertices1, [In][IsReadOnly] ref PlaneData plane1, [In][IsReadOnly] ref float4x4 transformMatrix1, int vertexCount2, [In][IsReadOnly] ref Span<float3> vertices2, [In][IsReadOnly] ref PlaneData plane2, [In][IsReadOnly] ref float4x4 transformMatrix2, int maxContactsCount, bool inverted, [In][IsReadOnly] ref Span<float3> clippingPolygonCache, [In][IsReadOnly] ref Span<ManifoldPointLite> manifolds)
		{
			return 0;
		}
	}
}
