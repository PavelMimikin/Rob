using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct CullOccludeesWithOcclusionBuffer : IJobParallelFor
	{
		[ReadOnly]
		public float AlwaysShowRenderersInRadius;

		[ReadOnly]
		public NativeArray<Plane> CameraPlanes;

		[ReadOnly]
		public NativeArray<OcclusionObject> Occludees;

		[ReadOnly]
		public float4x4 CameraViewProjection;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public float FarClipPlane;

		[ReadOnly]
		public float NearClipPlane;

		[ReadOnly]
		public NativeArray<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode;

		[ReadOnly]
		public float CameraFieldOfView;

		[ReadOnly]
		public float OrdinaryObjectsCullScreenSize;

		[ReadOnly]
		public float OrdinaryObjectsCullScreenSizeMinDistance;

		[ReadOnly]
		public float HidingObjectsCullScreenSize;

		[ReadOnly]
		public float HidingObjectsCullScreenSizeMinDistance;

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

		[ReadOnly]
		public NativeArray<bool> RenderersVisible;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToEnable;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToDisable;

		public void Execute(int index)
		{
		}
	}
}
