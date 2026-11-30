using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.Water;
using Game.Battle.LocationEffects;
using Models.Models.Fire;
using Models.Models.PhysicsScene;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerShotsModelUpdater : IUpdater
	{
		private readonly ClientImmunePopupModel _immuneModel;

		private readonly PlayerClientModel _clientModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationHitsModel _locationHitsModel;

		private readonly TimeModel _timeModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly FireModel _fireModel;

		private readonly WorldWaterZonesClientModel _waterZonesModel;

		private bool _wasFiring;

		public PlayerShotsModelUpdater(PlayerClientModel clientModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, TimeModel timeModel, PhysicsSceneModel physicsSceneModel, FireModel fireModel)
		{
		}

		public void Update()
		{
		}

		private bool IsPointUnderWater([In][IsReadOnly] ref Vector3 point)
		{
			return false;
		}
	}
}
