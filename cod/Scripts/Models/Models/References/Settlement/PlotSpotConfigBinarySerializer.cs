using Framework.Core.BinaryStream;

namespace Models.References.Settlement
{
	public static class PlotSpotConfigBinarySerializer
	{
		public static void WritePlotSpotConfig(this IBinaryWriteStream stream0, PlotSpotConfig value)
		{
		}

		public static bool TryReadPlotSpotConfig(this IBinaryReadStream stream0, out PlotSpotConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
