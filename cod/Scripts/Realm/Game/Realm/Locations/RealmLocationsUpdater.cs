using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Realm.Sectors;

namespace Game.Realm.Locations
{
	public class RealmLocationsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public RealmLocationsUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView realmGridView, GlobalScreenContent globalScreenContent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
