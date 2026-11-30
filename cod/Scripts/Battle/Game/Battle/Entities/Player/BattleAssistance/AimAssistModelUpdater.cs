using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Settings;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AimAssistModelUpdater : IUpdater
	{
		private readonly GameSettingsModel _gameSettings;

		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly PlayerEntityModel _playerModel;

		private readonly AimAssistModel _aimAssistModel;

		private readonly AutoFireModel _autoFireModel;

		private readonly AimAssistViewDescription _aimAssistViewDescription;

		private bool _canUpdate;

		private bool _isActiveByBaseRules;

		public AimAssistModelUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerEntityModel playerModel, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateBlockTimer()
		{
		}

		private void UpdateActiveState()
		{
		}

		private bool IsActiveByBaseRules()
		{
			return false;
		}

		private void TickTimers()
		{
		}

		private bool IsPlayerInValidState()
		{
			return false;
		}

		private void Reset()
		{
		}
	}
}
