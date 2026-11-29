using Framework.Replication.Data;

namespace Models.Data.Settlement;

public class PlotSlotData : CompositeData
{
	public SettlementPlotCommonPartData CommonPartData { get; }

	public SettlementPlotClientPartData ClientPartData { get; }
}
