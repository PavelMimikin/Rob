using Core.Updater;
using Framework.Core.Now;
using Game.Global.Chat;

namespace Game.Battle.DeathDialog
{
	public class BattleDeathScreenIntentionUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly DeathScreenModel _deathScreenModel;

		private readonly ChatDialogModel _chatDialogModel;

		private readonly INow _now;

		private bool _isDead;

		private bool _isSurrendered;

		public BattleDeathScreenIntentionUpdater(DeathScreenModel deathScreenModel, ChatDialogModel chatDialogModel, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
