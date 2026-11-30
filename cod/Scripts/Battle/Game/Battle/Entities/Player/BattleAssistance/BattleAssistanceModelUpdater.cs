using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Player;
using Models.References.Weapon;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class BattleAssistanceModelUpdater : IUpdater
	{
		private readonly BattleCameraModel _battleCameraModel;

		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly PlayerEntityModel _playerModel;

		private readonly BattleAssistanceViewDescription _battleAssistanceViewDescription;

		private readonly AimAssistModel _aimAssistModel;

		private readonly AutoFireModel _autoFireModel;

		private WeaponDescription _weaponDescription;

		public BattleAssistanceModelUpdater(BattleModel battleModel, PlayerEntityModel playerModel, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
