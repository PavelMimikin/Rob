using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Party
{
	public class UserPartyInviteData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CPartyId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Nickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> PartyId
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyId_003Ek__BackingField;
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
	}
}
