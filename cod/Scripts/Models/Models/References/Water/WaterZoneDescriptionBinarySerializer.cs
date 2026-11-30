using Framework.Core.BinaryStream;

namespace Models.References.Water
{
	public static class WaterZoneDescriptionBinarySerializer
	{
		public static void WriteWaterZoneDescription(this IBinaryWriteStream stream0, WaterZoneDescription value)
		{
		}

		public static bool TryReadWaterZoneDescription(this IBinaryReadStream stream0, out WaterZoneDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
