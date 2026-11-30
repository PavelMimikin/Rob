using Framework.Core.BinaryStream;

namespace Models.References.Container
{
	public static class DrillConfigBinarySerializer
	{
		public static void WriteDrillConfig(this IBinaryWriteStream stream0, DrillConfig value)
		{
		}

		public static bool TryReadDrillConfig(this IBinaryReadStream stream0, out DrillConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
