using System;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchConfig
{
	public int BaseAvailableSlotsCount { get; }

	public CargoWorkbenchTypeDescription CommonType => null;

	public CargoWorkbenchTypeDescription LaboratoryType => null;

	public Func<CargoWorkbenchTypeDescription> CommonTypeFunc { get; }

	public Func<CargoWorkbenchTypeDescription> LaboratoryTypeFunc { get; }

	public CargoOpenWorkbenchConfig(int baseAvailableSlotsCount, Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc)
	{
	}
}
