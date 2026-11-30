using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class RegionClusterDescriptionBinarySerializer
	{
		public static void WriteRegionClusterDescription(this IBinaryWriteStream stream0, RegionClusterDescription value)
		{
		}

		public static bool TryReadRegionClusterDescription(this IBinaryReadStream stream0, out RegionClusterDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
