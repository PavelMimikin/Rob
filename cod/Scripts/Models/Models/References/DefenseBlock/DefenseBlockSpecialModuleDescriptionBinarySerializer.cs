using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.DefenseBlock
{
	public static class DefenseBlockSpecialModuleDescriptionBinarySerializer
	{
		public static void WriteDefenseBlockSpecialModuleDescription(this IBinaryWriteStream stream0, DefenseBlockSpecialModuleDescription value)
		{
		}

		public static bool TryReadDefenseBlockSpecialModuleDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> DefenseBlockSpecialModuleTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out DefenseBlockSpecialModuleDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
