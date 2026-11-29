using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Battle.Entities.Player.Talks;

public class TalkDescription : EnumItem
{
	private static readonly Enum<TalkDescription> _enum;

	public bool CanTalk => false;

	public static TalkDescription None { get; }

	public static TalkDescription Igla { get; }

	public static TalkDescription Lenny { get; }

	public static TalkDescription Officer { get; }

	public static TalkDescription MiniMarket { get; }

	public static TalkDescription GasStation { get; }

	public static TalkDescription ElectronicStore { get; }

	public static TalkDescription Pharmacy { get; }

	public static TalkDescription Cafe { get; }

	public static TalkDescription EquipShop { get; }

	public static TalkDescription WeaponShop { get; }

	public static TalkDescription Bank { get; }

	public static TalkDescription Get(string id)
	{
		return null;
	}

	private TalkDescription(string id)
		: base(null, 0)
	{
	}
}
