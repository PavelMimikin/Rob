using Core.Updater;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Sectors;
using Game.Shared.Models;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;

namespace Game.Realm.Map.Ownership
{
	public class RealmMapOwnershipNotificationsUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly RealmMapOwnershipChangesModel _realmMapOwnershipChangesModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly RealmVersion _realmVersion;

		public RealmMapOwnershipNotificationsUpdater(GlobalModel globalModel, RealmModel realmModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, SectorsViewDescription sectorsViewDescription)
		{
		}

		public void Update()
		{
		}

		private bool ShowNewSectorNotifications()
		{
			return false;
		}

		private void ShowNewSettlementNotification()
		{
		}

		private bool HasNewSettlementAboveCurrentTier()
		{
			return false;
		}
	}
}
