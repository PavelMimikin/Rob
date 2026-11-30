using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Collection
{
	public static class CollectionConfigBinarySerializer
	{
		public static void WriteCollectionConfig(this IBinaryWriteStream stream0, CollectionConfig value)
		{
		}

		public static bool TryReadCollectionConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionEnum, out CollectionConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
