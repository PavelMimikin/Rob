using Models.References.DefenseBlock;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotModel
{
	public interface IPlotBuildingDefenseBlockModuleSlotModel<T>
	{
		DefenseBlockModuleSlotDescription SlotDescription { get; }

		bool IsEmpty { get; }

		T Item { get; }

		void Set(T item);

		void Unset();
	}
}
