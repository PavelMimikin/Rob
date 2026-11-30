using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Utils.SoftwareOcclusionCulling.Data
{
	public struct OccluderTriangleRasterizationData : IComparable<OccluderTriangleRasterizationData>
	{
		public const int SubpixelScale = 65536;

		public int2 PositionSubpixel0;

		public int2 PositionSubpixel1;

		public int2 PositionSubpixel2;

		public int MinX;

		public int MaxX;

		public int MinY;

		public int MaxY;

		public float3 InverseDepthWeights;

		public float2 InverseDepthSteps;

		public float SortDepth;

		public static bool TryCreate(float2 positionVpsPixels0, float2 positionVpsPixels1, float2 positionVpsPixels2, int minX, int maxX, int minY, int maxY, float3 depths, out OccluderTriangleRasterizationData data)
		{
			data = default(OccluderTriangleRasterizationData);
			return false;
		}

		public int CompareTo(OccluderTriangleRasterizationData other)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static long EvaluateEdge(int2 start, int2 end, int2 sample)
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static long GetEdgeStepX(int2 start, int2 end)
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static long GetEdgeStepY(int2 start, int2 end)
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float EvaluateInverseDepth(long edge01, long edge12, long edge20, float3 inverseDepthWeights)
		{
			return 0f;
		}
	}
}
