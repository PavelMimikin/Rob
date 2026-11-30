using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.References;
using UnityEngine;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehiclePingMarkerCollidersRegistrationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PingMarkerCollidersModel _pingMarkerCollidersModel;

		private readonly HashSet<Collider> _vehicleColliders;

		private readonly int _serverId;

		private readonly PingMarkTypeDescription _pingMarkTypeDescription;

		private bool _needRegisterColliders;

		public VehiclePingMarkerCollidersRegistrationUpdater(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, HashSet<Collider> vehicleColliders, int serverId, PingMarkTypeDescription pingMarkTypeDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool GetNeedRegisterColliders(PlayerEntityModel player)
		{
			return false;
		}

		private void RegisterColliders()
		{
		}

		private void UnregisterColliders()
		{
		}
	}
}
