using Models.Inventory.InventoryItemsSearch;
using Models.Models.Realm;
using Models.Models.SettlementBonus;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Trader;
using Models.References.VendorTree;
using Models.References.Weapon;

namespace Models.References
{
	public static class TraderDescription
	{
		public const float TradeDistance = 3f;

		public const float TradeSqrDistance = 9f;

		public const int MaxItemsInTraderInventory = 200;

		public static int CountBaseSellPrice(InventoryItemDescription item, int count, int ammo, int durability)
		{
			return 0;
		}

		public static bool CheckBuyItem(InventoryItemDescription item, int count, TraderInventoryDescription traderInventoryDescription, long playerPublicId, SettlementBonusModel settlementBonusModel, InventoryItemsSearchSources itemsSearchSources, InventoryItemsSearchResult itemsSearchResult)
		{
			return false;
		}

		public static int GetBuyPrice(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription itemDescription, long publicId, SettlementBonusModel settlementBonusModel)
		{
			return 0;
		}

		public static bool IsTraderItemLockedByVendorTree(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription item, RealmVersion realmVersion, out VendorTreeNodeDescription node)
		{
			node = null;
			return false;
		}

		public static InventoryItemDescription GetTraderBuyItemByUnlockedVendorTree(InventoryItemDescription item, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, LocationDescription location, RealmVersion realmVersion)
		{
			return null;
		}

		private static bool TryGetLastUnlockedWeaponMkVersionItem(WeaponDescription sourceWeapon, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, RealmVersion realmVersion, out InventoryItemDescription lastUnlockedWeaponMkVersionItem)
		{
			lastUnlockedWeaponMkVersionItem = null;
			return false;
		}

		public static bool CheckPlayerRole(this TraderInventoryDescription traderInventoryDescription, PlayerRoleDescription role)
		{
			return false;
		}
	}
}
