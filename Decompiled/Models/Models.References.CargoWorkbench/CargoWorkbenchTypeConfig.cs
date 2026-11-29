using System;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using References.Attributes;

namespace Models.References.CargoWorkbench;

[BinarySerializable]
public class CargoWorkbenchTypeConfig
{
	public CargoWorkbenchTypeDescription CommonType => null;

	public CargoWorkbenchTypeDescription LaboratoryType => null;

	public CargoChargeWorkbenchTypeDescription GardenBedsType => null;

	public CargoChargeWorkbenchTypeDescription MethFreezerType => null;

	public Func<CargoWorkbenchTypeDescription> CommonTypeFunc { get; }

	public Func<CargoWorkbenchTypeDescription> LaboratoryTypeFunc { get; }

	public Func<CargoChargeWorkbenchTypeDescription> GardenBedsTypeFunc { get; }

	public Func<CargoChargeWorkbenchTypeDescription> MethFreezerTypeFunc { get; }

	public CargoWorkbenchTypeConfig(Func<CargoWorkbenchTypeDescription> commonTypeFunc, Func<CargoWorkbenchTypeDescription> laboratoryTypeFunc, Func<CargoChargeWorkbenchTypeDescription> gardenBedsTypeFunc, Func<CargoChargeWorkbenchTypeDescription> methFreezerTypeFunc)
	{
	}
}
