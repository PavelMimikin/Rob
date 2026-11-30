using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class TierDescriptionBinarySerializer
	{
		public static void WriteTierDescription(this IBinaryWriteStream stream0, TierDescription value)
		{
		}

		public static bool TryReadTierDescription(this IBinaryReadStream stream0, out TierDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
