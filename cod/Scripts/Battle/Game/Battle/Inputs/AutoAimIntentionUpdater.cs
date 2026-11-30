using Core.Updater;
using Game.Battle.Entities.Player.BattleAssistance;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Settings;

namespace Game.Battle.Inputs
{
	public class AutoAimIntentionUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettings;

		private readonly IBattleEntitiesModel _battleEntities;

		private readonly AutoAimIntentionModel _autoAimIntentionModel;

		private readonly InputModel _shotInput;

		private readonly ShotInputLockModel _shotInputLockModel;

		private readonly BattleAssistanceViewDescription _battleAssistanceViewDescription;

		private float _exitDelayTimer;

		private bool _hasAutoFire;

		public AutoAimIntentionUpdater(GlobalModel globalModel, BattleModel battleModel, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateActiveState(PlayerEntityModel player)
		{
		}

		private bool GetActiveState(PlayerEntityModel player)
		{
			return false;
		}

		private void TickTimer()
		{
		}

		private void ResetShotLockWhenFullyAimed(PlayerEntityModel player)
		{
		}

		private void CacheAutoFireState(PlayerEntityModel player)
		{
		}
	}
}
