using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class PingMarkTypeDescription : EnumItem
{
	private static readonly Enum<PingMarkTypeDescription> _enum;

	public static float MaxDistance;

	public static float MaxDistanceSqr;

	public static ReadOnlyEnum<PingMarkTypeDescription> Enum => null;

	public static PingMarkTypeDescription Point { get; }

	public static PingMarkTypeDescription Loot { get; }

	public static PingMarkTypeDescription Car { get; }

	public static PingMarkTypeDescription CharacterFriend { get; }

	public static PingMarkTypeDescription CharacterEnemy { get; }

	public static PingMarkTypeDescription ObserverEnemy { get; }

	public static PingMarkTypeDescription Helicopter { get; }

	private PingMarkTypeDescription(string id)
		: base(null, 0)
	{
	}
}
