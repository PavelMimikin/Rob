using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Shared.Models;

namespace Game.Realm
{
	public class RealmLoadingModelUpdater : IUpdater
	{
		private readonly LoadingModel _loadingModel;

		private readonly RegionUserModel _regionUserModel;

		private bool _initialized;

		public RealmLoadingModelUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
