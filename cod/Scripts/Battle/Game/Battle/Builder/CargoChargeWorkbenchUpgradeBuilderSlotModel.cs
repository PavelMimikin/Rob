using Models.Models.CargoChargeWorkbenchUpgrades;
using Models.Models.DefenseBlock;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoChargeWorkbenchUpgradeBuilderSlotModel : BuilderSlotModel
	{
		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly CargoChargeWorkbenchSpeedupUpgradeSlotDescription _slot;

		private readonly CargoChargeWorkbenchSpeedupUpgradeModel _speedupUpgradeModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchUpgradeBuilderSlotModel(int entityId, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription, CargoChargeWorkbenchSpeedupUpgradeSlotDescription slot, CargoChargeWorkbenchSpeedupUpgradeModel speedupUpgradeModel)
			: base(0, null)
		{
		}

		public override bool CheckType(InventoryItemDescription itemDescription)
		{
			return false;
		}

		public override bool CheckCooldown(long now)
		{
			return false;
		}

		public override bool IsBlockedByBreachedObjects(long now)
		{
			return false;
		}

		public override bool IsBlockedByLootObjects(long now)
		{
			return false;
		}

		public override bool CheckShowModalOnMove(long now)
		{
			return false;
		}

		public override bool IsBlockedByRaidLock(long now)
		{
			return false;
		}
	}
}
