using Core;
using Core.Updater;
using Game.Battle.FaceAnimation;
using Game.Common;
using Game.Global;
using Game.Global.VoiceChat;
using TalkSystem.TalkSystem.Runtime.Contexts;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkPhraseAnimationViewUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly TalkDialogModel _dialogModel;

		private readonly TalkInternalModel _model;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly FaceAnimationView _faceAnimationView;

		private readonly TalkAnimationView _talkAnimationView;

		private readonly Transform _soundTransform;

		private readonly VoiceChatViewDescription _voiceChatViewDescription;

		private bool _isActive;

		private bool _isMuteAround;

		private NpcPhrase _phrase;

		private IRegisterDisposable _registerDisposable;

		internal TalkPhraseAnimationViewUpdater(GlobalModel globalModel, TalkDialogModel dialogModel, TalkInternalModel model, GlobalScreenContent globalScreenContent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void MuteAround()
		{
		}

		private void UnmuteAround()
		{
		}

		private void Dispose()
		{
		}
	}
}
