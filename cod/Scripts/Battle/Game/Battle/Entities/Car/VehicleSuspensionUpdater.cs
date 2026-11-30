using AK.Wwise;
using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class VehicleSuspensionUpdater : IUpdater
	{
		private readonly VehicleSuspensionLimitCollisionModel _suspensionLimitCollisionModel;

		private readonly Event _vehicleSuspension;

		private readonly GameObject _soundEmitter;

		private bool _isHit;

		public VehicleSuspensionUpdater(VehicleSuspensionLimitCollisionModel suspensionLimitCollisionModel, Event vehicleSuspension, GameObject soundEmitter)
		{
		}

		public void Update()
		{
		}
	}
}
