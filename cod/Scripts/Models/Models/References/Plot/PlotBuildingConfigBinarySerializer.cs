using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Builder;
using Models.References.FirstAidCabinet;

namespace Models.References.Plot
{
	public static class PlotBuildingConfigBinarySerializer
	{
		public static void WritePlotBuildingConfig(this IBinaryWriteStream stream0, PlotBuildingConfig value)
		{
		}

		public static bool TryReadPlotBuildingConfig(this IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDescription> CompoundWallDescriptionEnum, ReadOnlyEnum<FirstAidCabinetDescription> FirstAidCabinetDescriptionEnum, ReadOnlyEnum<MainBuildingDescription> MainBuildingDescriptionEnum, out PlotBuildingConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
