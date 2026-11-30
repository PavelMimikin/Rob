using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct RasterizeOccludersToOcclusionBufferBucket : IJob
	{
		[IsReadOnly]
		private struct EdgeSteps
		{
			public readonly long X;

			public readonly long Y;

			public readonly long MinimumCoverageOffset;

			public readonly long MaximumCoverageOffset;

			public readonly bool IsTopLeft;

			public EdgeSteps(int2 start, int2 end)
			{
				X = 0L;
				Y = 0L;
				MinimumCoverageOffset = 0L;
				MaximumCoverageOffset = 0L;
				IsTopLeft = false;
			}
		}

		private const float _fullyCoveredInverseDepthBias = 0.999999f;

		[ReadOnly]
		public float FarClipPlane;

		[ReadOnly]
		public int OcclusionBufferBucketOffsetY;

		[ReadOnly]
		public int OcclusionBufferBucketWidth;

		[ReadOnly]
		public NativeList<OccluderTriangleRasterizationData> OccludersTriangleRasterizationDatasBucket;

		public NativeArray<float> OcclusionBufferBucket;

		public NativeArray<int> OcclusionBufferMaskBucket;

		public void Execute()
		{
		}

		private void ProcessTriangle(OccluderTriangleRasterizationData data)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float EvaluateInverseDepth(long edge01, long edge12, long edge20, float3 inverseDepthWeights)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetMinimumInverseDepth(float inverseDepth, float inverseDepthStepX, float inverseDepthStepY)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static float GetMinimumMissingInverseDepth(int currentMask, float inverseDepth, float inverseDepthStepX, float inverseDepthStepY)
		{
			return 0f;
		}

		private void FinalizePixels()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static long EvaluateEdge(int2 start, int2 end, int2 sample)
		{
			return 0L;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsTopLeftEdge(int2 start, int2 end)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsInsideEdge(long value, bool isTopLeft)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsAllBitsSet(int n)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void SetBit(ref int target, int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsBitSet(ref int target, int id)
		{
			return false;
		}
	}
}
