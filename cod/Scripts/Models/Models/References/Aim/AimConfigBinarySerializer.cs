using Framework.Core.BinaryStream;

namespace Models.References.Aim
{
	public static class AimConfigBinarySerializer
	{
		public static void WriteAimConfig(this IBinaryWriteStream stream0, AimConfig value)
		{
		}

		public static bool TryReadAimConfig(this IBinaryReadStream stream0, out AimConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
