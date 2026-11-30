using Framework.Core.BinaryStream;

namespace Models.References.Car.Settings
{
	public static class CarUpgradeConfigBinarySerializer
	{
		public static void WriteCarUpgradeConfig(this IBinaryWriteStream stream0, CarUpgradeConfig value)
		{
		}

		public static bool TryReadCarUpgradeConfig(this IBinaryReadStream stream0, out CarUpgradeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
