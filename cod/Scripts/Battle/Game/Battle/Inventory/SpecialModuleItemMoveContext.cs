using Game.Battle.Builder;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;

namespace Game.Battle.Inventory
{
	public class SpecialModuleItemMoveContext : DefenseBlockItemMoveContext<DefenseBlockSpecialModuleDescription>
	{
		public SpecialModuleItemMoveContext(BuilderSlotModel slotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription> slot)
			: base((BuilderSlotModel)null, (IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockSpecialModuleDescription>)null)
		{
		}
	}
}
