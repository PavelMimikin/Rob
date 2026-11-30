using Models.Models.DefenseBlock;
using Models.Models.PrimitiveModel;
using Models.References.CargoOpenWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoOpenWorkbenchSpeedupUpgradeBuilderSlotModel : BuilderSlotModel
	{
		private readonly CargoOpenWorkbenchSpeedupUpgradeSlotDescription _slot;

		private readonly IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoOpenWorkbenchSpeedupUpgradeBuilderSlotModel(int entityId, CargoOpenWorkbenchSpeedupUpgradeSlotDescription slot, BuilderSlotViewDescription builderSlotViewDescription, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription> model, DefenseBlockPublicModel defenseBlockPublicModel)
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
