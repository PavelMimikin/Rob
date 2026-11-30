using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class PublicClanConquestSectorData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClanBattleStartOffsetIndex_003Ek__BackingField;

		public IPrimitiveData<string> ClanId
		{
			[CompilerGenerated]
			get
			{
				return _003CClanId_003Ek__BackingField;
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

		public IPrimitiveData<string> ClanName
		{
			[CompilerGenerated]
			get
			{
				return _003CClanName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEmblemDescription> Emblem
		{
			[CompilerGenerated]
			get
			{
				return _003CEmblem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClanBattleStartOffsetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleStartOffsetIndex_003Ek__BackingField;
			}
		}

		public PublicClanConquestSectorData()
		{
		}

		public PublicClanConquestSectorData(ClanConquestSectorData data)
		{
		}

		private PublicClanConquestSectorData(IPrimitiveData<string> clanId, IPrimitiveData<string> clanTag, IPrimitiveData<string> clanName, IPrimitiveData<ClanEmblemDescription> emblem, IPrimitiveData<int> clanBattleStartOffsetIndex)
		{
		}
	}
}
