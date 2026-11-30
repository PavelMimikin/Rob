using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class ArmorDescriptionBinarySerializer
	{
		public static void WriteArmorDescription(this IBinaryWriteStream stream0, ArmorDescription value)
		{
		}

		public static bool TryReadArmorDescription(this IBinaryReadStream stream0, out ArmorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
