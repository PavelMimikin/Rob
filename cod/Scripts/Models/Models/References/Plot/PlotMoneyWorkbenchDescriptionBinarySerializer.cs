using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.MoneyWorkbench;

namespace Models.References.Plot
{
	public static class PlotMoneyWorkbenchDescriptionBinarySerializer
	{
		public static void WritePlotMoneyWorkbenchDescription(this IBinaryWriteStream stream0, PlotMoneyWorkbenchDescription value)
		{
		}

		public static bool TryReadPlotMoneyWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<MoneyWorkbenchDescription> MoneyWorkbenchDescriptionEnum, out PlotMoneyWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
