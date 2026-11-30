using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Utils.RenderersCullingSystem.Jobs
{
	[BurstCompile]
	public struct CullObjectsBySizeAtDistance : IJobParallelFor
	{
		[ReadOnly]
		public float2 CameraPositionXZ;

		[ReadOnly]
		public float2 CullDistanceStartEnd;

		[ReadOnly]
		public float2 CullSizeMinMax;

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

		private static float InverseLerp(float a, float b, float value)
		{
			return 0f;
		}
	}
}
