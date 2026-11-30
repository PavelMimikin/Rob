using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Realm
{
	public static class RealmTiersConfigBinarySerializer
	{
		public static void WriteRealmTiersConfig(this IBinaryWriteStream stream0, RealmTiersConfig value)
		{
		}

		public static bool TryReadRealmTiersConfig(this IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out RealmTiersConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
