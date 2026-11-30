using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class RarityItemBinarySerializer
	{
		public static void WriteRarityItem(this IBinaryWriteStream stream, RarityItem value)
		{
		}

		public static bool TryReadRarityItem(this IBinaryReadStream stream, out RarityItem value)
		{
			value = default(RarityItem);
			return false;
		}
	}
}
