using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;

namespace Models.Data.Settlement;

public class SettlementPlotClientPartData : CompositeData
{
	public IPrimitiveData<int> LockedSpotIndex { get; }

	public IPrimitiveData<bool> IsPlotUnderConstruction { get; }

	public IPrimitiveData<bool> IsBlockingColliderActive { get; }

	public ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> OutbuildingSlots { get; }
}
