using Core.Updater;
using Game.Shared.Models;

namespace Game.Battle.Observer
{
	public class ObserverLoadingModelUpdater : IUpdater
	{
		private readonly LoadingModel _loadingModel;

		private bool _initialized;

		public ObserverLoadingModelUpdater(LoadingModel loadingModel)
		{
		}

		public void Update()
		{
		}
	}
}
