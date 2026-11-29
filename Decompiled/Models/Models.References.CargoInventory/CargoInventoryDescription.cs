using Framework.Replication.Enum;
using References.Attributes;

namespace Models.References.CargoInventory;

[BinarySerializable]
public class CargoInventoryDescription
{
	public ReadOnlyEnum<CargoInventorySlotDescription> Slots { get; }

	public CargoInventoryDescription(ReadOnlyEnum<CargoInventorySlotDescription> slots)
	{
	}
}
