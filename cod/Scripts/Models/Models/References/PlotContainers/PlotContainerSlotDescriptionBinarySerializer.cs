using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.PlotContainers
{
	public static class PlotContainerSlotDescriptionBinarySerializer
	{
		public static void WritePlotContainerSlotDescription(this IBinaryWriteStream stream0, PlotContainerSlotDescription value)
		{
		}

		public static bool TryReadPlotContainerSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptionEnum, out PlotContainerSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
