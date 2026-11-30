using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.LightProbesManager.CustomLightProbes;

namespace Utils.LightProbesManager.Jobs.CustomLightProbes
{
	[BurstCompile]
	public struct CustomLightProbesFindValueForLightProbeReceivers : IJobParallelForTransform
	{
		[ReadOnly]
		public float MinimalDistanceSqForUpdate;

		[ReadOnly]
		public LightAndOcclusionProbeData AmbientProbeData;

		[ReadOnly]
		public NativeList<LightProbeReceiverData> LightProbeReceiverDatas;

		[ReadOnly]
		public UnsafeList<CustomLightProbesDataRuntime> CustomLightProbesDataRuntimes;

		[ReadOnly]
		public NativeArray<Plane> CameraPlanes;

		[ReadOnly]
		public bool MaterialSettingsDebugModeEnabled;

		[WriteOnly]
		public NativeParallelHashMap<int, LightProbeChange>.ParallelWriter LightProbeReceiverArrayIdToCustomLightProbeChange;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}
