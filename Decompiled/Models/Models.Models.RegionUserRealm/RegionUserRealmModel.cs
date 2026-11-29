using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Data.Realm;
using Models.Models.Realm;
using Models.References;

namespace Models.Models.RegionUserRealm;

public class RegionUserRealmModel
{
	private const int _emptyRealmId = 999;

	private readonly IPrimitiveData<bool> _isJoining;

	private readonly IPrimitiveData<bool> _isJoiningRealmSpecified;

	private readonly IPrimitiveData<LeaveRealmReasonDescription> _leaveReason;

	private readonly IPrimitiveData<int> _realmId;

	private readonly RealmNameData _realmName;

	private readonly IPrimitiveData<long> _realmStartTs;

	private readonly IPrimitiveData<RealmVersion> _realmVersion;

	public bool CanPerformInRealmActions => false;

	public bool CanPerformNotInRealmActions => false;

	public bool IsJoining => false;

	public bool IsJoiningRealmSpecified => false;

	public bool IsLeaving => false;

	public LeaveRealmReasonDescription LeaveReason => null;

	public int RealmId => 0;

	public bool HasRealmId => false;

	public int RealmNameFirstWordIndex => 0;

	public int RealmNameSecondWordIndex => 0;

	public long RealmStartTs => 0L;

	public RealmVersion RealmVersion => default;

	public RegionUserRealmModel(RegionUserCommonPartData commonPart, IPrimitiveData<bool> isJoiningRealmSpecified)
	{
	}

	public void StartJoin(int realmId, int realmNameFirstWordIndex, int realmNameSecondWordIndex, long realmStartTs, RealmVersion realmVersion, bool isJoiningRealmSpecified)
	{
	}

	public void FinishJoin()
	{
	}

	public void CancelJoin()
	{
	}

	public void StartLeave(LeaveRealmReasonDescription reason)
	{
	}

	public void CancelLeave()
	{
	}

	public void FinishLeave()
	{
	}

	public void Clear()
	{
	}
}
