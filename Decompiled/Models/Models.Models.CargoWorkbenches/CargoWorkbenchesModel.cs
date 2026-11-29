using System.Collections.Generic;
using Framework.Core.Collections;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoWorkbenches;

public class CargoWorkbenchesModel<T>
{
	private readonly Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> _models;

	public ReadOnly.Dictionary<PlotBuildingCargoWorkbenchSlotDescription, T> Models { get; }

	public void Add(PlotBuildingCargoWorkbenchSlotDescription slot, T model)
	{
	}

	public void Remove(PlotBuildingCargoWorkbenchSlotDescription slot)
	{
	}
}
