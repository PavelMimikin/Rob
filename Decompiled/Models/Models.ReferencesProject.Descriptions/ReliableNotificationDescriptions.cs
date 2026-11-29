using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions;

public static class ReliableNotificationDescriptions
{
	private static readonly Enum<ReliableNotificationDescription> _enum;

	public static ReadOnlyEnum<ReliableNotificationDescription> Enum => null;

	public static ReliableNotificationDescription Evicted { get; }

	public static ReliableNotificationDescription ClanJoined { get; }

	private static ReliableNotificationDescription New(string id, bool isRealmScoped)
	{
		return null;
	}
}
