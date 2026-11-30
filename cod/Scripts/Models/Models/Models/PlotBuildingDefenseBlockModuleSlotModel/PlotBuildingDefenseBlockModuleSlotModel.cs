using Framework.Replication.EnumItem;
using Models.Data.DefenseBlock;
using Models.References.DefenseBlock;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotModel
{
	public class PlotBuildingDefenseBlockModuleSlotModel<T> : IPlotBuildingDefenseBlockModuleSlotModel<T> where T : class, IEnumItem
	{
		private readonly DefenseBlockModuleSlotDescription _slotDescription;

		private readonly DefenseBlockModuleSlotsData<T> _slotsData;

		public DefenseBlockModuleSlotDescription SlotDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public T Item
		{
			get
			{
				return null;
			}
		}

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
}
