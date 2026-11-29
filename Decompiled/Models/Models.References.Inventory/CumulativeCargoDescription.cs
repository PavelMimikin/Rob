using System;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeCargoDescription : MyEnumItem
{
	public int MaxPointsAmount { get; }

	public Func<CargoDescription> CargoForConversionFunc { get; }

	public CargoDescription CargoForConversion => null;

	public CumulativeCargoDescription(string id, int index, int maxPointsAmount, Func<CargoDescription> cargoForConversionFunc)
		: base(null, 0)
	{
	}
}
