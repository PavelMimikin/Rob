using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Builder;

namespace Models.Data.Settlement;

public class SettlementPlotCommonPartData : CompositeData
{
	public IPrimitiveData<int> SpotIndex { get; }

	public IPrimitiveData<bool> IsLocked { get; }

	public IPrimitiveData<bool> IsReservedForMove { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanId { get; }

	public IPrimitiveData<string> OwnerClanName { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public IPrimitiveData<MainBuildingDescription> MainBuildingSlot { get; }

	public IPrimitiveData<CompoundWallDescription> CompoundWallSlot { get; }

	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> OutbuildingSlots { get; }
}
