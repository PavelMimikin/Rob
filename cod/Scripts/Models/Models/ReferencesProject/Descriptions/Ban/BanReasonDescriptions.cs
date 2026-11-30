using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Ban;

namespace Models.ReferencesProject.Descriptions.Ban
{
	public static class BanReasonDescriptions
	{
		private static readonly Enum<BanReasonDescription> _enum;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CAbusiveBehavior_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CAbusiveName_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CCheating_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CFraud_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CSpamming_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CDeleted_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BanReasonDescription _003CSecurity_003Ek__BackingField;

		public static ReadOnlyEnum<BanReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BanReasonDescription AbusiveBehavior
		{
			[CompilerGenerated]
			get
			{
				return _003CAbusiveBehavior_003Ek__BackingField;
			}
		}

		public static BanReasonDescription AbusiveName
		{
			[CompilerGenerated]
			get
			{
				return _003CAbusiveName_003Ek__BackingField;
			}
		}

		public static BanReasonDescription Cheating
		{
			[CompilerGenerated]
			get
			{
				return _003CCheating_003Ek__BackingField;
			}
		}

		public static BanReasonDescription Fraud
		{
			[CompilerGenerated]
			get
			{
				return _003CFraud_003Ek__BackingField;
			}
		}

		public static BanReasonDescription Spamming
		{
			[CompilerGenerated]
			get
			{
				return _003CSpamming_003Ek__BackingField;
			}
		}

		public static BanReasonDescription Deleted
		{
			[CompilerGenerated]
			get
			{
				return _003CDeleted_003Ek__BackingField;
			}
		}

		public static BanReasonDescription Security
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurity_003Ek__BackingField;
			}
		}

		private static BanReasonDescription New(string id)
		{
			return null;
		}
	}
}
