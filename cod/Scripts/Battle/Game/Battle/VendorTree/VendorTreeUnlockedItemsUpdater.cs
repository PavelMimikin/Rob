using System.Collections.Generic;
using Core.Updater;
using Game.Global.PlayerPrefsFile;
using Models.Models.Realm;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.Location;

namespace Game.Battle.VendorTree
{
	public class VendorTreeUnlockedItemsUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly VendorTreeNodeViewDescriptions _vendorTreeNodeViewDescriptions;

		private readonly HashSet<string> _previouslyUnlockedItems;

		private readonly LocationDescription _location;

		private readonly RealmVersion _realmVersion;

		public VendorTreeUnlockedItemsUpdater(PlayerPrefsModel playerPrefsModel, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, VendorTreeNodeViewDescriptions vendorTreeNodeViewDescriptions, LocationDescription location, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}

		private void InitializePreviouslyUnlockedItems()
		{
		}
	}
}
