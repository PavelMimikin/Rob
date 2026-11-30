using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Utils.LensFlareCullingSystem.Jobs
{
	[BurstCompile]
	public struct LensFlareUpdateJob : IJobParallelForTransform
	{
		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public NativeList<LensFlareData> LensFlareDatas;

		[WriteOnly]
		public NativeList<LensFlareChange>.ParallelWriter LensFlareChanges;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}
