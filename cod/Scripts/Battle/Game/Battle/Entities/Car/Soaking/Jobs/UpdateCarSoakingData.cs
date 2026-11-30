using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Utils.Geometry;

namespace Game.Battle.Entities.Car.Soaking.Jobs
{
	[BurstCompile]
	public struct UpdateCarSoakingData : IJob
	{
		[ReadOnly]
		public NativeArray<float3> WaterTestPositionsOS;

		[ReadOnly]
		public float4x4 GroupLocalToWorldMatrix;

		[ReadOnly]
		public NativeList<OrientedBoundingBox> IntersectingWaterZones;

		[ReadOnly]
		public NativeList<float> IntersectingWaterZonesMaxYWS;

		[ReadOnly]
		public float DryingSpeed;

		[ReadOnly]
		public float DryingSpeedMinimal;

		[ReadOnly]
		public float SoakingStartOffsetY;

		[ReadOnly]
		public float SoakingCompleteOffsetY;

		[ReadOnly]
		public float DeltaTime;

		[ReadOnly]
		public float RenderBoundsMinPositionYWS;

		[ReadOnly]
		public float RenderBoundsSizeY;

		[WriteOnly]
		public NativeArray<float> WetMapWeightSum;

		[WriteOnly]
		public NativeArray<byte> WetMapPixelData;

		public NativeArray<float> WetMapWeightData;

		public void Execute()
		{
		}

		private static float MoveTowards(float current, float target, float maxDelta)
		{
			return 0f;
		}

		private static bool IsPointAboveWaterZone([In][IsReadOnly] ref OrientedBoundingBox obb, float3 point)
		{
			return false;
		}
	}
}
