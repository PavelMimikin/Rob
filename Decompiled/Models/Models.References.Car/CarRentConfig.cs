using System;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarRentConfig
{
	public Func<CarSlotDescription> CarSlotForRentFunc { get; }

	public CarSlotDescription CarSlotForRent => null;

	public CarRentConfig(Func<CarSlotDescription> carSlotForRentFunc)
	{
	}
}
