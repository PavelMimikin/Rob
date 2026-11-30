using Core;
using Framework.Core.Now;
using Game.Battle.Car;
using Game.Battle.Entities.Car;
using Models.Models.Car;
using Models.Models.CarSiren;
using UnityEngine;

namespace Game.Battle.EntityModel.Car
{
	public class CarSoundUpdater : LODUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly CarEngineModel _engine;

		private readonly CarModel _carModel;

		private readonly CarViewDescriptions _viewDescriptions;

		private readonly CarViewDescription _carViewDescription;

		private readonly INow _now;

		private readonly CarSirenModel _sirenModel;

		private bool _isCutoff;

		private bool _isEngineOn;

		private bool _isSirenOn;

		private long _lastSpawnVehicleTs;

		private bool _isHornOn;

		private bool _isStartingEngine;

		public CarSoundUpdater(CarEntityView view, CarModel carModel, CarClientModel carClientModel, CarViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable, CarViewDescription carViewDescription, INow now, CarSirenModel sirenModel)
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

		private void UpdateEngine()
		{
		}

		private void UpdateSiren()
		{
		}

		private void UpdateHorn()
		{
		}
	}
}
