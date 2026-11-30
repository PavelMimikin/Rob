using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class RealmScheduleConfigBinarySerializer
	{
		public static void WriteRealmScheduleConfig(this IBinaryWriteStream stream0, RealmScheduleConfig value)
		{
		}

		public static bool TryReadRealmScheduleConfig(this IBinaryReadStream stream0, out RealmScheduleConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
