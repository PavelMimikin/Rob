using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.Player.Weapon;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterSelectedWeaponInfoAnimationUpdater : IUpdater
	{
		private readonly SelectedItemModel _selectedItem;

		private readonly CharacterAnimationView _animationView;

		public CharacterSelectedWeaponInfoAnimationUpdater(SelectedItemModel selectedItem, CharacterAnimationView animationView)
		{
		}

		public void Update()
		{
		}
	}
}
