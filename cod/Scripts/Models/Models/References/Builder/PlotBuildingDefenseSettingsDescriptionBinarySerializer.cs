using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.References.Builder
{
	public static class PlotBuildingDefenseSettingsDescriptionBinarySerializer
	{
		public static void WritePlotBuildingDefenseSettingsDescription(this IBinaryWriteStream stream0, PlotBuildingDefenseSettingsDescription value)
		{
		}

		public static bool TryReadPlotBuildingDefenseSettingsDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DefenseBlockDescription> DefenseBlockDescriptionEnum, out PlotBuildingDefenseSettingsDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
