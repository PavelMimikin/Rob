using System.Collections.Generic;
using Models.Models.InventoryModel;
using Models.Models.Realm;
using Models.References;
using Models.References.Inventory;
using Models.References.Realm;

namespace Models.Utils.Settlement
{
	public static class SettlementPriceRules
	{
		private static readonly Dictionary<InventoryItemDescription, int> _concatenationHelper;

		public static IReadOnlyList<InventoryItemWithAmount> ConcatenateAsList(params InventoryItemsPrice[] inventoryItemsPrice)
		{
			return null;
		}

		public static InventoryItemsPrice GetPlotItemsPrice(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return null;
		}

		public static InventoryItemsPrice GetSettlementItemsPrice(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return null;
		}

		public static InventoryItemsPrice GetLocalMovePlotItemsPrice(SectorDescription sector, RealmVersion realmVersion)
		{
			return null;
		}

		public static bool CheckPlotItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool CheckLocalMovePlotItemsPrice(IInventoryModel inventory, SectorDescription sector, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool CheckSettlementItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
			return false;
		}

		public static void PayPlotItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
		}

		public static void PayLocalMovePlotItemsPrice(IInventoryModel inventory, SectorDescription sector, RealmVersion realmVersion)
		{
		}

		public static void PaySettlementItemsPrice(IInventoryModel inventory, SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion)
		{
		}
	}
}
