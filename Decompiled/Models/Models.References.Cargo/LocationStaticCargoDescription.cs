using System;
using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class LocationStaticCargoDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Func<CargoDescription> CargoDescriptionFunc { get; }

	public CargoDescription CargoDescription => null;

	public LocationStaticCargoDescription(string id, int index, int entityId, Vector3 position, Func<CargoDescription> cargoDescriptionFunc)
		: base(null, 0)
	{
	}

	public static LocationStaticCargoDescription New(string id, int index, int entityId, Vector3 position, CargoDescription cargoDescription)
	{
		return null;
	}
}
