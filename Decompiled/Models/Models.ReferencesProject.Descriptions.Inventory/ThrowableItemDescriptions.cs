using Framework.Replication.Enum;
using Models.References.Grenade;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class ThrowableItemDescriptions
{
	private static readonly Enum<ThrowableItemDescription> _enum;

	public static ReadOnlyEnum<ThrowableItemDescription> Enum => null;

	public static ThrowableItemDescription FragGrenadeUncommon { get; }

	public static ThrowableItemDescription FlashGrenadeUncommon { get; }

	public static ThrowableItemDescription SmokeGrenadeUncommon { get; }

	public static ThrowableItemDescription GasGrenadeUncommon { get; }

	private static ThrowableItemDescription New(string id, ThrowableItemTypeDescription type, long takeInTime, long castTime, long postCastTime, GrenadeDescription grenade)
	{
		return null;
	}
}
