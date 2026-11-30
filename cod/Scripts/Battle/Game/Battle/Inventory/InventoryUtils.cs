using System;
using Game.Battle.DirtyCash;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.Models.Realm;
using Models.Models.SettlementBonus;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.Trader;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public static class InventoryUtils
	{
		public static ValueTuple<int, int> GetSlotPositionByPointerPosition(float cellSize, InventoryItemCellsSize itemSize, Vector2 pointerPosition, RectTransform areaTransform, Camera camera)
		{
			return default(ValueTuple<int, int>);
		}

		public static void TrySplit(ItemSplitModel splitModel, IItemMoveContext from, IItemMoveContext to)
		{
		}

		public static int GetMaxBuyCount(TraderInventoryDescription traderInventoryDescription, InventoryItemDescription buyItem, DirtyCashModel dirtyCashModel, int count, long playerPublicId, SettlementBonusModel settlementBonusModel)
		{
			return 0;
		}

		public static bool IsItemLockedByLocationTier(TraderItemMoveContext traderItemMoveContext, SectorDescription sectorDescription, BattleModeDescription battleMode, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool IsItemLockedByVendorTree(TraderItemMoveContext traderItemMoveContext, UnlockedVendorTreeNodesModel unlockedVendorTreeNodesModel, RealmVersion realmVersion)
		{
			return false;
		}

		public static int ItemCost(IInventorySlotModel slotModel)
		{
			return 0;
		}

		public static int GetSumItemsCost(IInventorySlotsModel inventorySlotsModel)
		{
			return 0;
		}
	}
}
