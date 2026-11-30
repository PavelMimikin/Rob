using Framework.Core.BinaryStream;

namespace Models.References.Ban
{
	public static class BanReasonDescriptionBinarySerializer
	{
		public static void WriteBanReasonDescription(this IBinaryWriteStream stream0, BanReasonDescription value)
		{
		}

		public static bool TryReadBanReasonDescription(this IBinaryReadStream stream0, out BanReasonDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
