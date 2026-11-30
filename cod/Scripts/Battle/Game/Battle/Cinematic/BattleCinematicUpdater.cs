using System;
using Cinemachine;
using CinemachineTPSO;
using Core;
using Core.Updater;
using Game.Battle.Ui;
using Game.Common;
using Game.Global;
using Game.Global.Inputs;
using Game.Global.VoiceChat;
using OccaSoftware.MotionBlur.Runtime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.Battle.Cinematic
{
	public class BattleCinematicUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly Camera _camera;

		private readonly CinemachineBrain _cameraBrain;

		private readonly InputsEnabledModel _inputsEnabledModel;

		private readonly InputActions _inputActions;

		private readonly IBattleUiView _uiView;

		private readonly LocationIntroCinematicView _view;

		private readonly Image _cinematicFade;

		private readonly IUpdater _locationNameUpdater;

		private readonly MixingCamera _gameplayCamera;

		private readonly GlobalModel _globalModel;

		private readonly StartGameModel _startGameModel;

		private readonly GameObject _ambienceGameObject;

		private readonly VoiceChatViewDescription _voiceChatViewDescription;

		private readonly BetterMotionBlur _motionBlur;

		private readonly float _motionBlurShutterSpeed;

		private readonly Func<bool> _isPresentationActive;

		private readonly bool _isSkippable;

		private bool _canHideSkipTextInfo;

		private bool _exitCameraPrepared;

		private bool _exitCameraReleased;

		private bool _hudShown;

		private bool _completeIntroAfterTimeline;

		private bool _inputsDisabled;

		private bool _cinematicStarted;

		private bool _locationNameIntroShown;

		private bool _introCompleted;

		private bool _skipInputEnabled;

		private bool _wasSkipHintShown;

		private bool _wasSkipInputPressed;

		private float _locationNameIntroTimer;

		private readonly LocationIntroCinematicCharacterUpdater _characterUpdater;

		public BattleCinematicUpdater(GlobalModel globalModel, StartGameModel startGameModel, BattleModel battleModel, Camera camera, CinemachineBrain cameraBrain, InputsEnabledModel inputsEnabledModel, InputActions inputActions, IBattleUiView uiView, LocationIntroCinematicView view, GlobalScreenContent globalScreenContent, MixingCamera gameplayCamera, Volume scenePostProcessingVolume, GameObject ambienceGameObject, IRegisterDisposable registerDisposable)
		{
		}

		private bool CanStartCinematic()
		{
			return false;
		}

		private void StartCinematic()
		{
		}

		private void EnableSkipInput()
		{
		}

		private void DisableSkipInput()
		{
		}

		private bool IsSkipInputPressed()
		{
			return false;
		}

		private void UpdateSkip()
		{
		}

		private void SkipIntro()
		{
		}

		private void UpdatePersonalInformation()
		{
		}

		private void OnIntoPlayableOnStopped(PlayableDirector director)
		{
		}

		private void InputEnableAll()
		{
		}

		private void InputDisableAll()
		{
		}

		private void CompleteIntro()
		{
		}

		public void Update()
		{
		}

		private void SuppressMotionBlur(bool value)
		{
		}

		private void EnableCrossFade(bool value)
		{
		}
	}
}
