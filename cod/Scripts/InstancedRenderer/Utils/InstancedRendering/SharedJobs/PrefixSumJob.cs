using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Utils.InstancedRendering.SharedJobs
{
	[BurstCompile]
	public struct PrefixSumJob : IJob
	{
		[ReadOnly]
		public NativeArray<int> Counts;

		[ReadOnly]
		public NativeArray<Bounds> PartitionBounds;

		[ReadOnly]
		public int PartitionCount;

		[ReadOnly]
		public int LODCount;

		[WriteOnly]
		public NativeArray<int> WriteOffsets;

		[WriteOnly]
		public NativeArray<int> LODStarts;

		[WriteOnly]
		public NativeArray<int> LODCounts;

		[WriteOnly]
		public NativeArray<Bounds> LODBounds;

		public void Execute()
		{
		}
	}
}
