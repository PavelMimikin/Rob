using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class HealItemDescriptionBinarySerializer
	{
		public static void WriteHealItemDescription(this IBinaryWriteStream stream0, HealItemDescription value)
		{
		}

		public static bool TryReadHealItemDescription(this IBinaryReadStream stream0, out HealItemDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
