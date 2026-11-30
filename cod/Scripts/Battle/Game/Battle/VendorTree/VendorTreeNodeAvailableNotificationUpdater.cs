using Core.Updater;
using Game.Battle.Prison;
using Game.Global.Inventory;
using Game.Global.PlayerPrefsFile;
using Game.Shared.Models;
using Models.Models.Realm;
using UI;

namespace Game.Battle.VendorTree
{
	public class VendorTreeNodeAvailableNotificationUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PrisonAccusationDialogModel _dialogModel;

		private readonly RealmVersion _realmVersion;

		private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private readonly Text<string> _notificationText;

		private bool _wasChecked;

		public VendorTreeNodeAvailableNotificationUpdater(GlobalNotificationModel globalNotificationModel, PlayerPrefsModel playerPrefsModel, IBattleEntitiesModel battleEntitiesModel, PrisonAccusationDialogModel dialogModel, RealmVersion realmVersion, InventoryItemViewDescriptions inventoryItemViewDescriptions, VendorTreeNodeViewDescriptionsVersions viewDescriptionsVersions)
		{
		}

		public void Update()
		{
		}
	}
}
