using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Emotion;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharacterHideWeaponByStateViewUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly EmotionModel _emotionModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly AnimationStateAssistant _animationStateAssistant;

		private readonly CharacterAnimationView _characterAnimationView;

		private bool _isVisible;

		public CharacterHideWeaponByStateViewUpdater(IBattleCharacterStateModel stateModel, EmotionModel emotionModel, SelectedWeaponModel selectedWeaponModel, AnimationStateAssistant animationStateAssistant)
		{
		}

		public void Update()
		{
		}
	}
}
