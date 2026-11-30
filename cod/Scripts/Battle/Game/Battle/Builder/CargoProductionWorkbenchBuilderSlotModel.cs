using System.Collections.Generic;
using Models.Models.CargoProductionWorkbench;
using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoProductionWorkbenchBuilderSlotModel : BuilderSlotModel
	{
		private readonly CargoProductionWorkbenchSlotDescription _slot;

		private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchModel CargoProductionWorkbenchModel
		{
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchBuilderSlotModel(CargoProductionWorkbenchSlotDescription slot, int entityId, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription)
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
