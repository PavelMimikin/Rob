using Core.Updater;
using Models.Models.Damage;

namespace Game.Battle.Entities.Player.Shoot.Updaters
{
	public class PlayerInflictDamageModelUpdater : IUpdater
	{
		private readonly DamageModel _damageModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private long _lastIndex;

		public PlayerInflictDamageModelUpdater(DamageModel damageModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
