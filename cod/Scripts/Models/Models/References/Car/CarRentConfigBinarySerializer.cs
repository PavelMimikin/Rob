using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Car
{
	public static class CarRentConfigBinarySerializer
	{
		public static void WriteCarRentConfig(this IBinaryWriteStream stream0, CarRentConfig value)
		{
		}

		public static bool TryReadCarRentConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CarSlotDescription> CarSlotDescriptionEnum, out CarRentConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
