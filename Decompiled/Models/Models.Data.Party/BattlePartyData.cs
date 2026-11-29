using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.Party;

public class BattlePartyData : CompositeData
{
	public IPrimitiveData<long> BecomeRobberReadyCheckEndTs { get; }

	public IPrimitiveData<int> BecomeRobberEntityId { get; }

	public PartyVehiclesData Vehicles { get; }

	public IPrimitiveData<long> CopRecruitingReadyCheckEndTs { get; }

	public BattlePartyData(LocationBoundsModel locationBoundsModel)
	{
	}
}
