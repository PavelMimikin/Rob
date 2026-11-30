using Framework.Core.BinaryStream;

namespace Models.References.Storage
{
	public static class StorageSlotDescriptionBinarySerializer
	{
		public static void WriteStorageSlotDescription(this IBinaryWriteStream stream0, StorageSlotDescription value)
		{
		}

		public static bool TryReadStorageSlotDescription(this IBinaryReadStream stream0, out StorageSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
