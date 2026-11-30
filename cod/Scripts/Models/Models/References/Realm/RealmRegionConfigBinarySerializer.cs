using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmRegionConfigBinarySerializer
	{
		public static void WriteRealmRegionConfig(this IBinaryWriteStream stream0, RealmRegionConfig value)
		{
		}

		public static bool TryReadRealmRegionConfig(this IBinaryReadStream stream0, out RealmRegionConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
