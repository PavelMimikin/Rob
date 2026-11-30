using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Weapon;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class CharacterShotAnimationUpdater : LODUpdater
	{
		private readonly CharacterFireModel _fireModel;

		private readonly CharacterWithWeaponAnimationView _weaponAnimationView;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private float _nextShotCooldown;

		public CharacterShotAnimationUpdater(CharacterClientModel characterClientModel, CharacterWithWeaponAnimationView weaponAnimationView, SelectedWeaponModel selectedWeaponModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		private void UpdateBursting()
		{
		}

		private void UpdateSingle()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
