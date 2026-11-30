using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmVersionedBoolValueBinarySerializer
	{
		public static void WriteRealmVersionedBoolValue(this IBinaryWriteStream stream0, RealmVersionedBoolValue value)
		{
		}

		public static bool TryReadRealmVersionedBoolValue(this IBinaryReadStream stream0, out RealmVersionedBoolValue value0)
		{
			value0 = null;
			return false;
		}
	}
}
