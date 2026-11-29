using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleInteractDescription : MyEnumItem
{
	public float SubscribeOffsetDistance { get; }

	public VehicleInteractDescription(string id, int index, float subscribeOffsetDistance)
		: base(null, 0)
	{
	}
}
