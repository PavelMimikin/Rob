using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Prison;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.Prison
{
	public class PrisonAccusationAnimationDialogUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GameObject _uiEventObject;

		private readonly PrisonAccusationDialogModel _dialogModel;

		private readonly PrisonAccusationView _dialogView;

		private PrisonAccusationDialogModel.AccusationStep _lastStep;

		private bool _wasAccusationTweenStarted;

		private readonly LoadingModel _loadingModel;

		private readonly PrisonSoundViewDescription _prisonSoundViewDescription;

		public PrisonAccusationAnimationDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, GameObject uiEventObject, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
