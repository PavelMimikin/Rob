using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class SelectedWeaponVisibilityUpdater : IUpdater
	{
		private readonly CharacterWeaponView _weaponView;

		private readonly BattleCharacterModel _serverModel;

		private readonly AnimationStateAssistant _animationStateAssistant;

		public SelectedWeaponVisibilityUpdater(CharacterWeaponView weaponView, BattleCharacterModel serverModel, AnimationStateAssistant animationStateAssistant)
		{
		}

		public void Update()
		{
		}
	}
}
