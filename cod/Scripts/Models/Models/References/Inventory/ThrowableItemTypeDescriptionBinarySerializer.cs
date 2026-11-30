using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class ThrowableItemTypeDescriptionBinarySerializer
	{
		public static void WriteThrowableItemTypeDescription(this IBinaryWriteStream stream0, ThrowableItemTypeDescription value)
		{
		}

		public static bool TryReadThrowableItemTypeDescription(this IBinaryReadStream stream0, out ThrowableItemTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
