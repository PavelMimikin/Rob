using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.DefenseBlock
{
	public static class LocationDefenseBlockDescriptionBinarySerializer
	{
		public static void WriteLocationDefenseBlockDescription(this IBinaryWriteStream stream0, LocationDefenseBlockDescription value)
		{
		}

		public static bool TryReadLocationDefenseBlockDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DefenseBlockDescription> DefenseBlockDescriptionEnum, out LocationDefenseBlockDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
