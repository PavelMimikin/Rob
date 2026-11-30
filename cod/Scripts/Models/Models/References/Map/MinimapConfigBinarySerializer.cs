using Framework.Core.BinaryStream;

namespace Models.References.Map
{
	public static class MinimapConfigBinarySerializer
	{
		public static void WriteMinimapConfig(this IBinaryWriteStream stream0, MinimapConfig value)
		{
		}

		public static bool TryReadMinimapConfig(this IBinaryReadStream stream0, out MinimapConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
