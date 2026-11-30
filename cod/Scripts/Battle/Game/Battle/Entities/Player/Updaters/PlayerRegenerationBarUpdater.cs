using Core.Updater;
using Framework.Core.Now;
using Models.Models.TimeEffect;
using UI;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerRegenerationBarUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly RegenerationBarView _view;

		private TimeEffectModel _healEffectModel;

		public PlayerRegenerationBarUpdater(IBattleEntitiesModel battleEntitiesModel, INow now, RegenerationBarView view)
		{
		}

		public void Update()
		{
		}
	}
}
