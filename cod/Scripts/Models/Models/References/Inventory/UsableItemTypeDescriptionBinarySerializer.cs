using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class UsableItemTypeDescriptionBinarySerializer
	{
		public static void WriteUsableItemTypeDescription(this IBinaryWriteStream stream0, UsableItemTypeDescription value)
		{
		}

		public static bool TryReadUsableItemTypeDescription(this IBinaryReadStream stream0, out UsableItemTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
