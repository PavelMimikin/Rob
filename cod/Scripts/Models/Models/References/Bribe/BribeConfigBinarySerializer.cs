using Framework.Core.BinaryStream;

namespace Models.References.Bribe
{
	public static class BribeConfigBinarySerializer
	{
		public static void WriteBribeConfig(this IBinaryWriteStream stream0, BribeConfig value)
		{
		}

		public static bool TryReadBribeConfig(this IBinaryReadStream stream0, out BribeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
