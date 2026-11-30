using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.Models.PrimitiveModel;
using Models.References.Clan;

namespace Models.Models.RegionUserClan
{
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

		[CompilerGenerated]
		private readonly IData _003CClanData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsClanDataActual_003Ek__BackingField;

		public bool CanPerformInClanActions
		{
			get
			{
				return false;
			}
		}

		public bool CanPerformNotInClanActions
		{
			get
			{
				return false;
			}
		}

		public bool IsCreating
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

		public ClanJoinTypeDescription JoinType
		{
			get
			{
				return null;
			}
		}

		public bool IsLeaving
		{
			get
			{
				return false;
			}
		}

		public ClanLeavingReasonDescription LeavingReason
		{
			get
			{
				return null;
			}
		}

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

		public bool HasClanId
		{
			get
			{
				return false;
			}
		}

		public string Id
		{
			get
			{
				return null;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
		}

		public string Tag
		{
			get
			{
				return null;
			}
		}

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

		public IData ClanData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanData_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsClanDataActual
		{
			[CompilerGenerated]
			get
			{
				return _003CIsClanDataActual_003Ek__BackingField;
			}
		}

		public long CreateClanCooldownTs
		{
			get
			{
				return 0L;
			}
		}

		public long JoinClanCooldownTs
		{
			get
			{
				return 0L;
			}
		}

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
}
