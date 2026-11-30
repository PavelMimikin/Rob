using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.ParticleUtility;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class CharacterMuzzleFlashVfxUpdater : LODUpdater
	{
		private readonly CharacterClientModel _characterClientModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly ParticleSpawnerLate _particleSpawnerLate;

		public CharacterMuzzleFlashVfxUpdater(CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, ParticleSpawnerLate particleSpawnerLate)
		{
		}

		protected override void InnerUpdate()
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
