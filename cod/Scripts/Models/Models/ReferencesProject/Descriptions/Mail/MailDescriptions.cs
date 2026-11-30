using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Mail;

namespace Models.ReferencesProject.Descriptions.Mail
{
	public static class MailDescriptions
	{
		private static readonly Enum<MailDescription> _enum;

		[CompilerGenerated]
		private static readonly MailDescription _003CTestCommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CTestRealm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CTestPurchase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CWelcomeMail_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CRewardMailNone_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CRewardMail_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CRewardMailNoneRealm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CRewardMailRealm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MailDescription _003CClanWarsMail_003Ek__BackingField;

		public static ReadOnlyEnum<MailDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static MailDescription TestCommon
		{
			[CompilerGenerated]
			get
			{
				return _003CTestCommon_003Ek__BackingField;
			}
		}

		public static MailDescription TestRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CTestRealm_003Ek__BackingField;
			}
		}

		public static MailDescription TestPurchase
		{
			[CompilerGenerated]
			get
			{
				return _003CTestPurchase_003Ek__BackingField;
			}
		}

		public static MailDescription WelcomeMail
		{
			[CompilerGenerated]
			get
			{
				return _003CWelcomeMail_003Ek__BackingField;
			}
		}

		public static MailDescription RewardMailNone
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardMailNone_003Ek__BackingField;
			}
		}

		public static MailDescription RewardMail
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardMail_003Ek__BackingField;
			}
		}

		public static MailDescription RewardMailNoneRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardMailNoneRealm_003Ek__BackingField;
			}
		}

		public static MailDescription RewardMailRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardMailRealm_003Ek__BackingField;
			}
		}

		public static MailDescription ClanWarsMail
		{
			[CompilerGenerated]
			get
			{
				return _003CClanWarsMail_003Ek__BackingField;
			}
		}

		private static MailDescription New(string id, bool isRealm, long expirationTime, bool isPurchase)
		{
			return null;
		}

		private static MailDescription CreateExpired(string id, long expirationTime, bool isPurchase)
		{
			return null;
		}

		private static MailDescription CreateRealm(string id, bool isPurchase)
		{
			return null;
		}
	}
}
