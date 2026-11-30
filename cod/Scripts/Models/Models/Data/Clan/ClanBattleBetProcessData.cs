using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Data.Clan
{
	public class ClanBattleBetProcessData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsAdding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _003CObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPeriodIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CMemberName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CMemberPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanRankDescription> _003CMemberClanRank_003Ek__BackingField;

		public IPrimitiveData<bool> IsAdding
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAdding_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanConquestObjectTypeDescription> Object
		{
			[CompilerGenerated]
			get
			{
				return _003CObject_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> Sector
		{
			[CompilerGenerated]
			get
			{
				return _003CSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> PeriodIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> MemberName
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> MemberPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanRankDescription> MemberClanRank
		{
			[CompilerGenerated]
			get
			{
				return _003CMemberClanRank_003Ek__BackingField;
			}
		}
	}
}
