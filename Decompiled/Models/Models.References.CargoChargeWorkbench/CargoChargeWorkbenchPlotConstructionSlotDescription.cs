using System;
using System.Numerics;
using References.Attributes;

namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchPlotConstructionSlotDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc { get; }

	public CargoChargeWorkbenchTypeDescription WorkbenchType => null;

	public CargoChargeWorkbenchPlotConstructionSlotDescription(Vector3 position, Quaternion orientation, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc)
	{
	}
}
