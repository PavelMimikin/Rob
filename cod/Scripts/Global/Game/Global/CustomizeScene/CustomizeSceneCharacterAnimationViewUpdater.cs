using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Customization.Views;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharacterAnimationViewUpdater : IUpdater
	{
		private readonly CustomizeCharacterAnimationView _animator;

		private readonly AnimationModel _animationModel;

		private readonly CharacterTemporaryModel _characterModel;

		private readonly ISexModel _sexModel;

		private readonly SkinLoadingModel<string> _emotionLoadingModel;

		private readonly EmotionViewDescriptions _emotionViewDescriptions;

		private readonly CharacterSexDescription _sexDescription;

		private readonly GameObject _soundEmitter;

		private readonly AnimatorOverrideController _overrideController;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _overrides;

		private int _hash;

		private float _cooldown;

		private float _emotionEndTime;

		private EmotionDescription _emotionDescription;

		private bool _wasAnimateOnNavigationTab;

		private int _togglingIndex;

		private bool _isSexChanged;

		private AnimationType _previousAnimationType;

		public CustomizeSceneCharacterAnimationViewUpdater(CustomizeCharacterAnimationView animator, AnimationModel animationModel, CharacterTemporaryModel characterModel, ISexModel sexModel, SkinLoadingModel<string> emotionLoadingModel, EmotionViewDescriptions emotionViewDescriptions, CharacterSexDescription sexDescription, GameObject soundEmitter, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateByCharacter(int[] animations)
		{
		}

		private void UpdateByEmotion()
		{
		}

		private void StopEmotionSound()
		{
		}

		private void UpdateByMainTab()
		{
		}

		private void ResetCharacter()
		{
		}

		private void GetClipsForOverride(int index, out AnimationClip precast, out AnimationClip cast)
		{
			precast = null;
			cast = null;
		}
	}
}
