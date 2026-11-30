using Framework.Core.BinaryStream;

namespace Models.References.Surrender
{
	public static class SurrenderConfigBinarySerializer
	{
		public static void WriteSurrenderConfig(this IBinaryWriteStream stream0, SurrenderConfig value)
		{
		}

		public static bool TryReadSurrenderConfig(this IBinaryReadStream stream0, out SurrenderConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
