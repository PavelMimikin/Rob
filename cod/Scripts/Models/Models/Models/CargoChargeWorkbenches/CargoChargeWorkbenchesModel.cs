using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.CargoChargeWorkbench;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbenches
{
	public class CargoChargeWorkbenchesModel
	{
		private readonly Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> _models;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> _003CModels_003Ek__BackingField;

		public ReadOnly.Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> Models
		{
			[CompilerGenerated]
			get
			{
				return _003CModels_003Ek__BackingField;
			}
		}

		public void Add(PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchModel model)
		{
		}

		public void Remove(PlotBuildingCargoChargeWorkbenchSlotDescription slot)
		{
		}
	}
}
