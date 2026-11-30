using Models.Models.Plot;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CompoundWallBuilderSlotModel : BuilderSlotModel
	{
		private readonly PlotModel _plotModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CompoundWallBuilderSlotModel(int entityId, PlotModel plotModel, BuilderSlotViewDescription slotViewDescription)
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
