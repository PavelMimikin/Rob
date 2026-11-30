using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.ShadowsCullingSystem.Jobs
{
	[BurstCompile]
	public struct CullShadowsByDistanceToCamera : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Bounds> RenderersBounds;

		[ReadOnly]
		public NativeArray<ShadowCastingMode> RenderersDefaultCastingMode;

		[ReadOnly]
		public NativeArray<ShadowCastingMode> RenderersCurrentCastingMode;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public float ShadowsCullDistanceSq;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToEnable;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToDisable;

		public void Execute(int index)
		{
		}
	}
}
