using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.References.Helicopter
{
	public static class HelicopterSlotDescriptionBinarySerializer
	{
		public static void WriteHelicopterSlotDescription(this IBinaryWriteStream stream0, HelicopterSlotDescription value)
		{
		}

		public static bool TryReadHelicopterSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<HelicopterTrunkDescription> HelicopterTrunkDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out HelicopterSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
