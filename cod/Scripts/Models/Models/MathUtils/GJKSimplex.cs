using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils.GJKData;
using Unity.Mathematics;

namespace Models.MathUtils
{
	public static class GJKSimplex
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static GJKSimplexData BuildData()
		{
			return default(GJKSimplexData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ClearData(ref GJKSimplexData simplex)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsSimplexBuilt([In][IsReadOnly] ref GJKSimplexData simplex)
		{
			return false;
		}

		public static void InitializeCacheForCalculations(int cacheVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> cacheVertices, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon1, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon2)
		{
		}

		public static int Reduce(int simplexVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices)
		{
			return 0;
		}

		private static int Reduce2([In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices)
		{
			return 0;
		}

		private static int Reduce3([In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices)
		{
			return 0;
		}

		private static int Reduce4([In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices)
		{
			return 0;
		}

		public static int Evolve(int simplexVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon1, [In][IsReadOnly] ref ReadOnlySpan<float3> polygon2, int indexA, int indexB)
		{
			return 0;
		}

		public static void GetSupportPointSearchDirection(int simplexVerticesCount, [In][IsReadOnly] ref Span<GJKSimplexVertexData> simplexVertices, out float searchDirectionX, out float searchDirectionY, out float searchDirectionZ)
		{
			searchDirectionX = default(float);
			searchDirectionY = default(float);
			searchDirectionZ = default(float);
		}
	}
}
