using Framework.Core.BinaryStream;

namespace Models.References.Realm
{
	public static class SectorDescriptionBinarySerializer
	{
		public static void WriteSectorDescription(this IBinaryWriteStream stream0, SectorDescription value)
		{
		}

		public static bool TryReadSectorDescription(this IBinaryReadStream stream0, out SectorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
