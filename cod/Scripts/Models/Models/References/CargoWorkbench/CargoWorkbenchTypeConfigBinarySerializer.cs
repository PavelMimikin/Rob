using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;

namespace Models.References.CargoWorkbench
{
	public static class CargoWorkbenchTypeConfigBinarySerializer
	{
		public static void WriteCargoWorkbenchTypeConfig(this IBinaryWriteStream stream0, CargoWorkbenchTypeConfig value)
		{
		}

		public static bool TryReadCargoWorkbenchTypeConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out CargoWorkbenchTypeConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
