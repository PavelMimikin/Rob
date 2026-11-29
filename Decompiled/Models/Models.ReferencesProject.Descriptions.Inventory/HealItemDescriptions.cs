using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class HealItemDescriptions
{
	private static readonly Enum<HealItemDescription> _enum;

	public static ReadOnlyEnum<HealItemDescription> Enum => null;

	public static HealItemDescription PainkillerUncommon { get; }

	public static HealItemDescription PainkillerEpic { get; }

	public static HealItemDescription AfakUncommon { get; }

	private static HealItemDescription New(string id, int health)
	{
		return null;
	}
}
