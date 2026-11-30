using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Party;
using Models.Models.PartyVehicles;
using Models.Models.PrimitiveModel;
using Models.Models.ReadyCheck;
using Models.Models.RobberAuthority;
using Models.References.Location;

namespace Models.Models.Party
{
	public class PartyModel
	{
		private readonly HashSet<int> _entities;

		private readonly HashSet<long> _memberPublicIds;

		[CompilerGenerated]
		private readonly string _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePartyData _003CData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationEnterGroupDescription _003CEnterGroup_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.HashSet<int> _003CEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.HashSet<long> _003CMemberPublicIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehiclesModel _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CWantedPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleReadyCheckModel _003CBecomeRobberReadyCheckModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobberAuthorityModel _003CRobberAuthority_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleReadyCheckModel _003CCopRecruitingReadyCheckModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CShooterTeammatesJoinEndTs_003Ek__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public BattlePartyData Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public LocationEnterGroupDescription EnterGroup
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterGroup_003Ek__BackingField;
			}
		}

		public ReadOnly.HashSet<int> Entities
		{
			[CompilerGenerated]
			get
			{
				return _003CEntities_003Ek__BackingField;
			}
		}

		public ReadOnly.HashSet<long> MemberPublicIds
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberPublicIds_003Ek__BackingField;
			}
		}

		public int MembersCount
		{
			get
			{
				return 0;
			}
		}

		public PartyVehiclesModel Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> WantedPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CWantedPoints_003Ek__BackingField;
			}
		}

		public BattleReadyCheckModel BecomeRobberReadyCheckModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberReadyCheckModel_003Ek__BackingField;
			}
		}

		public RobberAuthorityModel RobberAuthority
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthority_003Ek__BackingField;
			}
		}

		public BattleReadyCheckModel CopRecruitingReadyCheckModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingReadyCheckModel_003Ek__BackingField;
			}
		}

		public long ShooterTeammatesJoinEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterTeammatesJoinEndTs_003Ek__BackingField;
			}
		}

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
}
