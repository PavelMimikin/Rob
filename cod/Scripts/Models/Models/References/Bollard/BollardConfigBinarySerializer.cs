using Framework.Core.BinaryStream;

namespace Models.References.Bollard
{
	public static class BollardConfigBinarySerializer
	{
		public static void WriteBollardConfig(this IBinaryWriteStream stream0, BollardConfig value)
		{
		}

		public static bool TryReadBollardConfig(this IBinaryReadStream stream0, out BollardConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
