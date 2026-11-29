using References.Attributes;

namespace Models.References.Ban;

[BinarySerializable]
public class ReportConfig
{
	public ExpiringResourceDescription SendReportExpiringResource { get; }

	public long PlayerReportCooldown { get; }

	public int MaxPlayerReportsCount { get; }

	public long SettlementNameReportCooldown { get; }

	public int MaxSettlementNameReportsCount { get; }

	public ReportConfig(ExpiringResourceDescription sendReportExpiringResource, long playerReportCooldown, int maxPlayerReportsCount, long settlementNameReportCooldown, int maxSettlementNameReportsCount)
	{
	}
}
