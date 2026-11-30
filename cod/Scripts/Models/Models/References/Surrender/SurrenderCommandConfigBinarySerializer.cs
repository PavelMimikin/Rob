using Framework.Core.BinaryStream;

namespace Models.References.Surrender
{
	public static class SurrenderCommandConfigBinarySerializer
	{
		public static void WriteSurrenderCommandConfig(this IBinaryWriteStream stream0, SurrenderCommandConfig value)
		{
		}

		public static bool TryReadSurrenderCommandConfig(this IBinaryReadStream stream0, out SurrenderCommandConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
