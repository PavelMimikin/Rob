using Models.References.Inventory;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public static class InventoryItemRule
	{
		public static Vector2 CalculateItemCellSize(InventoryItemCellsSize cellSize, Vector2 padding, float viewSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static Vector2 CalculateItemCellPosition(InventoryCellsSizeDescription sizeDesc, int slotIndex, float viewSize, float padding = 0f)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static void RemoveActivities(IItemMoveContext context, InventoryModels inventoryModels)
		{
		}

		public static void SetEmptyItemActivities(IItemMoveContext context, PointerButtonView pointerButtonView, InventoryModels inventoryModels)
		{
		}

		public static void SetFilledItemActivities(IItemMoveContext context, DraggableItemView draggableItemView, PointerButtonView pointerButtonView, InventoryModels inventoryModels)
		{
		}

		public static bool IsMoveActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context)
		{
			return false;
		}

		public static bool IsDropActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsSplitActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsEquipActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsUnequipActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsReloadActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsUnloadActive(IItemMoveContext context)
		{
			return false;
		}

		public static bool IsInstallActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context)
		{
			return false;
		}

		public static bool IsCollectActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context)
		{
			return false;
		}

		public static bool IsSellActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context)
		{
			return false;
		}

		public static bool IsBuyActive(CurrentInventoryModel currentInventoryModel, IItemMoveContext context)
		{
			return false;
		}
	}
}
