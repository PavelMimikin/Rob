using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models.CargoChargeWorkbench;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbenches;

public class CargoChargeWorkbenchesModel
{
	private readonly Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> _models;

	public ReadOnly.Dictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchModel> Models { get; }

	public void Add(PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchModel model)
	{
	}

	public void Remove(PlotBuildingCargoChargeWorkbenchSlotDescription slot)
	{
	}
}
