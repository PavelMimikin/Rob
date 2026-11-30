using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Builder;

namespace Models.References.Plot
{
	public static class PlotDefenseBlockDescriptionBinarySerializer
	{
		public static void WritePlotDefenseBlockDescription(this IBinaryWriteStream stream0, PlotDefenseBlockDescription value)
		{
		}

		public static bool TryReadPlotDefenseBlockDescription(this IBinaryReadStream stream0, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, out PlotDefenseBlockDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
