using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterCargo;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterCargoVisibleViewUpdater : LODUpdater
	{
		private readonly CharacterCargoModel _cargoModel;

		private readonly GameObject _viewRight;

		private readonly GameObject _viewLeft;

		private readonly AnimationStateAssistant _assistant;

		private readonly CharacterClientModel _characterClient;

		private readonly IBattleCharacterStateModel _stateModel;

		private bool _isVisible;

		public CharacterCargoVisibleViewUpdater(CharacterCargoModel cargoModel, GameObject viewRight, GameObject viewLeft, CharacterAnimationView animationView, CharacterClientModel characterClient, IBattleCharacterStateModel stateModel)
		{
		}

		private bool IsVisible()
		{
			return false;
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
