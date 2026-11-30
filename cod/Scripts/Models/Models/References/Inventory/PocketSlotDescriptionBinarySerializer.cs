using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class PocketSlotDescriptionBinarySerializer
	{
		public static void WritePocketSlotDescription(this IBinaryWriteStream stream0, PocketSlotDescription value)
		{
		}

		public static bool TryReadPocketSlotDescription(this IBinaryReadStream stream0, out PocketSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
