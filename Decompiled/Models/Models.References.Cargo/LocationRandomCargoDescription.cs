using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class LocationRandomCargoDescription : MyEnumItem
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Quaternion Rotation { get; }

	public LocationRandomCargoDescription(string id, int index, int entityId, Vector3 position, Quaternion rotation)
		: base(null, 0)
	{
	}

	public static LocationRandomCargoDescription New(string id, int index, int entityId, Vector3 position, Quaternion rotation)
	{
		return null;
	}
}
