using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoWorkbenches
{
	public class CargoWorkbenchesModel<T>
	{
		private readonly Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> _models;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> _003CModels_003Ek__BackingField;

		public ReadOnly.Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> Models
		{
			[CompilerGenerated]
			get
			{
				return _003CModels_003Ek__BackingField;
			}
		}

		public void Add(PlotBuildingCargoWorkbenchSlotDescription slot, T model)
		{
		}

		public void Remove(PlotBuildingCargoWorkbenchSlotDescription slot)
		{
		}
	}
}
