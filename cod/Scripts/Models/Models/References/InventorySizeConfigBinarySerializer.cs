using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References
{
	public static class InventorySizeConfigBinarySerializer
	{
		public static void WriteInventorySizeConfig(this IBinaryWriteStream stream0, InventorySizeConfig value)
		{
		}

		public static bool TryReadInventorySizeConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, out InventorySizeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
