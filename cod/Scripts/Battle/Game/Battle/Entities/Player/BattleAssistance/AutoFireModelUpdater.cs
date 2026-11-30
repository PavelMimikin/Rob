using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Settings;
using Models.References.Weapon;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AutoFireModelUpdater : IUpdater
	{
		private const float _toSeconds = 0.001f;

		private readonly GameSettingsModel _gameSettings;

		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly PlayerEntityModel _playerModel;

		private readonly AutoFireModel _autoFireModel;

		private float _timer;

		private float _tapTimer;

		private float _lastShotCooldownByDistance;

		private bool _canUpdate;

		private bool _isFiring;

		public AutoFireModelUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerEntityModel playerModel, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateActiveState()
		{
		}

		private void UpdateFiringState()
		{
		}

		private bool UpdateAutomaticWeapon()
		{
			return false;
		}

		private bool UpdateSemiAutomaticWeapon(WeaponDescription weaponDescription)
		{
			return false;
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
