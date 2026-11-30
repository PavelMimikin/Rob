using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Sectors;
using Models.Models.Realm;

namespace Game.Realm.Map
{
	public class RealmSectorNameUiViewUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmSectorNameUiView _view;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RealmVersion _realmVersion;

		public RealmSectorNameUiViewUpdater(GlobalModel globalModel, RealmModel realmModel, RealmSectorNameUiView view, SectorsViewDescription sectorsViewDescription, LocationNameViewDescriptions locationNameViewDescriptions, ClanEmblemViewDescriptions clanEmblemViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
