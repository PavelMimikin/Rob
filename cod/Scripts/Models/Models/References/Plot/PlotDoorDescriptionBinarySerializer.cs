using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Door;

namespace Models.References.Plot
{
	public static class PlotDoorDescriptionBinarySerializer
	{
		public static void WritePlotDoorDescription(this IBinaryWriteStream stream0, PlotDoorDescription value)
		{
		}

		public static bool TryReadPlotDoorDescription(this IBinaryReadStream stream0, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, out PlotDoorDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
