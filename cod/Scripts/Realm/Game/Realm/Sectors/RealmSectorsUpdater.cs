using Core;
using Core.Updater;
using Game.Common;
using Game.Global;

namespace Game.Realm.Sectors
{
	public class RealmSectorsUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public RealmSectorsUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView realmGridView, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
