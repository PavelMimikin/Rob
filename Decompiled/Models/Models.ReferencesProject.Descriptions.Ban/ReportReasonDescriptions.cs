using Framework.Replication.Enum;
using Models.References.Ban;

namespace Models.ReferencesProject.Descriptions.Ban;

public static class ReportReasonDescriptions
{
	private static readonly Enum<ReportReasonDescription> _enum;

	public static ReadOnlyEnum<ReportReasonDescription> Enum => null;

	public static ReportReasonDescription AbusiveBehavior { get; }

	public static ReportReasonDescription AbusiveName { get; }

	public static ReportReasonDescription Cheating { get; }

	public static ReportReasonDescription Fraud { get; }

	public static ReportReasonDescription Spamming { get; }

	private static ReportReasonDescription New(string id)
	{
		return null;
	}
}
