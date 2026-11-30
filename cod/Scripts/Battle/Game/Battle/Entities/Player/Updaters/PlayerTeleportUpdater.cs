using Core.Updater;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerTeleportUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private long _lastTeleportTs;

		public PlayerTeleportUpdater(IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
