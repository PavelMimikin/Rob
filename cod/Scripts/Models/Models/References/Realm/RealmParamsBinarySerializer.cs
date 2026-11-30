using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmParamsBinarySerializer
	{
		public static void WriteRealmParams(this IBinaryWriteStream stream0, RealmParams value)
		{
		}

		public static bool TryReadRealmParams(this IBinaryReadStream stream0, out RealmParams value0)
		{
			value0 = null;
			return false;
		}
	}
}
