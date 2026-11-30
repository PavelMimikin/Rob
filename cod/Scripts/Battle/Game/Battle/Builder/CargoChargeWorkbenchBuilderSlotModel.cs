using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.References.CargoChargeWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoChargeWorkbenchBuilderSlotModel : BuilderSlotModel
	{
		private readonly PlotBuildingCargoChargeWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

		private readonly CargoChargeWorkbenchTypeDescription _cargoChargeWorkbenchTypeDescription;

		private readonly CargoChargeWorkbenchesModel _cargoChargeWorkbenchesModel;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchModel CargoChargeWorkbenchModel
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchBuilderSlotModel(PlotBuildingCargoChargeWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoChargeWorkbenchTypeDescription cargoChargeWorkbenchTypeDescription, int entityId, CargoChargeWorkbenchesModel cargoChargeWorkbenchesModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription)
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
