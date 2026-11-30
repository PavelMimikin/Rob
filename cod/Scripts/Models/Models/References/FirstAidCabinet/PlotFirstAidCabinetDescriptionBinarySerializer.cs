using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.FirstAidCabinet
{
	public static class PlotFirstAidCabinetDescriptionBinarySerializer
	{
		public static void WritePlotFirstAidCabinetDescription(this IBinaryWriteStream stream0, PlotFirstAidCabinetDescription value)
		{
		}

		public static bool TryReadPlotFirstAidCabinetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlotDescriptionEnum, out PlotFirstAidCabinetDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
