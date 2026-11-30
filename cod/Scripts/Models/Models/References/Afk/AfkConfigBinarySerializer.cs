using Framework.Core.BinaryStream;

namespace Models.References.Afk
{
	public static class AfkConfigBinarySerializer
	{
		public static void WriteAfkConfig(this IBinaryWriteStream stream0, AfkConfig value)
		{
		}

		public static bool TryReadAfkConfig(this IBinaryReadStream stream0, out AfkConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
