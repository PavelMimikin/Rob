using Framework.Core.BinaryStream;

namespace Models.References.DetentionPoints
{
	public static class DetentionPointsConfigBinarySerializer
	{
		public static void WriteDetentionPointsConfig(this IBinaryWriteStream stream0, DetentionPointsConfig value)
		{
		}

		public static bool TryReadDetentionPointsConfig(this IBinaryReadStream stream0, out DetentionPointsConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
