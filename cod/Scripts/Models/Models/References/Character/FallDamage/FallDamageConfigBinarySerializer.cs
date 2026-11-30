using Framework.Core.BinaryStream;

namespace Models.References.Character.FallDamage
{
	public static class FallDamageConfigBinarySerializer
	{
		public static void WriteFallDamageConfig(this IBinaryWriteStream stream0, FallDamageConfig value)
		{
		}

		public static bool TryReadFallDamageConfig(this IBinaryReadStream stream0, out FallDamageConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
