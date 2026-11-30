using System.Collections;
using System.Collections.Generic;
using Models.Models.PlotBuildingDefenseBlockModuleSlotModel;
using Models.References.DefenseBlock;

namespace Models.Models.PlotBuildingDefenseBlockModuleSlotsModel
{
	public interface IPlotBuildingDefenseBlockModuleSlotsModel<T> : IEnumerable<IPlotBuildingDefenseBlockModuleSlotModel<T>>, IEnumerable
	{
		IPlotBuildingDefenseBlockModuleSlotModel<T> this[DefenseBlockModuleSlotDescription description] { get; }

		bool TryGet(DefenseBlockModuleSlotDescription description, out IPlotBuildingDefenseBlockModuleSlotModel<T> model);

		void Clear();
	}
}
