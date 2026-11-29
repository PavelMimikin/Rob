using System;
using System.Numerics;
using Models.References.CargoOpenWorkbench;
using References.Attributes;

namespace Models.References.CargoWorkbench;

[BinarySerializable]
public class CargoWorkbenchPlotConstructionSlotDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc { get; }

	public CargoWorkbenchTypeDescription WorkbenchType => null;

	public CargoWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc)
	{
	}
}
