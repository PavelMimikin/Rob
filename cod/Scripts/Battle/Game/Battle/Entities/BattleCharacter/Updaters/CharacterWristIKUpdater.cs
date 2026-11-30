using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player.Weapon;
using IK;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Emotion;
using Models.Models.Knockdown;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterWristIKUpdater : IUpdater
	{
		private readonly PoseIKView _leftWristsPose;

		private readonly PoseIKView _rightWristsPose;

		private readonly SelectedItemModel _selectedItem;

		private readonly IBattleCharacterStateModel _state;

		private readonly KnockdownModel _knockdownModel;

		private readonly EmotionModel _emotionModel;

		private bool _isEnabled;

		public CharacterWristIKUpdater(CharacterWithWeaponAnimationView animationView, SelectedItemModel selectedItem, IBattleCharacterStateModel state, KnockdownModel knockdownModel, EmotionModel emotionModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
