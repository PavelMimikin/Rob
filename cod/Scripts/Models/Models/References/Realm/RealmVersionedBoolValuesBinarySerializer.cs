using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmVersionedBoolValuesBinarySerializer
	{
		public static void WriteRealmVersionedBoolValues(this IBinaryWriteStream stream0, RealmVersionedBoolValues value)
		{
		}

		public static bool TryReadRealmVersionedBoolValues(this IBinaryReadStream stream0, out RealmVersionedBoolValues value0)
		{
			value0 = null;
			return false;
		}
	}
}
