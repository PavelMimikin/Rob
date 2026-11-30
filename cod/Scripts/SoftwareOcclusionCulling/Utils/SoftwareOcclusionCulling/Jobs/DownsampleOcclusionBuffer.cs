using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Utils.SoftwareOcclusionCulling.Jobs
{
	[BurstCompile]
	public struct DownsampleOcclusionBuffer : IJob
	{
		[ReadOnly]
		public NativeArray<float> OcclusionBuffer;

		[ReadOnly]
		public int OcclusionBufferWidth;

		[ReadOnly]
		public int OcclusionBufferHeight;

		[ReadOnly]
		public int OcclusionBufferDownsampledWidth;

		[WriteOnly]
		public NativeArray<float> OcclusionBufferDownsampled;

		public void Execute()
		{
		}

		private int GetPixelId(int pixelIdX, int pixelIdY)
		{
			return 0;
		}

		private int GetPixelIdDownsampled(int pixelIdX, int pixelIdY)
		{
			return 0;
		}
	}
}
