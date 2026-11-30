using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CryptoFarm
{
	public static class VideoCardDescriptionBinarySerializer
	{
		public static void WriteVideoCardDescription(this IBinaryWriteStream stream0, VideoCardDescription value)
		{
		}

		public static bool TryReadVideoCardDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out VideoCardDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
