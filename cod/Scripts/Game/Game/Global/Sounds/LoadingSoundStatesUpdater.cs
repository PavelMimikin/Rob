using Core.Updater;
using Game.Shared.Models;
using Game.Start;

namespace Game.Global.Sounds
{
	public class LoadingSoundStatesUpdater : IUpdater
	{
		private readonly StartLoadingModel _startLoadingModel;

		private readonly LoadingModel _loadingModel;

		private readonly SpaceSoundModel _spaceSoundModel;

		private readonly LoadScreensModel _loadScreensModel;

		public LoadingSoundStatesUpdater(StartLoadingModel startLoadingModel, LoadingModel loadingModel, SpaceSoundModel spaceSoundModel, LoadScreensModel loadScreensModel)
		{
		}

		public void Update()
		{
		}

		private bool ShouldBlockSoundState()
		{
			return false;
		}
	}
}
