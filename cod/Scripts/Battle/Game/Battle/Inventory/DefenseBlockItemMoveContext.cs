using Game.Battle.Builder;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;

namespace Game.Battle.Inventory
{
	public abstract class DefenseBlockItemMoveContext<T> : BuilderItemMoveContext
	{
		public readonly IPlotBuildingDefenseBlockModuleSlotModel<T> Slot;

		public DefenseBlockModuleSlotDescription SlotDescription
		{
			get
			{
				return null;
			}
		}

		protected DefenseBlockItemMoveContext(BuilderSlotModel slotModel, IPlotBuildingDefenseBlockModuleSlotModel<T> slot)
			: base(null)
		{
		}
	}
}
