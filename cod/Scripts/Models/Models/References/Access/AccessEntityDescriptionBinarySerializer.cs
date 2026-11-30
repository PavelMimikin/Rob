using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.GrandHeist;
using Models.References.Inventory;

namespace Models.References.Access
{
	public static class AccessEntityDescriptionBinarySerializer
	{
		public static void WriteAccessEntityDescription(this IBinaryWriteStream stream0, AccessEntityDescription value)
		{
		}

		public static bool TryReadAccessEntityDescription(this IBinaryReadStream stream0, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out AccessEntityDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
