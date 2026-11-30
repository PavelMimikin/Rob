using Framework.Core.BinaryStream;

namespace Models.Models.Realm
{
	public static class RealmVersionBinarySerializer
	{
		public static void WriteRealmVersion(this IBinaryWriteStream stream0, RealmVersion value)
		{
		}

		public static bool TryReadRealmVersion(this IBinaryReadStream stream0, out RealmVersion value0)
		{
			value0 = default(RealmVersion);
			return false;
		}
	}
}
