using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Data.Party;
using Models.Models.PartyVehicles;
using Models.Models.PrimitiveModel;
using Models.Models.ReadyCheck;
using Models.Models.RobberAuthority;
using Models.References.Location;

namespace Models.Models.Party;

public class PartyModel
{
	private readonly HashSet<int> _entities;

	private readonly HashSet<long> _memberPublicIds;

	public string Id { get; }

	public BattlePartyData Data { get; }

	public LocationEnterGroupDescription EnterGroup { get; }

	public ReadOnly.HashSet<int> Entities { get; }

	public ReadOnly.HashSet<long> MemberPublicIds { get; }

	public int MembersCount => 0;

	public PartyVehiclesModel Vehicles { get; }

	public IPrimitiveModel<int> WantedPoints { get; }

	public BattleReadyCheckModel BecomeRobberReadyCheckModel { get; }

	public RobberAuthorityModel RobberAuthority { get; }

	public BattleReadyCheckModel CopRecruitingReadyCheckModel { get; }

	public long ShooterTeammatesJoinEndTs { get; }

	public PartyModel(string id, IReadOnlyCollection<long> memberPublicIds, BattlePartyData data, long now, LocationEnterGroupDescription enterGroup)
	{
	}

	public void Add(int entityId)
	{
	}

	public void Remove(int entityId)
	{
	}

	public bool Contains(int entityId)
	{
		return false;
	}

	public void UpdateMemberPublicIds(IReadOnlyCollection<long> memberPublicIds)
	{
	}
}
