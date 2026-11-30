using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Builder
{
	public static class PlotBuildingDecoderDescriptionBinarySerializer
	{
		public static void WritePlotBuildingDecoderDescription(this IBinaryWriteStream stream0, PlotBuildingDecoderDescription value)
		{
		}

		public static bool TryReadPlotBuildingDecoderDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out PlotBuildingDecoderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
