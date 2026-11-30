using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Utils.InstancedRendering.SharedJobs
{
	[BurstCompile]
	public struct ClearCountsJob : IJobParallelFor
	{
		[WriteOnly]
		public NativeArray<int> Values;

		public void Execute(int index)
		{
		}
	}
}
