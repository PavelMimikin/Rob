using Game.Battle.Entities.BattleCharacter.Weapon.Models;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharactersWeaponReloadingAnimationUpdater : LODUpdater
	{
		private readonly AnimationStateAssistant _animationStateAssistant;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private const float _eps = 0.1f;

		public CharactersWeaponReloadingAnimationUpdater(AnimationStateAssistant animationStateAssistant, SelectedWeaponModel selectedWeaponModel)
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
