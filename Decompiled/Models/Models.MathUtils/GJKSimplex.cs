using System;
using System.Runtime.CompilerServices;
using Models.MathUtils.GJKData;
using Unity.Mathematics;

namespace Models.MathUtils;

public static class GJKSimplex
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static GJKSimplexData BuildData()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ClearData(ref GJKSimplexData simplex)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsSimplexBuilt(in GJKSimplexData simplex)
	{
		return false;
	}

	public static void InitializeCacheForCalculations(int cacheVerticesCount, in Span<GJKSimplexVertexData> cacheVertices, in ReadOnlySpan<float3> polygon1, in ReadOnlySpan<float3> polygon2)
	{
	}

	public static int Reduce(int simplexVerticesCount, in Span<GJKSimplexVertexData> simplexVertices)
	{
		return 0;
	}

	private static int Reduce2(in Span<GJKSimplexVertexData> simplexVertices)
	{
		return 0;
	}

	private static int Reduce3(in Span<GJKSimplexVertexData> simplexVertices)
	{
		return 0;
	}

	private static int Reduce4(in Span<GJKSimplexVertexData> simplexVertices)
	{
		return 0;
	}

	public static int Evolve(int simplexVerticesCount, in Span<GJKSimplexVertexData> simplexVertices, in ReadOnlySpan<float3> polygon1, in ReadOnlySpan<float3> polygon2, int indexA, int indexB)
	{
		return 0;
	}

	public static void GetSupportPointSearchDirection(int simplexVerticesCount, in Span<GJKSimplexVertexData> simplexVertices, out float searchDirectionX, out float searchDirectionY, out float searchDirectionZ)
	{
		searchDirectionX = default;
		searchDirectionY = default;
		searchDirectionZ = default;
	}
}
