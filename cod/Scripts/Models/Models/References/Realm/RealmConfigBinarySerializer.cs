using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmConfigBinarySerializer
	{
		public static void WriteRealmConfig(this IBinaryWriteStream stream0, RealmConfig value)
		{
		}

		public static bool TryReadRealmConfig(this IBinaryReadStream stream0, out RealmConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
