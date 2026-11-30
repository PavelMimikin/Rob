using Core;
using Core.Updater;
using Framework.Core.Now;
using TalkSystem.TalkSystem.Runtime;
using UnityEngine;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	internal class TalkCameraFadeUpdater : IUpdater
	{
		private enum State
		{
			Sundown = 0,
			Night = 1,
			Dawn = 2,
			Day = 3
		}

		private const long BlendDuration = 500L;

		private const long DawnDuration = 250L;

		private readonly TalkDialogView _view;

		private readonly TalkInternalModel _model;

		private readonly TalkDialogModel _dialogModel;

		private readonly Camera _camera;

		private readonly TalkDialogSceneView _talkDialogSceneView;

		private readonly RuntimeNode _startNode;

		private readonly INow _now;

		private readonly long _startTime;

		private readonly long _sundownStopTime;

		private readonly long _nightStopTime;

		private readonly long _dawnStopTime;

		private State _state;

		private bool _isHidden;

		public TalkCameraFadeUpdater(TalkDialogView view, TalkDialogModel dialogModel, TalkViewDescriptions viewDescriptions, BattleScreenView screenView, BattleModel battleModel, TalkInternalModel model, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateHiddenState()
		{
		}

		private void Dispose()
		{
		}
	}
}
