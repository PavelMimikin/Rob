using System;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoSeller;

[BinarySerializable]
public class CargoSellerDescription : MyEnumItem
{
	public Func<CargoDescription> CargoDescriptionFunc { get; }

	public CargoDescription CargoDescription => null;

	public int Price { get; }

	public bool IsSelfSettlementLocked { get; }

	public CargoSellerDescription(string id, int index, Func<CargoDescription> cargoDescriptionFunc, int price, bool isSelfSettlementLocked)
		: base(null, 0)
	{
	}
}
