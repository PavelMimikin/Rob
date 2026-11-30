using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Ban;

namespace Models.ReferencesProject.Descriptions.Ban
{
	public static class ReportReasonDescriptions
	{
		private static readonly Enum<ReportReasonDescription> _enum;

		[CompilerGenerated]
		private static readonly ReportReasonDescription _003CAbusiveBehavior_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReportReasonDescription _003CAbusiveName_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReportReasonDescription _003CCheating_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReportReasonDescription _003CFraud_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReportReasonDescription _003CSpamming_003Ek__BackingField;

		public static ReadOnlyEnum<ReportReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ReportReasonDescription AbusiveBehavior
		{
			[CompilerGenerated]
			get
			{
				return _003CAbusiveBehavior_003Ek__BackingField;
			}
		}

		public static ReportReasonDescription AbusiveName
		{
			[CompilerGenerated]
			get
			{
				return _003CAbusiveName_003Ek__BackingField;
			}
		}

		public static ReportReasonDescription Cheating
		{
			[CompilerGenerated]
			get
			{
				return _003CCheating_003Ek__BackingField;
			}
		}

		public static ReportReasonDescription Fraud
		{
			[CompilerGenerated]
			get
			{
				return _003CFraud_003Ek__BackingField;
			}
		}

		public static ReportReasonDescription Spamming
		{
			[CompilerGenerated]
			get
			{
				return _003CSpamming_003Ek__BackingField;
			}
		}

		private static ReportReasonDescription New(string id)
		{
			return null;
		}
	}
}
