using Core.Updater;
using Framework.Core.Now;
using Game.Shared;

namespace Game.Battle
{
	public class BattleToMainMenuUpdater : IUpdater
	{
		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		public BattleToMainMenuUpdater(NetworkStatusModel networkStatusModel, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
