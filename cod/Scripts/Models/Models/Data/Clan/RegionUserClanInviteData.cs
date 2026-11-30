using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class RegionUserClanInviteData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CUserName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CExpirationTs_003Ek__BackingField;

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

		public IPrimitiveData<string> Tag
		{
			[CompilerGenerated]
			get
			{
				return _003CTag_003Ek__BackingField;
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

		public IPrimitiveData<string> UserName
		{
			[CompilerGenerated]
			get
			{
				return _003CUserName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ExpirationTs
		{
			[CompilerGenerated]
			get
			{
				return _003CExpirationTs_003Ek__BackingField;
			}
		}
	}
}
