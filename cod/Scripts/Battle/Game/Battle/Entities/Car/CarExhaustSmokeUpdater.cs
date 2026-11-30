using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Game.Battle.Car;
using Game.Battle.Cars;
using Game.Battle.EntityModel.Car;
using Models.Models.VehicleSeats;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarExhaustSmokeUpdater : LODUpdater
	{
		private readonly PooledLoadedComponentContent<ExhaustSmokeVfx> _exhaustSmokeVfxContent;

		private readonly ExhaustSmokeVfxSpawner _exhaustSmokeVfxSpawner;

		private readonly Transform _exhaustEffectSpawnPoint;

		private readonly CarEngineModel _engineModel;

		private readonly VehicleSeatsModel _carSeatsModel;

		private IDisposableContent<ExhaustSmokeVfx> _currentExhaustSmokeVfx;

		private bool _isExhaustStarted;

		public CarExhaustSmokeUpdater(CarViewDescription carViewDescription, ExhaustSmokeVfxSpawner exhaustSmokeVfxSpawner, Transform exhaustEffectSpawnPoint, CarEngineModel engineModel, VehicleSeatsModel carSeatsModel, IRegisterDisposable registerDisposable)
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

		private bool NeedStart()
		{
			return false;
		}
	}
}
