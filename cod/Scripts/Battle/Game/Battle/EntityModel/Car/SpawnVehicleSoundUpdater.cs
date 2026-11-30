using AK.Wwise;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.PublicId;
using Models.Models.VehicleOwner;
using UnityEngine;

namespace Game.Battle.EntityModel.Car
{
	public class SpawnVehicleSoundUpdater : IUpdater
	{
		private const long _timeDiff = 200L;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _spawnEvent;

		private readonly INow _now;

		private readonly VehicleOwnerModel _characterOwnerModel;

		private readonly PublicIdModel _publicIdModel;

		private long _last;

		public SpawnVehicleSoundUpdater(IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, Event spawnEvent, INow now, IRegisterDisposable registerDisposable, VehicleOwnerModel characterOwnerModel, PublicIdModel publicIdModel)
		{
		}

		public void Update()
		{
		}
	}
}
