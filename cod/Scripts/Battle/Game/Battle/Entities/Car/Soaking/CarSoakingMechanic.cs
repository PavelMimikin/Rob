using System;
using System.Collections.Generic;
using Game.Battle.EntityModel.Water;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.Entities.Car.Soaking
{
	public class CarSoakingMechanic : IDisposable
	{
		private static readonly int _shaderWetMap;

		private static readonly int _shaderGroupBoundsCenterOS;

		private static readonly int _shaderGroupBoundsSize;

		private static readonly int _shaderGroupParentTransformWorldToLocal;

		private readonly CarSoakingView _view;

		private readonly CarRendererGroupSoakingData[] _carRendererGroupSoakingDatas;

		private readonly CarSoakingModel _model;

		private readonly WorldWaterZonesClientModel _waterZonesModel;

		private readonly List<int> _carRendererGroupToUpdate;

		private NativeList<OrientedBoundingBox> _intersectingWaterZones;

		private NativeList<float> _intersectingWaterZonesMaxYWS;

		private NativeList<JobHandle> _jobHandles;

		private JobHandle _combinedJobHandle;

		private OrientedBoundingBox[] _waterZonesOrientedBoundingBoxesBuffer;

		public CarSoakingMechanic(CarSoakingView view, CarSoakingModel model, WorldWaterZonesClientModel waterZonesModel, int startWaterZonesCapacity = 16)
		{
		}

		public void Update(float dryingSpeed, float dryingSpeedMinimal, float soakingStartOffsetY, float soakingCompleteOffsetY)
		{
		}

		public void LateUpdate()
		{
		}

		private void UpdateWetTextureAndSetupForMaterials()
		{
		}

		public void Clear()
		{
		}

		public void DrawUsingGizmos()
		{
		}

		public void Dispose()
		{
		}

		private void VoxelizeRendererGroup(CarMaterialView.RendererGroup rendererGroup, Transform mainCarTransform, float wetMapVoxelSize, out int3 wetMapSize, out Bounds boundsOS)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			wetMapSize = default(int3);
			boundsOS = default(Bounds);
		}

		private Bounds GetBoundsInParentTransformObjectSpace(CarMaterialView.RendererGroup rendererGroup, Transform mainCarTransform)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private Span<OrientedBoundingBox> GetWaterZonesOrientedBoundingBoxesBuffer(int length)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<OrientedBoundingBox>);
		}
	}
}
