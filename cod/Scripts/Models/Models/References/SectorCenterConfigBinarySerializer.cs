using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class SectorCenterConfigBinarySerializer
	{
		public static void WriteSectorCenterConfig(this IBinaryWriteStream stream0, SectorCenterConfig value)
		{
		}

		public static bool TryReadSectorCenterConfig(this IBinaryReadStream stream0, out SectorCenterConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
