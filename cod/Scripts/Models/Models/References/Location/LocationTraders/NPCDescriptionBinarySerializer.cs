using Framework.Core.BinaryStream;

namespace Models.References.Location.LocationTraders
{
	public static class NPCDescriptionBinarySerializer
	{
		public static void WriteNPCDescription(this IBinaryWriteStream stream0, NPCDescription value)
		{
		}

		public static bool TryReadNPCDescription(this IBinaryReadStream stream0, out NPCDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
