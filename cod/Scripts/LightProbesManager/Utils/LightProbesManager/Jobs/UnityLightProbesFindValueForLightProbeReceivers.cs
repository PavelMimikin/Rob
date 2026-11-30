using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.Geometry;

namespace Utils.LightProbesManager.Jobs
{
	[BurstCompile]
	public struct UnityLightProbesFindValueForLightProbeReceivers : IJobParallelForTransform
	{
		[ReadOnly]
		public float MinimalDistanceSqForUpdate;

		[ReadOnly]
		public LightAndOcclusionProbeData AmbientProbeData;

		[ReadOnly]
		public NativeList<LightProbeReceiverData> LightProbeReceiverDatas;

		[ReadOnly]
		public NativeArray<OrientedBoundingBox> Rooms;

		[ReadOnly]
		public NativeArray<Plane> CameraPlanes;

		[ReadOnly]
		public bool MaterialSettingsDebugModeEnabled;

		[ReadOnly]
		public LightProbesQuery LightProbeQuery;

		[WriteOnly]
		public NativeList<LightProbeChange>.ParallelWriter LightProbeChanges;

		public void Execute(int index, TransformAccess transform)
		{
		}
	}
}
