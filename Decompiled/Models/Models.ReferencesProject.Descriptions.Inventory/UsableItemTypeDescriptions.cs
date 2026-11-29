using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class UsableItemTypeDescriptions
{
	private static readonly Enum<UsableItemTypeDescription> _enum;

	public static ReadOnlyEnum<UsableItemTypeDescription> Enum => null;

	public static UsableItemTypeDescription Painkiller { get; }

	public static UsableItemTypeDescription Syringe { get; }

	public static UsableItemTypeDescription Afak { get; }

	public static UsableItemTypeDescription Armor { get; }

	private static UsableItemTypeDescription New(string id, long cooldown)
	{
		return null;
	}
}
