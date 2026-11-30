using AK.Wwise;
using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class VehicleTrunkSoundUpdater : IUpdater
	{
		private readonly GameObject _viewSoundEmitter;

		private readonly Event _carTrunk;

		private readonly Switch _trunkOpenedSwitch;

		private readonly Switch _trunkClosedSwitch;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _vehicleId;

		private bool _isOpen;

		public VehicleTrunkSoundUpdater(GameObject viewSoundEmitter, Event carTrunk, Switch trunkOpenedSwitch, Switch trunkClosedSwitch, IBattleEntitiesModel battleEntitiesModel, int vehicleId, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsOpened()
		{
			return false;
		}
	}
}
