using Framework.Core.BinaryStream;

namespace Models.References.CumulativeObjects
{
	public static class CumulativeChargerConfigBinarySerializer
	{
		public static void WriteCumulativeChargerConfig(this IBinaryWriteStream stream0, CumulativeChargerConfig value)
		{
		}

		public static bool TryReadCumulativeChargerConfig(this IBinaryReadStream stream0, out CumulativeChargerConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
