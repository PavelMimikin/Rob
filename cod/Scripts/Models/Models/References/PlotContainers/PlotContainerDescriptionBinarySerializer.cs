using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.PlotContainers
{
	public static class PlotContainerDescriptionBinarySerializer
	{
		public static void WritePlotContainerDescription(this IBinaryWriteStream stream0, PlotContainerDescription value)
		{
		}

		public static bool TryReadPlotContainerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, out PlotContainerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
