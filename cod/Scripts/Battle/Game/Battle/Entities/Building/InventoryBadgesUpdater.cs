using Core.Updater;
using Models.Models.BackupInventoryPoliceBadges;
using Models.Models.InventoryModel;
using Models.Models.PoliceBadgeRepository;
using Models.Models.PrimitiveModel;
using Models.References.Battle;

namespace Game.Battle.Entities.Building
{
	public class InventoryBadgesUpdater : IUpdater
	{
		private readonly BackupInventoryPoliceBadgesModel _backupInventoryPoliceBadges;

		private readonly PoliceBadgeRepositoryAmountsModel _policeBadgeRepositoryAmounts;

		private readonly IInventoryModel _inventoryModel;

		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		private readonly InventoryBadgesModel _inventoryBadgesModel;

		public InventoryBadgesUpdater(InventoryBadgesModel inventoryBadgesModel, BackupInventoryPoliceBadgesModel backupInventoryPoliceBadges, PoliceBadgeRepositoryAmountsModel policeBadgeRepositoryAmounts, IInventoryModel inventoryModel, IPrimitiveModel<PlayerRoleDescription> role)
		{
		}

		public void Update()
		{
		}
	}
}
