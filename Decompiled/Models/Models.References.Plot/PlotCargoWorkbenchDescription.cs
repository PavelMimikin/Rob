using System.Numerics;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;

namespace Models.References.Plot;

public class PlotCargoWorkbenchDescription
{
	public PlotBuildingCargoWorkbenchSlotDescription SlotDescription { get; }

	public CargoWorkbenchTypeDescription WorkbenchType { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotCargoWorkbenchDescription(PlotBuildingCargoWorkbenchSlotDescription slot, CargoWorkbenchTypeDescription type, Vector3 position, Quaternion orientation)
	{
	}
}
