using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Location.LocationTraders
{
	public static class NPCConfigBinarySerializer
	{
		public static void WriteNPCConfig(this IBinaryWriteStream stream0, NPCConfig value)
		{
		}

		public static bool TryReadNPCConfig(this IBinaryReadStream stream0, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, out NPCConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
