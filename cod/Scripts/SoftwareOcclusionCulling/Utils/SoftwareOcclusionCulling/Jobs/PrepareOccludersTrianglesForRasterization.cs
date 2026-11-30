using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct PrepareOccludersTrianglesForRasterization : IJobParallelFor
	{
		[ReadOnly]
		public float NearClip;

		[ReadOnly]
		public NativeArray<float4> FrustumPlanes;

		[ReadOnly]
		public NativeArray<Plane> Planes;

		[ReadOnly]
		public float4x4 CameraView;

		[ReadOnly]
		public float4x4 CameraProjection;

		[ReadOnly]
		public float4x4 OcclusionBufferViewport;

		[ReadOnly]
		public int2 OcclusionBufferSize;

		[ReadOnly]
		public int2 OcclusionBufferBucketSize;

		[ReadOnly]
		public NativeArray<int2> BucketsXStartEnd;

		[ReadOnly]
		public NativeArray<float3> OccluderVertices;

		[ReadOnly]
		public NativeArray<int3> OccluderIndices;

		[ReadOnly]
		public NativeArray<bool> OccluderPerformBackFaceCulling;

		[ReadOnly]
		public NativeArray<int2> ChunkIndexStartAndCount;

		[ReadOnly]
		public NativeArray<Bounds> ChunkBounds;

		[WriteOnly]
		public OcclusionBufferBucketsParallelWriters Buckets;

		public void Execute(int index)
		{
		}
	}
}
