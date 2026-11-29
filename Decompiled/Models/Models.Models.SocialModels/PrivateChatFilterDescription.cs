using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Models.SocialModels;

public class PrivateChatFilterDescription : EnumItem
{
	private static readonly Enum<PrivateChatFilterDescription> _enum;

	public static ReadOnlyEnum<PrivateChatFilterDescription> Enum => null;

	public static PrivateChatFilterDescription All { get; }

	public static PrivateChatFilterDescription None { get; }

	private PrivateChatFilterDescription(string id)
		: base(null, 0)
	{
	}
}
