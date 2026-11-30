using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.DetentionPoints
{
	public static class DetentionPointsActionTypeConfigBinarySerializer
	{
		public static void WriteDetentionPointsActionTypeConfig(this IBinaryWriteStream stream0, DetentionPointsActionTypeConfig value)
		{
		}

		public static bool TryReadDetentionPointsActionTypeConfig(this IBinaryReadStream stream0, ReadOnlyEnum<DetentionPointsActionTypeDescription> DetentionPointsActionTypeDescriptionEnum, out DetentionPointsActionTypeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
