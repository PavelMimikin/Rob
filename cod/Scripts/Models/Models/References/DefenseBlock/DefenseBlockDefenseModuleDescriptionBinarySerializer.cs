using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.DefenseBlock
{
	public static class DefenseBlockDefenseModuleDescriptionBinarySerializer
	{
		public static void WriteDefenseBlockDefenseModuleDescription(this IBinaryWriteStream stream0, DefenseBlockDefenseModuleDescription value)
		{
		}

		public static bool TryReadDefenseBlockDefenseModuleDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out DefenseBlockDefenseModuleDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
