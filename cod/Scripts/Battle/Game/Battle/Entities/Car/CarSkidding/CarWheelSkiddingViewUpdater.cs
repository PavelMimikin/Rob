using System.Collections.Generic;
using Content.Disposable;
using Core;
using Game.Battle.BurnoutSmokeVfxSpawner;
using Game.Battle.Cars;
using Game.Battle.ContactType;
using Game.Battle.Entities.Car.CarSkidding.WheelSkidding;
using Game.Battle.Entities.Car.Models;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.Car.CarSkidding
{
	public class CarWheelSkiddingViewUpdater : LODUpdater
	{
		private readonly RaycastHit[] _resultsBuffer;

		private readonly float _maxDistance;

		private readonly float _offsetSkidTrail;

		private readonly Vector3 _positionOffset;

		private readonly int _layerMask;

		private readonly Transform[] _wheelEffectSpawnPoints;

		private readonly CarClientData _clientData;

		private readonly CarWheelsModel _carWheelsModel;

		private readonly float _skidTrailLifetime;

		private readonly SkidTrailSpawner _skidTrailSpawner;

		private readonly BurnoutSmokeVfxModel _burnoutSmokeVfxModel;

		private readonly SurfaceTypeViewDescriptions _surfaceViewDescriptions;

		private readonly LightProbeReceiver _lightProbeReceiver;

		private readonly Dictionary<byte, IDisposableContent<BurnoutSmokeVfx>> _cacheBurnoutDustVfx;

		private readonly Dictionary<byte, IDisposableContent<BurnoutSmokeVfx>> _cacheBurnoutSmokeVfx;

		public CarWheelSkiddingViewUpdater(CarClientData clientData, CarWheelsModel carWheelsModel, CarEntityView view, float skidTrailLifetime, SkidTrailSpawner skidTrailSpawner, BurnoutSmokeVfxModel burnoutSmokeVfxModel, SurfaceTypeViewDescriptions surfaceViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		private void Dispose()
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void RemoveCurrentDustSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel)
		{
		}

		private void SetCurrentDustSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint)
		{
		}

		private BurnoutSmokeVfx CreateBurnoutDustVfx(byte surfaceType)
		{
			return null;
		}

		private void RemoveCurrentBurnoutSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel)
		{
		}

		private void SetCurrentBurnoutSmokeVfx(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint)
		{
		}

		private BurnoutSmokeVfx CreateBurnoutSmokeVfx(byte surfaceType)
		{
			return null;
		}

		private void UpdateWheel(CarWheelSkiddingModel carWheelSkiddingModel, CarWheelClientData carWheelClientData, Transform wheelEffectSpawnPoint)
		{
		}

		private bool GetRaycastHit(Vector3 position, out RaycastHit hit)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			hit = default(RaycastHit);
			return false;
		}
	}
}
