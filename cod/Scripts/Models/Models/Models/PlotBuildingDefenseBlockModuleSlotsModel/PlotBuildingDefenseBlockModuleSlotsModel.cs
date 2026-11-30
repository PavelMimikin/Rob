using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.DefenseBlock;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel
{
	public class PlotBuildingDefenseBlockModuleSlotsModel<T> : IPlotBuildingDefenseBlockModuleSlotsModel<T>, IEnumerable<IPlotBuildingDefenseBlockModuleSlotModel<T>>, IEnumerable where T : class, IEnumItem
	{
		private readonly Dictionary<DefenseBlockModuleSlotDescription, IPlotBuildingDefenseBlockModuleSlotModel<T>> _slots;

		public IPlotBuildingDefenseBlockModuleSlotModel<T> this[DefenseBlockModuleSlotDescription description]
		{
			get
			{
				return null;
			}
		}

		public PlotBuildingDefenseBlockModuleSlotsModel(ReadOnlyEnum<DefenseBlockModuleSlotDescription> slotDescriptions, int slotsCount, DefenseBlockModuleSlotsData<T> data)
		{
		}

		public bool TryGet(DefenseBlockModuleSlotDescription description, out IPlotBuildingDefenseBlockModuleSlotModel<T> model)
		{
			model = null;
			return false;
		}

		public void Clear()
		{
		}

		public IEnumerator<IPlotBuildingDefenseBlockModuleSlotModel<T>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
