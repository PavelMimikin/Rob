using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct CullOccludeesShadowsWithOcclusionBuffer : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Plane> ShadowCameraPlanes;

		[ReadOnly]
		public NativeArray<Plane> CameraPlanes;

		[ReadOnly]
		public NativeArray<OcclusionObject> Occludees;

		[ReadOnly]
		public NativeArray<Bounds> OccludeesBounds;

		[ReadOnly]
		public NativeArray<bool> RenderersShadowVisible;

		[ReadOnly]
		public float4x4 CameraViewProjection;

		[ReadOnly]
		public float FarClipPlane;

		[ReadOnly]
		public float NearClipPlane;

		[ReadOnly]
		public int2 OcclusionBufferSize0;

		[ReadOnly]
		public float2 OcclusionViewportSize0;

		[ReadOnly]
		public NativeArray<float> OcclusionBuffer0;

		[ReadOnly]
		public int2 OcclusionBufferSize1;

		[ReadOnly]
		public float2 OcclusionViewportSize1;

		[ReadOnly]
		public NativeArray<float> OcclusionBuffer1;

		[ReadOnly]
		public int2 OcclusionBufferSize2;

		[ReadOnly]
		public float2 OcclusionViewportSize2;

		[ReadOnly]
		public NativeArray<float> OcclusionBuffer2;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToEnableShadows;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToDisableShadows;

		public void Execute(int index)
		{
		}
	}
}
