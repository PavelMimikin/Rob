using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Models.Models.CharacterDeath;
using Models.References;
using Models.References.Battle;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogSendAutoRespawnMessageUpdater : IUpdater
	{
		private readonly DeathScreenModel _model;

		private readonly INow _now;

		private readonly PlayerRoleDescription _role;

		private readonly BattleModeDescription _battleMode;

		private readonly GlobalModel _globalModel;

		private readonly CharacterDeathModel _deathModel;

		public DeathDialogSendAutoRespawnMessageUpdater(DeathScreenModel model, INow now, PlayerRoleDescription role, CharacterDeathModel deathModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
