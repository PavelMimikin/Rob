using Framework.Core.BinaryStream;

namespace Models.References.Party
{
	public static class PartyConfigBinarySerializer
	{
		public static void WritePartyConfig(this IBinaryWriteStream stream0, PartyConfig value)
		{
		}

		public static bool TryReadPartyConfig(this IBinaryReadStream stream0, out PartyConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
