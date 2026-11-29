using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class ThrowableItemTypeDescriptions
{
	private static readonly Enum<ThrowableItemTypeDescription> _enum;

	public static ReadOnlyEnum<ThrowableItemTypeDescription> Enum => null;

	public static ThrowableItemTypeDescription Grenade { get; }

	private static ThrowableItemTypeDescription New(string id, long cooldown)
	{
		return null;
	}
}
