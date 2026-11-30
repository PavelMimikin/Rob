using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Utils.InstancedRendering.Data;

namespace Utils.InstancedRendering.SharedJobs
{
	[BurstCompile]
	public struct SortFrontToBackJob : IJobParallelFor
	{
		[NativeDisableParallelForRestriction]
		public NativeArray<Instance> Instances;

		[ReadOnly]
		public NativeArray<int> LODStarts;

		[ReadOnly]
		public NativeArray<int> LODCounts;

		[ReadOnly]
		public bool WriteDrawData;

		[NativeDisableParallelForRestriction]
		public NativeArray<InstanceDrawData> DrawData;

		public void Execute(int lodIndex)
		{
		}

		private void WriteSortedDrawData(int lodStart, int instancesInLodCount)
		{
		}
	}
}
