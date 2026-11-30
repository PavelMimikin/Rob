using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.InstancedRendering.SharedJobs
{
	[BurstCompile]
	public struct InstancesCullingFrustumCountingJob : IJobParallelFor
	{
		[ReadOnly]
		public float CrossFadeDistance;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public NativeArray<Plane> CameraPlanes;

		[ReadOnly]
		public NativeList<Plane> ShadowPlanes;

		[ReadOnly]
		public bool UseShadowPlanes;

		[ReadOnly]
		public float CullDistance;

		[ReadOnly]
		public float LodBias;

		[ReadOnly]
		public ReadOnly<float4> PositionsAndScales;

		[ReadOnly]
		public ReadOnly<float> LodSwitchOffsetFactors;

		[ReadOnly]
		public Bounds Bounds;

		[ReadOnly]
		public bool IsLodsWithCrossFade;

		[ReadOnly]
		public NativeArray<float> MaxVisibleDistancePerLod;

		[ReadOnly]
		public int MaxLod;

		[ReadOnly]
		public float4 GrassPrototypeRectMinMax;

		[ReadOnly]
		public NativeList<OrientedBoundingRect> DynamicRects;

		[ReadOnly]
		public int InstancePartitionSize;

		[NativeDisableParallelForRestriction]
		public NativeArray<int> Counts;

		[NativeDisableParallelForRestriction]
		public NativeArray<Bounds> PartitionBounds;

		public void Execute(int partitionIndex)
		{
		}

		private void CountVisibleInstance(int index, int baseIndex, int lodCount)
		{
		}

		private void CountInstance(int offsetIndex, Bounds bounds)
		{
		}
	}
}
