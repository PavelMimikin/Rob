using Models.Models.DefenseBlock;
using Models.Models.PrimitiveModel;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoProductionWorkbenchResultWeightsUpgradeBuilderSlotModel : BuilderSlotModel
	{
		private readonly CargoProductionWorkbenchResultWeightsUpgradeSlotDescription _upgradeSlot;

		private readonly IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription> _upgrade;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchResultWeightsUpgradeBuilderSlotModel(int entityId, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription upgradeSlot, BuilderSlotViewDescription builderSlotViewDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription> upgrade, DefenseBlockPublicModel defenseBlockPublicModel)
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
