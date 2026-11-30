using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.CargoOpenWorkbench
{
	public static class CargoOpenWorkbenchConfigBinarySerializer
	{
		public static void WriteCargoOpenWorkbenchConfig(this IBinaryWriteStream stream0, CargoOpenWorkbenchConfig value)
		{
		}

		public static bool TryReadCargoOpenWorkbenchConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out CargoOpenWorkbenchConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
