using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.BattleCharacter;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.CustomizationModel;
using Models.Models.Emotion;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Emotion
{
	public class CharacterEmotionAnimationUpdater : IUpdater
	{
		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly CharacterAnimationView _animationView;

		private readonly AnimatorOverrideController _emotionOverrideController;

		private readonly AnimationStateAssistant _stateAssistant;

		private readonly EmotionModel _emotion;

		private readonly ICustomizationModel _customization;

		private readonly EmotionViewDescriptions _viewDescriptions;

		private readonly INow _now;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _overrides;

		private int _togglingIndex;

		private bool _isActive;

		private bool _isContentLoading;

		private long _lastEndTs;

		private long _startTs;

		private long _lastFrameTs;

		public CharacterEmotionAnimationUpdater(ScopesLoadingModel scopesLoadingModel, CharacterAnimationView animationView, AnimatorOverrideController emotionOverrideController, EmotionModel emotion, ICustomizationModel customization, EmotionViewDescriptions viewDescriptions, INow now)
		{
		}

		public void Update()
		{
		}

		private void GetClipsForOverride(int index, out AnimationClip precast, out AnimationClip cast)
		{
			precast = null;
			cast = null;
		}
	}
}
