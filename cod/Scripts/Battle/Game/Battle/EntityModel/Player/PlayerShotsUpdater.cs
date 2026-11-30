using ClientCore.Time;
using Core.Updater;
using Models.Models.Fire;
using Models.Models.ShotArgs;
using Models.Models.ShotResultModel;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerShotsUpdater : IUpdater
	{
		private readonly PlayerClientModel _clientModel;

		private readonly ShotResultModel _shotResultModel;

		private readonly ShotArgsModel _shotArgsModel;

		private readonly FireModel _fireModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		private readonly int _id;

		private long _lastShotTickIndex;

		private long _lastShotTs;

		public PlayerShotsUpdater(PlayerEntityModel playerEntityModel, ShotResultModel shotResultModel, ShotArgsModel shotArgsModel, FireModel fireModel, IBattleEntitiesModel battleEntitiesModel, TimeModel timeModel)
		{
		}

		public void Update()
		{
		}
	}
}
