using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Ban
{
	[BinarySerializable]
	public class ReportConfig
	{
		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CSendReportExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPlayerReportCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxPlayerReportsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSettlementNameReportCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxSettlementNameReportsCount_003Ek__BackingField;

		public ExpiringResourceDescription SendReportExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSendReportExpiringResource_003Ek__BackingField;
			}
		}

		public long PlayerReportCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerReportCooldown_003Ek__BackingField;
			}
		}

		public int MaxPlayerReportsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPlayerReportsCount_003Ek__BackingField;
			}
		}

		public long SettlementNameReportCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementNameReportCooldown_003Ek__BackingField;
			}
		}

		public int MaxSettlementNameReportsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSettlementNameReportsCount_003Ek__BackingField;
			}
		}

		public ReportConfig(ExpiringResourceDescription sendReportExpiringResource, long playerReportCooldown, int maxPlayerReportsCount, long settlementNameReportCooldown, int maxSettlementNameReportsCount)
		{
		}
	}
}
