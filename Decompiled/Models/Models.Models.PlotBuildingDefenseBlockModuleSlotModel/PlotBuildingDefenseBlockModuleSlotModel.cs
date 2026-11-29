using Framework.Replication.EnumItem;
using Models.Data.DefenseBlock;
using Models.References.DefenseBlock;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotModel;

public class PlotBuildingDefenseBlockModuleSlotModel<T> : IPlotBuildingDefenseBlockModuleSlotModel<T> where T : class, IEnumItem
{
	private readonly DefenseBlockModuleSlotDescription _slotDescription;

	private readonly DefenseBlockModuleSlotsData<T> _slotsData;

	public DefenseBlockModuleSlotDescription SlotDescription => null;

	public bool IsEmpty => false;

	public T Item => null;

	public PlotBuildingDefenseBlockModuleSlotModel(DefenseBlockModuleSlotDescription slotDescription, DefenseBlockModuleSlotsData<T> slotsData)
	{
	}

	public void Set(T item)
	{
	}

	public void Unset()
	{
	}
}
