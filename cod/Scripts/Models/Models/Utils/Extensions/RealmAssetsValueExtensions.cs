using Models.Models.InventoryModel;
using Models.Models.Realm;
using Models.References;
using Models.References.Inventory;
using Models.References.Realm;
using Models.Utils.RealmAssetsValues;

namespace Models.Utils.Extensions
{
	public static class RealmAssetsValueExtensions
	{
		public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, IInventoryModel inventoryModel)
		{
		}

		public static int GetInventoryAssetsValue(IInventoryModel inventoryModel)
		{
			return 0;
		}

		public static int GetInventoryItemAssetsValue(InventoryItemDescription item, int count, int ammo, int durability)
		{
			return 0;
		}

		public static int GetItemAssetsValue(InventoryItemDescription item)
		{
			return 0;
		}

		public static int CalculateItemAssetsValue(InventoryItemDescription item, int count, int ammo, int durability)
		{
			return 0;
		}

		public static int CalculateSettlementAssetsValue(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return 0;
		}

		public static int CalculatePlotAssetsValue(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return 0;
		}
	}
}
