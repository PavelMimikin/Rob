using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class ArmorConfigBinarySerializer
	{
		public static void WriteArmorConfig(this IBinaryWriteStream stream0, ArmorConfig value)
		{
		}

		public static bool TryReadArmorConfig(this IBinaryReadStream stream0, out ArmorConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
