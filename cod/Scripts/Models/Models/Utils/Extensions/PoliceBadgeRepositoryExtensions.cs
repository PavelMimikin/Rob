using System;
using Models.Models.BackupInventoryPoliceBadges;
using Models.Models.InventoryModel;
using Models.Models.PoliceBadgeRepository;
using Models.References.Cop;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class PoliceBadgeRepositoryExtensions
	{
		public static readonly Func<InventoryItemDescription, bool> IsItemAllowedFunc;

		public static bool IsItemAllowed(InventoryItemDescription item)
		{
			return false;
		}

		public static int GetTotalAmount(PoliceBadgeDescription policeBadgeDescription, IInventoryModel inventoryModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel)
		{
			return 0;
		}

		public static int GetTotalAmount(PoliceBadgeDescription policeBadgeDescription, BackupInventoryPoliceBadgesModel backupInventoryPoliceBadgesModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel)
		{
			return 0;
		}

		public static void UpdateValuesByInventory(this PoliceBadgeRepositoryAmountsModel repositoryAmountsModel, IInventoryModel inventoryModel)
		{
		}
	}
}
