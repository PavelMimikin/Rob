using Framework.Core.BinaryStream;

namespace Models.References.Water
{
	public static class WaterZoneEntityDescriptionBinarySerializer
	{
		public static void WriteWaterZoneEntityDescription(this IBinaryWriteStream stream0, WaterZoneEntityDescription value)
		{
		}

		public static bool TryReadWaterZoneEntityDescription(this IBinaryReadStream stream0, out WaterZoneEntityDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
