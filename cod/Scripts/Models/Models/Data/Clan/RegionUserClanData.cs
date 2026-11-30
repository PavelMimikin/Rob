using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class RegionUserClanData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanRankDescription> _003CRank_003Ek__BackingField;

		public IPrimitiveData<string> Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Tag
		{
			[CompilerGenerated]
			get
			{
				return _003CTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanRankDescription> Rank
		{
			[CompilerGenerated]
			get
			{
				return _003CRank_003Ek__BackingField;
			}
		}
	}
}
