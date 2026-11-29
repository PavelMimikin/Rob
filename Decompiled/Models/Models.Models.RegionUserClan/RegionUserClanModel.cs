using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.Models.PrimitiveModel;
using Models.References.Clan;

namespace Models.Models.RegionUserClan;

public class RegionUserClanModel
{
	private readonly IPrimitiveData<bool> _isCreating;

	private readonly IPrimitiveData<ClanJoinTypeDescription> _clanJoinType;

	private readonly IPrimitiveData<bool> _isRequesting;

	private readonly IPrimitiveData<bool> _isLeaving;

	private readonly IPrimitiveData<ClanLeavingReasonDescription> _leavingReason;

	private readonly RegionUserClanData _userClan;

	private readonly IPrimitiveData<long> _createClanCooldownTs;

	private readonly IPrimitiveData<long> _joinClanCooldownTs;

	public bool CanPerformInClanActions => false;

	public bool CanPerformNotInClanActions => false;

	public bool IsCreating => false;

	public bool IsJoining => false;

	public ClanJoinTypeDescription JoinType => null;

	public bool IsLeaving => false;

	public ClanLeavingReasonDescription LeavingReason => null;

	public bool IsRequesting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool HasClanId => false;

	public string Id => null;

	public string Name => null;

	public string Tag => null;

	public ClanRankDescription Rank
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IData ClanData { get; }

	public IPrimitiveModel<bool> IsClanDataActual { get; }

	public long CreateClanCooldownTs => 0L;

	public long JoinClanCooldownTs => 0L;

	public RegionUserClanModel(IPrimitiveData<bool> isCreating, IPrimitiveData<ClanJoinTypeDescription> clanJoinType, IPrimitiveData<bool> isRequesting, RegionUserClanData userClan, ClanData clan, IPrimitiveData<bool> isClanDataActual, IPrimitiveData<long> createClanCooldownTs, IPrimitiveData<long> joinClanCooldownTs, IPrimitiveData<bool> isLeaving, IPrimitiveData<ClanLeavingReasonDescription> leavingReason)
	{
	}

	public void StartCreate(string id, string name, string tag)
	{
	}

	public void CancelCreate()
	{
	}

	public void FinishCreate()
	{
	}

	private void SetClanData(string id, string name, string tag)
	{
	}

	private void UnsetClanData()
	{
	}

	public void StartJoin(string id, ClanJoinTypeDescription joinType)
	{
	}

	public void CancelJoin()
	{
	}

	public void FinishJoin(string name, string tag)
	{
	}

	public void LeaveAsMember(long now)
	{
	}

	public void LeaveAsLeader(long now)
	{
	}

	public void ResetCooldowns()
	{
	}

	public void SetLeaving(ClanLeavingReasonDescription reason)
	{
	}

	public void UnsetLeaving()
	{
	}

	public void Clear()
	{
	}
}
