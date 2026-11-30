using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.Entities.Car.Soaking
{
	public class CarRendererGroupSoakingData
	{
		private NativeArray<byte> _wetMapPixelData;

		private NativeArray<float> _wetMapWeightData;

		private NativeArray<float> _wetMapWeightSum;

		private NativeArray<float3> _waterTestPositionsOS;

		public readonly Texture3D WetMap;

		[CompilerGenerated]
		private readonly Bounds _003CBoundsOS_003Ek__BackingField;

		public Bounds BoundsOS
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CBoundsOS_003Ek__BackingField;
			}
		}

		public bool IsCompletelyDry
		{
			get
			{
				return false;
			}
		}

		public CarRendererGroupSoakingData(float wetMapVoxelSize, int3 wetMapSize, Bounds boundsOS)
		{
		}

		public JobHandle ScheduleUpdate(Transform groupParentTransform, NativeList<OrientedBoundingBox> intersectingWaterZones, NativeList<float> intersectingWaterZonesMaxYWS, float dryingSpeed, float dryingSpeedMinimal, float soakingStartOffsetY, float soakingCompleteOffsetY)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void ApplyChangesToWetMap()
		{
		}

		public JobHandle ScheduleClear()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void Dispose(JobHandle jobHandle)
		{
		}

		public void DrawUsingGizmos(Transform groupParentTransform)
		{
		}

		private void CalculateWetMapPositionData(float wetMapVoxelSize, int3 wetMapSize)
		{
		}
	}
}
