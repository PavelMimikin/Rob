using System;
using Models.ClientNotification.ClientNotificationsCollection;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.RobberAuthority;
using Models.References.Inventory;

namespace Models.Inventory
{
	public static class CumulativeItemRules
	{
		public static readonly CumulativeItemTypeDescription ExchangeCargoCumulativePointsItemType;

		public static readonly CumulativeItemTypeDescription CriminalActionCumulativePointsItemType;

		public const int KillVigilantNpcCumulativePoints = 1;

		public const int HackSecurityPanelCumulativePoints = 1;

		public const int BreakCameraCumulativePoints = 1;

		public const int LootObjectCumulativePoints = 1;

		public static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, CumulativeItemDescription cumulativeItemDescription, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, CumulativeItemTypeDescription cumulativeItemTypeDescription, RobberAuthorityModel authorityModel, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		private static bool TryGetInventoryItemWithMaxCumulativePoints(IInventoryModel inventoryModel, Func<CumulativeItemDescription, bool> cumulativeItemFilter, out IInventorySlotModel resultInventorySlotModel)
		{
			resultInventorySlotModel = null;
			return false;
		}

		public static void AddPoints(IInventorySlotModel inventorySlotModel, int points, IClientNotificationsCollection clientNotifications)
		{
		}
	}
}
