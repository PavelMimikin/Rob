using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxDescriptionLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCreateCoinsAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCreateClanCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CJoinClanCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxMembersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanMaxRequestsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRequestExpirationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CInviteExpirationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAvailableForJoinClansListMaxCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CGetInfoResourceDescription_003Ek__BackingField;

		public int MaxDescriptionLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDescriptionLength_003Ek__BackingField;
			}
		}

		public int CreateCoinsAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCreateCoinsAmount_003Ek__BackingField;
			}
		}

		public long CreateClanCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CCreateClanCooldown_003Ek__BackingField;
			}
		}

		public long JoinClanCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CJoinClanCooldown_003Ek__BackingField;
			}
		}

		public int MaxMembersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxMembersCount_003Ek__BackingField;
			}
		}

		public int ClanMaxRequestsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanMaxRequestsCount_003Ek__BackingField;
			}
		}

		public long RequestExpirationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRequestExpirationTime_003Ek__BackingField;
			}
		}

		public long InviteExpirationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CInviteExpirationTime_003Ek__BackingField;
			}
		}

		public int AvailableForJoinClansListMaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableForJoinClansListMaxCount_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription GetInfoResourceDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CGetInfoResourceDescription_003Ek__BackingField;
			}
		}

		public ClanConfig(int maxDescriptionLength, int createCoinsAmount, long createClanCooldown, long joinClanCooldown, int maxMembersCount, int clanMaxRequestsCount, long requestExpirationTime, long inviteExpirationTime, int availableForJoinClansListMaxCount, ExpiringResourceDescription getInfoResourceDescription)
		{
		}
	}
}
