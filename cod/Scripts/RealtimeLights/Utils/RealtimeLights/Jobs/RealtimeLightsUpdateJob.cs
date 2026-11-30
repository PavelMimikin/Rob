using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Utils.RealtimeLights.Jobs
{
	[BurstCompile]
	public struct RealtimeLightsUpdateJob : IJobParallelForTransform
	{
		[ReadOnly]
		public bool AdditionalLightsEnabled;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public NativeList<RealtimeLightData> RealtimeLightDatas;

		[WriteOnly]
		public NativeList<RealtimeLightChange>.ParallelWriter LightChanges;

		public void Execute(int index, TransformAccess transform)
		{
		}

		private static bool ShadowsEnabled(LightShadows lightShadows)
		{
			return false;
		}
	}
}
