using Framework.Core.BinaryStream;

namespace Models.References.Car
{
	public static class CarStuckSurfaceConfigBinarySerializer
	{
		public static void WriteCarStuckSurfaceConfig(this IBinaryWriteStream stream0, CarStuckSurfaceConfig value)
		{
		}

		public static bool TryReadCarStuckSurfaceConfig(this IBinaryReadStream stream0, out CarStuckSurfaceConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
