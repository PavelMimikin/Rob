using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.FirstAidCabinet
{
	public static class FirstAidCabinetDescriptionBinarySerializer
	{
		public static void WriteFirstAidCabinetDescription(this IBinaryWriteStream stream0, FirstAidCabinetDescription value)
		{
		}

		public static bool TryReadFirstAidCabinetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out FirstAidCabinetDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
