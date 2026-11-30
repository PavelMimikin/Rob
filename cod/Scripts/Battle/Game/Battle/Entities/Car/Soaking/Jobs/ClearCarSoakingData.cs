using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Game.Battle.Entities.Car.Soaking.Jobs
{
	[BurstCompile]
	public struct ClearCarSoakingData : IJob
	{
		[WriteOnly]
		public NativeArray<byte> WetMapPixelData;

		[WriteOnly]
		public NativeArray<float> WetMapWeightData;

		[WriteOnly]
		public NativeArray<float> WetMapWeightSum;

		public void Execute()
		{
		}
	}
}
