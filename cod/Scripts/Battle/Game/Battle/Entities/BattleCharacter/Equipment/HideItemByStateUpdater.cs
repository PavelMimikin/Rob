using System.Collections.Generic;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Emotion;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class HideItemByStateUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly EmotionModel _emotionModel;

		private readonly AnimationStateAssistant _animationStateAssistant;

		private readonly CharacterAnimationView _characterAnimationView;

		private readonly List<GameObject> _views;

		private bool _isVisible;

		private bool IsVisible()
		{
			return false;
		}

		public HideItemByStateUpdater(BattleCharacterModel characterModel, CharacterAnimationView characterAnimationView, List<GameObject> views)
		{
		}

		public void Update()
		{
		}

		private void UpdateViews()
		{
		}
	}
}
