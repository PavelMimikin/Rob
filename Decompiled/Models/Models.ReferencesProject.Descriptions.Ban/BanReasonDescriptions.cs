using Framework.Replication.Enum;
using Models.References.Ban;

namespace Models.ReferencesProject.Descriptions.Ban;

public static class BanReasonDescriptions
{
	private static readonly Enum<BanReasonDescription> _enum;

	public static ReadOnlyEnum<BanReasonDescription> Enum => null;

	public static BanReasonDescription AbusiveBehavior { get; }

	public static BanReasonDescription AbusiveName { get; }

	public static BanReasonDescription Cheating { get; }

	public static BanReasonDescription Fraud { get; }

	public static BanReasonDescription Spamming { get; }

	public static BanReasonDescription Deleted { get; }

	public static BanReasonDescription Security { get; }

	private static BanReasonDescription New(string id)
	{
		return null;
	}
}
