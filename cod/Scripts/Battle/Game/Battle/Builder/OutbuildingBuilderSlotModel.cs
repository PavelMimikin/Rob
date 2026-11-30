using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.References.Builder;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class OutbuildingBuilderSlotModel : BuilderSlotModel
	{
		private readonly OutbuildingSlotDescription _slotDescription;

		private readonly IPrimitiveModel<OutbuildingDescription> _model;

		private readonly PlotModel _plotModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public OutbuildingBuilderSlotModel(int entityId, OutbuildingSlotDescription slotDescription, IPrimitiveModel<OutbuildingDescription> model, PlotModel plotModel, BuilderSlotViewDescription builderSlotViewDescription)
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
