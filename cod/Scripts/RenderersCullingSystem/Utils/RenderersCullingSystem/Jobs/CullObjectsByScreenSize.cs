using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Utils.RenderersCullingSystem.Jobs
{
	[BurstCompile]
	public struct CullObjectsByScreenSize : IJobParallelFor
	{
		[ReadOnly]
		public float CameraFieldOfView;

		[ReadOnly]
		public float2 CameraPositionXZ;

		[ReadOnly]
		public float CullScreenSizeMinDistance;

		[ReadOnly]
		public float CullScreenSize;

		[ReadOnly]
		public NativeArray<float> RenderersSize;

		[ReadOnly]
		public NativeArray<float2> RenderersPositionXZ;

		public NativeArray<bool> RenderersCulled;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToEnable;

		[WriteOnly]
		public NativeList<int>.ParallelWriter RenderersToDisable;

		public void Execute(int index)
		{
		}
	}
}
