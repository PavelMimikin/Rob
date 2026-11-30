using Core.Updater;
using Game.Battle;
using Game.GameStartScreen;
using Game.Global;
using Game.LoadingScreen;
using Game.Shared;
using Game.Shared.Models;
using Start;
using UnityEngine;

namespace Game.Start
{
	public class LoadingScreenViewUpdater : IUpdater
	{
		private const int _maxProgress = 100;

		private readonly BuiltInModel _builtInModel;

		private readonly StartLoadingModel _startLoadingModel;

		private readonly LoadingModel _loadingModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly LoadingScreenView _view;

		private readonly GameLoadingStepsViewDescription _gameLoadingStepsViewDescription;

		private readonly LoadingScreenBackgroundsViewDescription _loadingScreenBackgroundsViewDescription;

		private readonly LoadingScreenTipDescriptions _loadingScreenTipDescriptions;

		private LoadingScreenTipUpdater _tipUpdater;

		private bool _showDownloading;

		private bool _isLoadScreenVisible;

		private bool _wasInPrison;

		private LoadingStepViewDescription _loadingStepViewDescription;

		private StartLoadingStepViewDescription _startLoadingStepViewDescription;

		public LoadingScreenViewUpdater(BuiltInModel builtInModel, ViewContainer viewContainer)
		{
		}

		public void Update()
		{
		}

		private Sprite GetBackground()
		{
			return null;
		}

		private void UpdateProgress()
		{
		}

		private static int ToBarProgress(int stepProgress, int min, int max)
		{
			return 0;
		}
	}
}
