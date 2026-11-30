using Models.ClientNotification.ClientNotificationsCollection;
using Models.Models.BackupInventoryPoliceBadges;
using Models.Models.InventoryModel;
using Models.Models.PoliceBadgeRepository;
using Models.References.Cop;

namespace Models.Utils.Extensions
{
	public static class CopPresetExtensions
	{
		public static bool CheckPrice(CopPresetDescription preset, IInventoryModel inventoryModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel)
		{
			return false;
		}

		public static bool CheckPrice(CopPresetDescription preset, BackupInventoryPoliceBadgesModel policeBadgesModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel)
		{
			return false;
		}

		public static void PayPrice(CopPresetDescription preset, IInventoryModel inventoryModel, IInventoryModel repositoryInventoryModel, PoliceBadgeRepositoryAmountsModel repositoryAmountsModel, IClientNotificationsCollection clientNotifications)
		{
		}

		public static void PayPrice(CopPresetDescription preset, IInventoryModel backupInventoryModel, BackupInventoryPoliceBadgesModel policeBadgesModel, IInventoryModel repositoryInventoryModel, PoliceBadgeRepositoryAmountsModel policeBadgeRepositoryAmountsModel, IClientNotificationsCollection clientNotifications)
		{
		}
	}
}
