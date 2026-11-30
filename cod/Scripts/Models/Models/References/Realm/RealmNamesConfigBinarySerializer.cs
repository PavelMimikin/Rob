using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmNamesConfigBinarySerializer
	{
		public static void WriteRealmNamesConfig(this IBinaryWriteStream stream0, RealmNamesConfig value)
		{
		}

		public static bool TryReadRealmNamesConfig(this IBinaryReadStream stream0, out RealmNamesConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
