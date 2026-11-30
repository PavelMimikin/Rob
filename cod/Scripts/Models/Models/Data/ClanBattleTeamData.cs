using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Clan;
using Models.References.ClanBattle;

namespace Models.Data
{
	public class ClanBattleTeamData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CClanEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> _003CClanMembersData_003Ek__BackingField;

		public IPrimitiveData<string> ClanId
		{
			[CompilerGenerated]
			get
			{
				return _003CClanId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanName
		{
			[CompilerGenerated]
			get
			{
				return _003CClanName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEmblemDescription> ClanEmblem
		{
			[CompilerGenerated]
			get
			{
				return _003CClanEmblem_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleMemberData> ClanMembersData
		{
			[CompilerGenerated]
			get
			{
				return _003CClanMembersData_003Ek__BackingField;
			}
		}
	}
}
