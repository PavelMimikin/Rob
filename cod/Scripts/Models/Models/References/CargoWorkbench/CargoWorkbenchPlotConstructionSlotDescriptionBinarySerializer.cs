using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;

namespace Models.References.CargoWorkbench
{
	public static class CargoWorkbenchPlotConstructionSlotDescriptionBinarySerializer
	{
		public static void WriteCargoWorkbenchPlotConstructionSlotDescription(this IBinaryWriteStream stream0, CargoWorkbenchPlotConstructionSlotDescription value)
		{
		}

		public static bool TryReadCargoWorkbenchPlotConstructionSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out CargoWorkbenchPlotConstructionSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
