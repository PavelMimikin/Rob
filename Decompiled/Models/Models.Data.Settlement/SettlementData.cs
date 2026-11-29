using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References;

namespace Models.Data.Settlement;

public class SettlementData : CompositeData
{
	public SettlementCommonPartData CommonPartData { get; }

	public ReferenceMapData<PlotSlotDescription, PlotSlotData> Slots { get; }
}
