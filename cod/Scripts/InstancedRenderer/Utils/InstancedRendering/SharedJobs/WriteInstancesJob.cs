using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;
using Utils.InstancedRendering.Data;

namespace Utils.InstancedRendering.SharedJobs
{
	[BurstCompile]
	public struct WriteInstancesJob : IJobParallelFor
	{
		[ReadOnly]
		public float CrossFadeDistance;

		[ReadOnly]
		public float NearCullDistanceFadeDistance;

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
		public float ForwardPassCullDistance;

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
		public bool IsSmoothAppear;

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
		public NativeArray<int> WriteOffsets;

		[ReadOnly]
		public bool WriteVisibleInstances;

		[NativeDisableParallelForRestriction]
		public NativeArray<Instance> VisibleInstances;

		[ReadOnly]
		public bool WriteDrawData;

		[NativeDisableParallelForRestriction]
		public NativeArray<InstanceDrawData> DrawData;

		public void Execute(int partitionIndex)
		{
		}

		private void WriteVisibleInstance(int index, int baseIndex, int lodCount)
		{
		}

		private void WriteInstance(int offsetIndex, int instanceId, float distance, float lodFade)
		{
		}

		private float ApplyCullFade(float distance, float lodFade)
		{
			return 0f;
		}
	}
}
