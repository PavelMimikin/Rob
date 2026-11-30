using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanLogsConfigBinarySerializer
	{
		public static void WriteClanLogsConfig(this IBinaryWriteStream stream0, ClanLogsConfig value)
		{
		}

		public static bool TryReadClanLogsConfig(this IBinaryReadStream stream0, out ClanLogsConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
