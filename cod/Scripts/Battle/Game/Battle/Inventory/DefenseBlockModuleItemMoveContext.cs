using Game.Battle.Builder;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;

namespace Game.Battle.Inventory
{
	public class DefenseBlockModuleItemMoveContext : DefenseBlockItemMoveContext<DefenseBlockDefenseModuleDescription>
	{
		public DefenseBlockModuleItemMoveContext(BuilderSlotModel slotModel, IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription> slot)
			: base((BuilderSlotModel)null, (IPlotBuildingDefenseBlockModuleSlotModel<DefenseBlockDefenseModuleDescription>)null)
		{
		}
	}
}
