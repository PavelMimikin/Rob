using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class KnockdownStateConfigBinarySerializer
	{
		public static void WriteKnockdownStateConfig(this IBinaryWriteStream stream0, KnockdownStateConfig value)
		{
		}

		public static bool TryReadKnockdownStateConfig(this IBinaryReadStream stream0, out KnockdownStateConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
