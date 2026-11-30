using Game.Battle.Inventory;
using Models.Models.DefenseBlock;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class SpecialModuleBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> _slotModel;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public SpecialModuleBuilderSlotModel(int entityId, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slotModel, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription)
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

		public override IItemMoveContext CreateMoveContext()
		{
			return null;
		}
	}
}
