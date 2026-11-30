using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player.Weapon;

namespace Game.Battle.Entities.Player.Weapon.Updaters
{
	public class OpticsWeaponAimingAnimationUpdater : IUpdater
	{
		private readonly CharacterAimingModel _aimingModel;

		private readonly CharacterFireModel _fireModel;

		private readonly PlayerWeaponAnimationView _view;

		public OpticsWeaponAimingAnimationUpdater(CharacterAimingModel aimingModel, CharacterFireModel fireModel, PlayerWeaponAnimationView view)
		{
		}

		public void Update()
		{
		}
	}
}
