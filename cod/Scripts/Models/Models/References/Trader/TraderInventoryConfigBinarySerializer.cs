using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Trader
{
	public static class TraderInventoryConfigBinarySerializer
	{
		public static void WriteTraderInventoryConfig(this IBinaryWriteStream stream0, TraderInventoryConfig value)
		{
		}

		public static bool TryReadTraderInventoryConfig(this IBinaryReadStream stream0, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, out TraderInventoryConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
