using Framework.Core.BinaryStream;
using Framework.Replication.PrimitiveSerializer;
using Framework.Value.Stream;
using Framework.Value.Values;

namespace Models.Models.InventorySlot;

public class InventorySlotPrimitiveSerializer : IPrimitiveSerializer<InventorySlot>
{
	public void WriteBinary(InventorySlot value, IBinaryWriteStream stream)
	{
	}

	public bool TryReadBinary(IBinaryReadStream stream, out InventorySlot value)
	{
		value = default;
		return false;
	}

	public void WriteValue(InventorySlot value, IStream stream)
	{
	}

	public bool TryReadValue(IValue rawValue, out InventorySlot value)
	{
		value = default;
		return false;
	}
}
