using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem.Jobs
{
	[BurstCompile]
	public struct ReflectionProbesUpdateJob : IJobParallelForTransform
	{
		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public NativeList<ReflectionProbesData> ReflectionProbesDatas;

		[WriteOnly]
		public NativeList<ReflectionProbeChange>.ParallelWriter ReflectionProbesChanges;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}
