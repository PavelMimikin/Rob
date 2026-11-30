using Framework.Core.BinaryStream;

namespace Models.References.Grenade.GrenadeDamage
{
	public static class GrenadeDamageIntervalBinarySerializer
	{
		public static void WriteGrenadeDamageInterval(this IBinaryWriteStream stream0, GrenadeDamageInterval value)
		{
		}

		public static bool TryReadGrenadeDamageInterval(this IBinaryReadStream stream0, out GrenadeDamageInterval value0)
		{
			value0 = null;
			return false;
		}
	}
}
