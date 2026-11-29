using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Party;

namespace Models.Data.Party;

public class RegionUserPartyData : CompositeData
{
	public IPrimitiveData<string> PartyId { get; }

	public IPrimitiveData<bool> IsRequesting { get; }

	public ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> Invites { get; }
}
