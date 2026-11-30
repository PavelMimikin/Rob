using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Data.Realm;
using Models.Models.Realm;
using Models.References;

namespace Models.Models.RegionUserRealm
{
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

		public bool CanPerformInRealmActions
		{
			get
			{
				return false;
			}
		}

		public bool CanPerformNotInRealmActions
		{
			get
			{
				return false;
			}
		}

		public bool IsJoining
		{
			get
			{
				return false;
			}
		}

		public bool IsJoiningRealmSpecified
		{
			get
			{
				return false;
			}
		}

		public bool IsLeaving
		{
			get
			{
				return false;
			}
		}

		public LeaveRealmReasonDescription LeaveReason
		{
			get
			{
				return null;
			}
		}

		public int RealmId
		{
			get
			{
				return 0;
			}
		}

		public bool HasRealmId
		{
			get
			{
				return false;
			}
		}

		public int RealmNameFirstWordIndex
		{
			get
			{
				return 0;
			}
		}

		public int RealmNameSecondWordIndex
		{
			get
			{
				return 0;
			}
		}

		public long RealmStartTs
		{
			get
			{
				return 0L;
			}
		}

		public RealmVersion RealmVersion
		{
			get
			{
				return default(RealmVersion);
			}
		}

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
}
